using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

using SqlSugar;
using System.Data;
using System.Net;

namespace CI.Server.Plugins.UD.JYDZ
{
    public static class Common
    {
       // XLGDXF
        public static XL_Result UseXLService(XLGDXF_NEW LotXfItem, string IP)
        {
            try
            {
                string body = $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">\r\n  <soap:Body>\r\n    <MesToXLZSMZKXFGD xmlns=\"http://tl.com.org/\">\r\n      <S_ORDERINFO>{JsonConvert.SerializeObject(LotXfItem)}</S_ORDERINFO>\r\n    </MesToXLZSMZKXFGD>\r\n  </soap:Body>\r\n</soap:Envelope>";
                var rst = XLWebRequest.POSTRequest(IP, "/WService/TLWebservice.asmx?MesToXLZSMZKXFGDGB=", body);
                string[] msg = System.Text.RegularExpressions.Regex.Split(rst, "<msg>");
                string rstmsgstr = "";
                XL_Result rstmsg = new XL_Result()
                {
                    ErrCode = "1",
                    ErrMsg = "NO",
                    Result = ""
                };
                if (msg.Length == 1)
                {
                    rstmsgstr = msg[0];
                    rstmsg.Result = msg[0];
                }
                else
                {
                    string[] msg2 = Regex.Split(msg[1], "</msg>");
                    rstmsgstr = msg2[0];
                    rstmsg = JsonConvert.DeserializeObject<XL_Result>(rstmsgstr);
                }

                //XmlDocument rststr = JsonConvert.DeserializeXmlNode(rst);
                return rstmsg;
            }
            catch (Exception ex)
            {
                throw new Exception($"调用钻机UseXLService接口异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 调用雪龙WebService接口，下发加工码
        /// </summary>
        /// <param name="LotXfItem"></param>
        /// <returns></returns>
        public static XL_Result UseXLService1(DRLCODE LotXfItem, string IP)
        {
            string rst = "";
            try
            {
                string body = $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">\r\n  <soap:Body>\r\n    <MesToXLZSMZKXFJGM xmlns=\"http://tl.com.org/\">\r\n      <S_DRLCODE>{JsonConvert.SerializeObject(LotXfItem)}</S_DRLCODE>\r\n    </MesToXLZSMZKXFJGM>\r\n  </soap:Body>\r\n</soap:Envelope>";
                rst = XLWebRequest.POSTRequest(IP, "/WService/TLWebservice.asmx?MesToXLZSMZKXFJGM=", body);
                if (!rst.Contains("<msg>"))
                {
                    return JsonConvert.DeserializeObject<XL_Result>(rst);
                }
                else
                {
                    string[] msg = Regex.Split(rst, "<msg>");
                    string[] msg2 = Regex.Split(msg[1], "</msg>");
                    string rstmsgstr = msg2[0];
                    var rstmsg = JsonConvert.DeserializeObject<XL_Result>(rstmsgstr);
                    //XmlDocument rststr = JsonConvert.DeserializeXmlNode(rst);
                    return rstmsg;
                }
            }
            catch (Exception ex)
            {
                //log.WriteError($"调用钻机UseXLService1接口异常：{ex.Message}");
                //log.WriteError($"调用钻机UseXLService1接口参数：{JsonConvert.SerializeObject(LotXfItem)}");

                //log.WriteError($"=======钻机ip:{IP}=========");
                //log.WriteError("返回值：" + rst);
                //log.WriteError("================");

                throw new Exception($"调用钻机UseXLService1接口异常：{ex.Message}");
            }


        }

        public static bool CheckHasConfigFlow(string itemNo, string itemVersion ,SqlSugarClient db)
        {            
            if (itemNo.Length > 9)
            {
                itemNo = itemNo.Substring(0, 9);
            }

            // 判断是否有外层工艺
            string sql = $"select count(*) from v_erp_item_outside_flow where Pdctno='{itemNo}{itemVersion}'";
            DataTable dt = db.Ado.GetDataTable(sql);
            if (dt.Rows[0][0].ToString() != "0")
            {
                return true;
            }

            return false;
        }

        public static int GetLayer(string itemNo, SqlSugarClient db)
        {
            int layer = 2;
            // 判断是否有外层工艺
            string sql = $"select top 1 layers from [192.168.4.37].[sj_v20_live].[dbo].[data0025] where manu_part_number='{itemNo}'";
            DataTable dt = db.Ado.GetDataTable(sql);
            if (dt != null && dt.Rows.Count>0 && dt.Rows[0][0] != DBNull.Value && dt.Rows[0][0].ToString() != "")
            {
                return int.Parse(dt.Rows[0][0].ToString());
            }

            return layer;
        }

        public static string CalcutelateRunTime(DateTime sDate, DateTime eDate, string sql)
        {
            TimeSpan tp = eDate - sDate;
            string runTimes = $"{sql}:{tp.TotalMilliseconds}";
            return runTimes;
        }

        /// <summary>
        /// 获取工站ID
        /// </summary>
        /// <param name="MachineCode"></param>
        /// <param name="db"></param>
        /// <returns></returns>
        public static long WORKSTATIONX(string MachineCode, SqlSugarClient db)
        {
            string sql = $"select b.CID from TBL_EAP_DEVICE a LEFT JOIN TBL_BD_WORKSTATION b on a.CWC_ID=b.CID where a.CDEVICE_NO='{MachineCode}'";
            DataTable dt = db.Ado.GetDataTable(sql);

            if (dt != null)
            {
                if (dt.Rows[0][0].ToString() != "0")
                {
                    return Convert.ToInt64(dt.Rows[0][0]);
                }
            }

            return 0;
        }


        public static long GetWorkstationId(string machineCode)
        {
            // 4360807633600001 钻码机1#
            // 4360807065000001 钻码机2#
            // 4359581078300001 内层打码机1#
            // 4360808151000001 内层打码机2#
            //

            if (machineCode == "LNDZ-IDF-DMJ-001")
            {
                return 4359581078300001; // 内层打码机1#
            }

            if (machineCode == "LNDZ-IDF-DMJ-002")
            {
                return 4360808151000001; // 内层打码机2#
            }

            if (machineCode == "LNDZ-PRE-ZM-001" || machineCode == "LNDZ-PRE-DM-001")
            {
                return 4360807633600001; // 钻码机1#
            }

            if (machineCode == "LNDZ-PRE-ZM-002" || machineCode == "LNDZ-PRE-DM-002")
            {
                return 4360807065000001; //钻码机2#
            }

            if (machineCode == "LNDZ-CUT-ZMJ-001")
            {
                // 开料
                return 4360808632000001;
            }
            if(machineCode == "LNDZ-IDF-LDI-001-01")//内层LDI曝光A#-上游机
            {

                return 0;//随便填的，随便修改
            }
            if(machineCode == "LNDZ-IDF-LDI-001-02")//内层LDI曝光A#-下游机
            {
                return 0;
            }
            if(machineCode == "LNDZ-IDF-LDI-002-01")//内层LDI曝光B#-上游机
            {
                return 0;
            }
            if(machineCode == "LNDZ-IDF-LDI-002-02")//外层LDI曝光B#-下游机
            {
                return 0;
            }

            return 0;
        }


        public static DateTime GetWorkDate(DateTime date)
        {
            DateTime workDate = date;
            if (date.Hour < 8)
            {
                workDate = date.AddDays(-1);
            }
            return new DateTime(workDate.Year,workDate.Month,workDate.Day);
        }

        public static string GetShiftNo(DateTime date)
        {
            string shiftNo = "A";
            if (date.Hour < 8 || date.Hour >= 20)
            {
                shiftNo = "B";
            }
            return shiftNo;
        }
    }
}
