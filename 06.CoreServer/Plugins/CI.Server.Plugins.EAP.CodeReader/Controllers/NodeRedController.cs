using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CI.Server.Infrastructure.Extensions.ElasticSearch;
using CI.Server.Infrastructure.Extensions.JWTAuthentication;
using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Helper;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
 
using Microsoft.AspNetCore.Authorization;
using System.Diagnostics;
using CI.Server.Infrastructure.Dto;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
 
using System.Text.RegularExpressions;
using CI.Server.Infrastructure.Attributes;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using System.Data;
using Newtonsoft.Json.Linq;
using Nest;
using CI.Server.Plugins.EAP.CodeReader.Models;
using Jint.Parser;
using System.Reflection.Emit;
using CI.Server.Infrastructure.DB;
using Org.BouncyCastle.Bcpg.OpenPgp;
using System.Security.Cryptography;
using Consul;

namespace CI.Server.Plugins.EAP.CodeReader
{
    /// <summary>
    /// 测试服务
    /// </summary>
    [Route("api/CodeReader/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "CodeReader")]
    public class NodeRedController : BaseRepository<TBL_SFC_PCB_PNL>
    {
        public NodeRedController(IUnitOfWork unitOfWork, ILoggerFactory loggerFactory) : base(unitOfWork, loggerFactory)
        {
        }
         
        /// <summary>
        /// 读码器心跳接口
        /// </summary>
        /// <param name="param">参数对象</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> ReaderHeartBeat(ReaderHeartBeat_Args param)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    var r = await db.Ado.ExecuteCommandAsync($@"update TBL_EAP_CODE_READER set CLAST_READ_DATETIME = GETDATE() where CIP = '{param.IP}'");
                    if (r > 0)
                    {
                        rst.msg = $"{param.IP}心跳修改成功";
                        rst.Success = true;
                    }
                    else 
                    {
                        rst.msg = $"{param.IP}心跳修改失败";
                        rst.Success = false;
                    }
                }
                return rst;
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "心跳修改失败!"), rst);
            }
            return rst;
        }
        /// <summary>
        /// 执行sql脚本
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> ExecSql(ExecSql_Args param)
        {
            FunctionResult rst = new FunctionResult() { Datas = param };
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    var r = await db.Ado.ExecuteCommandAsync(param.SqlStr);
                    rst.msg = $"Sql执行成功，影响{r}条数据";
                    rst.Success = true;
                }
                return rst;
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "Sql执行失败!"), rst);
            }
            return rst;
        }

       


        /// <summary>
        /// 验证打码记录
        /// </summary>
        /// <param name="dto">参数对象</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> VerifyPrintCode(CodeReaderDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (dto.Barcode.Contains("NG"))
                {
                    throw new Exception("NG条码");
                }

                int rowCount = 0;

                using (var db = DBProvider.MainDB)
                {
                    rowCount = await VerifyBarcode(dto, db);
                }
                if (rowCount > 0)
                {
                    rst.msg = $"{dto.Barcode}验码成功";
                }
                else
                {
                    rst.msg = $"{dto.Barcode}验码失败";
                }
                rst.Success = true;
                return rst;
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "验码失败!"), rst);
            }
            return rst;
        }

        [HttpGet]
        public FunctionResult GetAllCodeReaders()
        {

            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    rst.Datas = Singleton.Container.GetInstance(db).CodeReaders;
                }
                rst.Success = true;
                return rst;
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "验码失败!"), rst);
            }
            return rst;
        }

        /// <summary>
        /// 保存读码记录
        /// </summary>
        /// <param name="dto">参数对象</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveReaderBarcode(CodeReaderDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //Logger.LogInformation($"SaveReaderBarcode参数：{JsonConvert.SerializeObject(dto)}");
                DateTime sDate = DateTime.Now;
                string sql = "";

                string sql1= $"update TBL_EAP_CODE_READER set CLAST_READ_DATETIME = GETDATE() where CIP = '{dto.IP}'";

                TBL_EAP_CODE_READER codeReader = null;

                DateTime now = DateTime.Now;
                DateTime workDay = CodeReader.Commom.GetWorkDate(now);
                string shiftNo = CodeReader.Commom.GetShiftNo(now);

                if (dto.Barcode.Contains("NG") || dto.Barcode.Contains("NoRead"))
                {
                    using (var db = DBProvider.MainDB)
                    {
                        codeReader = GetCodeReader(dto.IP, db);

                        if (!string.IsNullOrEmpty(codeReader.CREADER_NO))
                        {
                            // ip地址在不在mes已配置的读码器列表里
                            sql = $"INSERT INTO  TBL_SFC_PCB_PNL_LOG_NG(CID, CIP, CCONTENT,CMACHINE_NAME,CMACHINE_NO,CWORK_DAY,CSHIFT_NO) VALUES (NEXT VALUE FOR SEQ_ID, '{dto.IP}', '{dto.Barcode}','{codeReader.CREADER_NAME}','{codeReader.CREADER_NO}','{workDay.ToString("yyyy-MM-dd")}','{shiftNo}')";

                            await db.Ado.ExecuteCommandAsync(sql);

                            // 更新读码器在线状态
                            await db.Ado.ExecuteCommandAsync(sql1);
                        }

                        rst.Success = true;
                        rst.msg = "NG";                       
                    } 
                    
                    return rst;
                }

                //['::ffff:192.168.102.70','::ffff:192.168.102.95','::ffff:192.168.101.73','::ffff:192.168.101.65']
                // 验码器
                List<string> verifyReaderList = new List<string> {
                    "::ffff:192.168.102.115", "::ffff:192.168.102.95", "::ffff:192.168.101.73", "::ffff:192.168.101.65","::ffff:192.168.101.74"
                };

                bool isVerfiyReader = verifyReaderList.Contains(dto.IP);

                int rowCount = 0;

                using (var db = DBProvider.MainDB)
                {
                    //rowCount = await SaveBarcode(dto,workDay,shiftNo, db);
                    rowCount = await SaveBarcodeWithWarning(dto, workDay, shiftNo, db);
                    if (isVerfiyReader)
                    {
                        rowCount = await VerifyBarcode(dto, db);
                    }
                    // 更新读码器在线状态
                    await db.Ado.ExecuteCommandAsync(sql1);

                }
                if (rowCount > 0)
                {
                    rst.msg = $"{dto.Barcode}保存成功";
                }
                else
                {
                    rst.msg = $"{dto.Barcode}保存失败";
                }
                rst.Success = true;

                DateTime eDate = DateTime.Now;
                Logger.LogInformation($"pnlCode:{dto.Barcode}保存时长：{(eDate - sDate).TotalMilliseconds}ms");
               
            }
            catch (Exception ex)
            {
                ExProcess(ex, PluginConsts.ExceptionTag, 0405569, GetContent(PluginConsts.PluginCode, 2674463, "验码失败!"), rst);
            }
            return rst;
        }


        private async Task<int> SaveBarcode(CodeReaderDto dto, DateTime workDay,string shiftNo, SqlSugarClient db)
        {
            TBL_SFC_PCB_PNL pnlInfo = await GetPnlInfo(dto.Barcode, db);
            string sql = "";

            var codeReader = GetCodeReader(dto.IP, db);
            int rowCount = 0;
            if (pnlInfo != null)
            {
                sql = $"INSERT INTO  TBL_SFC_PCB_PNL_LOG(CID, CIP, CCONTENT,CORDER_NO,CITEM_NO,CITEM_ID,CITEM_VERSION,CMACHINE_NAME,CMACHINE_NO,CWORK_DAY,CSHIFT_NO,CUST_CODE) VALUES (NEXT VALUE FOR SEQ_ID, '{dto.IP}', '{dto.Barcode}','{pnlInfo.CORDER_NO}','{pnlInfo.CITEM_NO}',{pnlInfo.CITEM_ID},'{pnlInfo.CITEM_VERSION}','{codeReader.CREADER_NAME}','{codeReader.CREADER_NO}','{workDay.ToString("yyyy-MM-dd")}','{shiftNo}','{pnlInfo.CUST_CODE}')";

                rowCount = await db.Ado.ExecuteCommandAsync(sql);
            }

            return rowCount;
        }

        private async Task<int> SaveBarcodeWithWarning(CodeReaderDto dto, DateTime workDay, string shiftNo, SqlSugarClient db)
        {
            TBL_SFC_PCB_PNL pnlInfo = await db.Queryable<TBL_SFC_PCB_PNL>()
                .FirstAsync(t => t.CSCAN_BARCODE == dto.Barcode);
            string sql = "";
            var codeReader = GetCodeReader(dto.IP, db);

            int rowCount = 0;
            if (pnlInfo != null)
            {
                sql = $"INSERT INTO  TBL_SFC_PCB_PNL_LOG(CID, CIP, CCONTENT,CORDER_NO,CITEM_NO,CITEM_ID,CITEM_VERSION,CMACHINE_NAME,CMACHINE_NO,CWORK_DAY,CSHIFT_NO,CUST_CODE) VALUES (NEXT VALUE FOR SEQ_ID, '{dto.IP}', '{dto.Barcode}','{pnlInfo.CORDER_NO}','{pnlInfo.CITEM_NO}',{pnlInfo.CITEM_ID},'{pnlInfo.CITEM_VERSION}','{codeReader.CREADER_NAME}','{codeReader.CREADER_NO}','{workDay.ToString("yyyy-MM-dd")}','{shiftNo}','{pnlInfo.CUST_CODE}')";


                var repeat = "0";
                var isWarning = await db.Queryable<TBL_SFC_PCB_PNL_LOG_WARNING>()
                   .AnyAsync(e => 
                   e.CCONTENT == dto.Barcode
                   && e.WORKSHOP_NAME == codeReader.WORKSHOP_NAME
                   && e.CPROCESS_NAME == codeReader.CPROCESS_NAME
                   );
                if (isWarning)
                {
                    repeat = "1";
                }
                
                var sqlWarning = $"INSERT INTO  TBL_SFC_PCB_PNL_LOG_WARNING(CID,CIP,CMACHINE_NO,CWORK_DAY,CSHIFT_NO,CCONTENT,CPROCESS_NAME,WORKSHOP_NAME,IS_REPEAT) VALUES (NEXT VALUE FOR SEQ_ID, '{dto.IP}', '{codeReader.CREADER_NO}','{workDay.ToString("yyyy-MM-dd")}','{shiftNo}','{dto.Barcode}','{codeReader.CPROCESS_NAME}','{codeReader.WORKSHOP_NAME}','{repeat}')";

                rowCount = await db.Ado.ExecuteCommandAsync(sql);

                
                var sqlWarningInsertCount = await db.Ado.ExecuteCommandAsync(sqlWarning);

                if (isWarning && !string.IsNullOrWhiteSpace(codeReader.WORKSHOP_NAME))
                {
                    //同工序读码器重复读到同一个PNL码时通过e-mobile发消息提醒四功能小组对应的车间主管、品质工程师和工艺工程师做好返工板品质管控
                    try
                    {
                        //codeReader.WORKSHOP_NAME = "钻孔车间";
                        var funcFourConf = await db.Queryable<TBL_BD_FUNC_FOUR_CONF>()
                            .FirstAsync(e => e.WORKSHOP_NAME == codeReader.WORKSHOP_NAME);
                        if (funcFourConf!=null)
                        {
                            List<string> accountList = new List<string>();
                            //测试账号
                            accountList.Add("测试");
                            if (!string.IsNullOrWhiteSpace(funcFourConf.CDIRECTOR_NAME))
                            {
                                accountList.Add(funcFourConf.CDIRECTOR_NAME);
                            }
                            if (!string.IsNullOrWhiteSpace(funcFourConf.CENGINEER_PZ_NAME))
                            {
                                accountList.Add(funcFourConf.CENGINEER_PZ_NAME);
                            }
                            if (!string.IsNullOrWhiteSpace(funcFourConf.CENGINEER_GY_NAME))
                            {
                                accountList.Add(funcFourConf.CENGINEER_GY_NAME);
                            }
                            var msgUserList = DBProvider.MainDB.Queryable<TBL_MSG_USER>().Where(a => accountList.Contains(a.CUSER_NAME)).ToList();

                            if (msgUserList.Count > 0)
                            {
                                Console.WriteLine("推送消息开始："+DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss fff"));
                                Push_Message pm = new Push_Message();
                                pm.users = msgUserList;
                                pm.title = "返工板提醒";
                                pm.content = $"读到PNL码为:{dto.Barcode}，产品型号:{pnlInfo.CITEM_NO}，所属LOT卡:{pnlInfo.CORDER_NO}，在{codeReader.CPROCESS_NAME}工序重复读到，似为返工板，请注意做好品质管控!";
                                var rst1 = await PostApiDataAsync<FunctionResult>($@"http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair", pm);//调用推送接口
                                if (rst1 != null && rst1.Success == false)
                                {
                                    Logger.LogError("读码重复发消息失败:" + rst1.Content);
                                }
                                Console.WriteLine("推送消息结束：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss fff"));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError("读码重复发消息失败：" + ex.Message);
                    }
                }
            }

            return rowCount;
        }

        private async Task<TBL_SFC_PCB_PNL> GetPnlInfo(string barcode, SqlSugarClient db)
        {
            string sql = $"SELECT TOP 1 CID,CORDER_NO,CITEM_NO, CITEM_ID,CITEM_VERSION,CUST_CODE FROM VM_PCB_PNLS WHERE CSCAN_BARCODE='{barcode}' order by CDATETIME_CREATED desc ";
            var info = await db.SqlQueryable<TBL_SFC_PCB_PNL>(sql).FirstAsync();

            return info;
        }

        private async Task<int> VerifyBarcode(CodeReaderDto dto, SqlSugarClient db)
        {
            string sql = "";

            // Logger.LogInformation($"VerifyPrintCode参数：{JsonConvert.SerializeObject(dto)}");
            bool isInside = false;
            if (dto.IP.EndsWith("192.168.102.115") || dto.IP.EndsWith("192.168.102.95") || dto.IP.EndsWith( "192.168.101.74"))
            {
                // 内层和开料验码器
                isInside = true;
            }

            sql = $"update TBL_SFC_PCB_PNL set CIS_VERIFY='Y', CVERIFY_TIME = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}' where CSCAN_BARCODE = '{dto.Barcode}'";

            int rowCount = 0;

            if (isInside)
            {
                rowCount = await db.Ado.ExecuteCommandAsync(sql);
            }
            else
            {
               rowCount = await VerifyTransferCode(dto, db);
            }

            return rowCount;
        }

        private async Task<int> VerifyTransferCode(CodeReaderDto dto, SqlSugarClient db)
        {
            // 先更新转码表
            string sql = "";
            sql = $"select top 1 CID from TBL_SFC_PCB_PNL_TRANSFER where CSCAN_BARCODE='{dto.Barcode}' order by CID desc";
            DataTable dt = await db.Ado.GetDataTableAsync(sql);
            long id = 0;
            if (dt != null && dt.Rows.Count > 0)
            {
                id = long.Parse(dt.Rows[0][0].ToString());
            }
            int rowCount = 0;
            if (id == 0)
            {                
                // 当前码是补码，更新打码表
                sql = $"update TBL_SFC_PCB_PNL set CIS_VERIFY='Y', CVERIFY_TIME = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}' where CSCAN_BARCODE = '{dto.Barcode}'";
                rowCount = await db.Ado.ExecuteCommandAsync(sql);
            }
            else
            {
                // 当前码是转码
                sql = $"update TBL_SFC_PCB_PNL_TRANSFER set CIS_VERIFY='Y',  CVERIFY_TIME = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}' where CID = {id}";
                rowCount = await db.Ado.ExecuteCommandAsync(sql);
            }

            return rowCount;
        }


        private TBL_EAP_CODE_READER GetCodeReader(string ip, SqlSugarClient db)
        {
            var list = Singleton.Container.GetInstance(db).CodeReaders;
            var info = list.Where(p => p.CIP.Contains(ip)).FirstOrDefault();

            if (info == null)
            {
                info = new TBL_EAP_CODE_READER();
                info.CREADER_NO = "";
                info.CREADER_NAME = "";
            }
            return info;
              
        }


        public static DateTime GetWorkDate(DateTime date)
        {
            DateTime workDate = date;
            if (date.Hour < 8)
            {
                workDate = date.AddDays(-1);
            }
            return new DateTime(workDate.Year, workDate.Month, workDate.Day);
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
