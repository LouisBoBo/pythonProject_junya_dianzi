

using CI.Server.Infrastructure;
using SqlSugar;

using CI.Server.Infrastructure.BASE;
using Yitter.IdGenerator;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Components.Forms;
using Nest;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using System.Linq;
using CI.Server.Infrastructure.DB;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NPOI.SS.Formula.Functions;
using CI.Server.Plugins.PnlCodeStatReport.Dto;
using SixLabors.ImageSharp.Formats.Jpeg;
using System.Data;
using WebApiClient.Attributes;
using System.Security.Cryptography;
using Spire.Doc.Documents;
using System.Reflection.PortableExecutable;
using System;
namespace CI.Server.Plugins.PnlCodeStatReport.Bll
{
    /// <summary>
    /// 打码统计
    /// </summary>
    public class StatReport
    {
        private SqlSugarClient _db;


        public StatReport(SqlSugarClient db)
        {
            _db = db;
        }


        /// <summary>
        /// 打码记录查询
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<FunctionResult> SearchPrintCodeList(PrintCodeSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                
                rst.Datas = await GetSearchPrintCodeList(dto);
                rst.TotalRows = dto.TotalRowCount;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        public async Task<FunctionResult> SearchTransferCodeList(PrintCodeSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();

            string sql = "";


            try
            {
                TransferCodeStatDto result = new TransferCodeStatDto();

                result.CodeList = await GetSearchPrintCodeList(dto);

                dto.CodeType = "";
                // 补码数量
                dto.TransferMode = 1;
                sql = "select count(CID) as qty from VM_PCB_PNLS";
                string filter = GetSearchPrintCodeFilter(dto);
                DataTable dt = await _db.Ado.GetDataTableAsync($"{sql} {filter}");

                if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
                {
                    result.AddupQty = int.Parse(dt.Rows[0][0].ToString());                    
                }

                // 转码数量
                dto.TransferMode = 4;
                filter = GetSearchPrintCodeFilter(dto);
                dt = await _db.Ado.GetDataTableAsync($"{sql} {filter}");

                if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
                {
                    result.TransferQty = int.Parse(dt.Rows[0][0].ToString());
                }

                result.TotalQty = result.AddupQty+result.TransferQty;
                rst.Datas = result;
                rst.TotalRows = dto.TotalRowCount;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        

        private async Task<List<VM_PCB_PNLS>> GetSearchPrintCodeList(PrintCodeSearchDto dto)
        {
            if (dto.SDate == null || dto.EDate == null)
            {
                throw new Exception("必须指定日期");
            }

            string sql = $@"select CID,CDATETIME_CREATED,CORDER_NO,CSCAN_BARCODE,CMACHINE_NAME,CIS_USED,CPRINT_TYPE,
    CITEM_NO+CITEM_VERSION as CITEM_NO,CIS_VERIFY,CVERIFY_TIME,CWORK_DAY,CSHIFT_NO,FORMAT(CDATETIME_CREATED,'HH:mm:ss') as CPRINT_TIME,
    CFROM_ORDER_NO,CFROM_ITEM_NO,CUST_CODE from VM_PCB_PNLS
   ";

            sql += GetSearchPrintCodeFilter(dto);

            RefAsync<int> totalNumber = 0;
            var datas = await _db.SqlQueryable<VM_PCB_PNLS>(sql)
                .OrderByDescending((a) => a.CDATETIME_CREATED)
                .ToOffsetPageAsync(dto.PageIndex, dto.PageSize, totalNumber);

            foreach (var item in datas)
            {
                if (item.CPRINT_TYPE == 1 || item.CPRINT_TYPE == 4)
                {
                    item.CTYPE = "内转外";
                    if (item.CPRINT_TYPE == 1)
                    {
                        item.CTRANSFER_MODE = "补码";
                    }
                    else
                    {
                        item.CTRANSFER_MODE = "转码";
                    }
                }
                else if (item.CPRINT_TYPE == 2)
                {
                    item.CTYPE = "开料";
                    item.CTRANSFER_MODE = "/";
                }
                else
                {
                    item.CTYPE = "内层";
                    item.CTRANSFER_MODE = "/";
                }
            }

            dto.TotalRowCount = totalNumber;
            return datas;
        }

        private string GetSearchPrintCodeFilter(PrintCodeSearchDto dto)
        {
            string sql = $@" where CWORK_DAY>='{((DateTime)dto.SDate).ToString("yyyy-MM-dd")}' and  CWORK_DAY<'{((DateTime)dto.EDate).AddDays(1).ToString("yyyy-MM-dd")}'";

            if (!string.IsNullOrEmpty(dto.ShiftNo))
            {
                sql += $" and CSHIFT_NO='{dto.ShiftNo}'";
            }

            if (!string.IsNullOrEmpty(dto.CodeType))
            {
                switch (dto.CodeType)
                {
                    case "03":
                        // 内转外
                        sql += $" and (CPRINT_TYPE=1 or CPRINT_TYPE=4) ";
                        break;
                    case "02":
                        sql += $" and CPRINT_TYPE=2 ";//开料
                        break;
                    case "01":
                        sql += $" and CPRINT_TYPE=3";//内层
                        break;
                }
            }

            if (!string.IsNullOrEmpty(dto.PrinterNo))
            {
                sql += $" and CMACHINE_NAME='{dto.PrinterNo}'";
            }

            if (dto.TransferMode != null &&  dto.TransferMode > 0)
            {
                sql += $" and CPRINT_TYPE={dto.TransferMode}";
            }

            if (!string.IsNullOrEmpty(dto.VerifyKind))
            {
                sql += $" and CIS_VERIFY='{dto.VerifyKind}'";
            }

            if (!string.IsNullOrEmpty(dto.CustCode))
            {
                sql += $" and CUST_CODE='{dto.CustCode}'";
            }

            if (!string.IsNullOrEmpty(dto.SearchKey))
            {
                sql += $" and (CITEM_NO LIKE '%{dto.SearchKey}%' or CORDER_NO LIKE '%{dto.SearchKey}%' or CSCAN_BARCODE LIKE '%{dto.SearchKey}%')";
            }
            return sql;
        }



        public async Task<PnlCodeDto> GetPnlCodeDetail(long id, int printType)
        {
            string pnlType = "01";
            if (printType == 1 || printType == 4)
            {
                pnlType = "INSIDE_TO_OUTSIDE";// 内转外
            }
            else if (printType == 2)
            {
                pnlType = "OUTSIDE";// 开料
            }
            else
            {
                pnlType = "INSIDE";// 内层
            }

            PnlCodeDto dto =  new PnlCodeDto();

            if (printType == 4)
            {
              await  SetPnlCodeInfoByTransfer(id, dto);
            }
            else {
               await SetPnlCodeInfo(id, dto);
            }
            if (string.IsNullOrEmpty(dto.PnlCode))
            {
                throw new Exception("pnl码不存在");
            }
            // 打码信息
            TBL_BD_PCB_BARCODE_PARAMS para = await _db.Queryable<TBL_BD_PCB_BARCODE_PARAMS>().Where(p => p.CITEM_ID == dto.ItemId && p.CTYPE == pnlType).FirstAsync();  
            if (para != null)
            {
                dto.Size = $"{para.CBARCODE_LENGTH}*{para.CBARCODE_WIDTH}";
                dto.Posiziton = $"{para.CBARCODE_X},{para.CBARCODE_Y}";
                dto.Width = (decimal) para.CPANELA_LENGTH;
                dto.Len = (decimal)para.CPANELA_WIDTH;
                dto.PanelThick = (decimal)para.CTHICK;
                dto.CopperThick = (decimal)para.CCOPPER_THICK;
                dto.CopperThickStr = $"{dto.CopperThick}oz";
            }

            // 读码记录
            dto.CodeReadList = await _db.Queryable<TBL_SFC_PCB_PNL_LOG>().Where(p => p.CCONTENT == dto.PnlCode).ToListAsync();

            return dto;
        }

        public async Task<DataTable> StatPrintCodeByLot(PrintCodeSearchDto dto)
        {
            if ((dto.SDate == null || dto.EDate == null) && string.IsNullOrEmpty(dto.SearchKey))
            {
                throw new Exception("必须指定日期或输入查询关键字");
            }

            string sDate = "";
            string eDate = "";
            if (dto.SDate != null)
            {
                sDate = ((DateTime)dto.SDate).ToString("yyyy-MM-dd");
            }

            if (dto.EDate != null)
            {
                eDate = ((DateTime)dto.EDate).AddDays(1).ToString("yyyy-MM-dd");
            }
            var p1 = new SugarParameter("@sDate", sDate);
            var p2 = new SugarParameter("@eDate", eDate);
            var p3 = new SugarParameter("@codeType", dto.CodeType);
            var p4 = new SugarParameter("@searchKey", dto.SearchKey);
            var p44 = new SugarParameter("@custCode", dto.CustCode);
            var p5 = new SugarParameter("@pageIndex", dto.PageIndex);
            var p6 = new SugarParameter("@pageSize", dto.PageSize);
            var p7 = new SugarParameter("@totalCount", 0, true);
            var datas = await _db.Ado.UseStoredProcedure().GetDataTableAsync("[SP_STAT_PRINT_CODE_BY_ORDER]", p1, p2, p3, p4, p44, p5, p6, p7);


            if (p7.Value != DBNull.Value)
            {
                dto.TotalRowCount = Convert.ToInt32(p7.Value);
            }

            return datas;

        }

        public async Task<DataTable> StatPrintCodeByPrinter(PrintCodeSearchDto dto)
        {
            if (dto.SDate == null || dto.EDate == null)
            {
                throw new Exception("必须指定日期");
            }


            string sql = $@"
select a.CDEVICE_NO AS CPRINTER_NO,a.CDEVICE_NAME AS CPRINTER_NAME,a.CDEVICE_KIND AS CTYPE,
b.CSHIFT_NO,b.CPRINT_QTY,b.CVERIFY_QTY
FROM TBL_EAP_DEVICE_PRINTER a
left join (
select CSHIFT_NO,CPRINTER_NO,SUM(CPRINT_QTY) AS CPRINT_QTY,SUM(CVERIFY_QTY) AS CVERIFY_QTY
FROM  TBL_SFC_PCB_PNL_STAT_PRINTER 
WHERE CWORK_DAY>='{((DateTime)dto.SDate).ToString("yyyy-MM-dd")}' 
AND CWORK_DAY<'{((DateTime)dto.EDate).AddDays(1).ToString("yyyy-MM-dd")}'
GROUP BY CSHIFT_NO,CPRINTER_NO
) b on a.CDEVICE_NO=b.CPRINTER_NO";

          List<PrintCodeSByPrinterStateDto> codeList = await _db.SqlQueryable<PrintCodeSByPrinterStateDto>(sql).ToListAsync();

            // 格式化
           DataTable dt=  FormatPrintCodeByPrinter(codeList);

            return dt;
        }

        public async Task<List<VM_PCB_PNLS>> GetPrintCodeListByLot(string orderNo, string codeType)
        {
            if (string.IsNullOrEmpty(orderNo) || string.IsNullOrEmpty(codeType))
            {
                throw new Exception("工单号和类型不能为空");
            }

            string sql = $@"select CID,CDATETIME_CREATED,CORDER_NO,CSCAN_BARCODE,CMACHINE_NAME,CIS_USED,CPRINT_TYPE,
    CITEM_NO+CITEM_VERSION as CITEM_NO,CIS_VERIFY,CVERIFY_TIME,CWORK_DAY,CSHIFT_NO,
    CFROM_ORDER_NO,CFROM_ITEM_NO from VM_PCB_PNLS 
    where CORDER_NO='{orderNo}'
   ";

            if (codeType == "01")
            {
                sql += " and CPRINT_TYPE=3";
            }
            else if (codeType == "02")
            {
                sql += " and CPRINT_TYPE=2";
            }
            else
            {
                sql += " and (CPRINT_TYPE=1 or CPRINT_TYPE=4)";
            }

            var datas = await _db.SqlQueryable<VM_PCB_PNLS>(sql)
               .OrderBy((a) => a.CDATETIME_CREATED).ToListAsync();

            foreach (var item in datas)
            {
                if (item.CPRINT_TYPE == 1 || item.CPRINT_TYPE == 4)
                {
                    item.CTYPE = "内转外";
                    if (item.CPRINT_TYPE == 1)
                    {
                        item.CTRANSFER_MODE = "补码";
                    }
                    else
                    {
                        item.CTRANSFER_MODE = "转码";
                    }
                }
                else if (item.CPRINT_TYPE == 2)
                {
                    item.CTYPE = "开料";
                    item.CTRANSFER_MODE = "/";
                }
                else
                {
                    item.CTYPE = "内层";
                    item.CTRANSFER_MODE = "/";
                }
            }

            return datas;
        }

        private DataTable FormatPrintCodeByPrinter(List<PrintCodeSByPrinterStateDto> codeList)
        {
            DataTable dt = CreateStatPrintCodeByPrinterDatatable();
            string[] kindArr = new string []{ "01", "02", "03"};
            string[] kindNameArr = new string[] { "内层", "开料", "内转外" };


            for (int i = 0; i < kindArr.Length; i++)
            {
              MakePrintCodeData(dt, kindArr[i], kindNameArr[i],codeList);
            }

            // 汇总

          SummaryPrintCode(dt, codeList);
            return dt;
        }

        private DataTable CreateStatPrintCodeByPrinterDatatable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Kind");
            dt.Columns.Add("KindName");
            dt.Columns.Add("PrinterNo");
            dt.Columns.Add("PrinterName");
            dt.Columns.Add("PrintQtyA");
            dt.Columns.Add("VerifyQtyA");
            dt.Columns.Add("VerifyRateA");
            dt.Columns.Add("PrintQtyB");
            dt.Columns.Add("VerifyQtyB");
            dt.Columns.Add("VerifyRateB");

            dt.Columns.Add("PrintQty");
            dt.Columns.Add("VerifyQty");
            dt.Columns.Add("VerifyRate");


            return dt;
        }

        private void MakePrintCodeData(DataTable dt, string kind,string kindName, List<PrintCodeSByPrinterStateDto> codeList)
        {
           var printerList =
                codeList.Where(p => p.CTYPE == kind).GroupBy(p=>new { p.CPRINTER_NO, p.CPRINTER_NAME }).ToList();

            int printerCount = printerList.Count;

          
            DataRow dr;

            int printQtyA =0,verifyQtyA =0;
            int printQtyB = 0, verifyQtyB = 0;
           

            int sumPrintQtyA = 0, sumVerifyQtyA = 0;
            int sumPrintQtyB = 0, sumVerifyQtyB = 0;

            for (int i = 0; i < printerCount; i++)
            {
                printQtyA = 0;
                verifyQtyA = 0;
                printQtyB = 0;
                verifyQtyB = 0;

                dr = dt.NewRow();
                dr["Kind"] = kind;
                dr["KindName"] = kindName;
                dr["PrinterNo"] = printerList[i].Key.CPRINTER_NO;
                dr["PrinterName"] = printerList[i].Key.CPRINTER_NAME;
                
                // A班的打码
                dr = MakePrintCodePerPinter(dr, printerList[i].Key.CPRINTER_NO,  "A", codeList,ref printQtyA,ref verifyQtyA);
                // B班的打码
                dr = MakePrintCodePerPinter(dr, printerList[i].Key.CPRINTER_NO,  "B", codeList, ref printQtyB, ref verifyQtyB);
                // A+B打码
                dr["PrintQty"] = printQtyA+printQtyB;
                dr["VerifyQty"] = verifyQtyA + verifyQtyB;
                if (printQtyA + printQtyB > 0)
                {
                    dr["VerifyRate"] = Math.Round((verifyQtyA + verifyQtyB) * 100.0 / (printQtyA + printQtyB), 2);
                }
                else
                {
                    dr["VerifyRate"] = 0;
                }

                sumPrintQtyA += printQtyA;
                sumVerifyQtyA += verifyQtyA;

                sumPrintQtyB += printQtyB;
                sumVerifyQtyB += verifyQtyB;

                dt.Rows.Add(dr);
            }

            // 汇总
            if (printerCount > 1)
            {
                dr = dt.NewRow();

                dr["Kind"] = kind;
                dr["KindName"] = kindName;

                dr["PrinterNo"] = "";
                dr["PrinterName"] = "合计";

                dr["PrintQtyA"] = sumPrintQtyA ;
                dr["VerifyQtyA"] = sumVerifyQtyA ;
                if (sumPrintQtyA > 0)
                {
                    dr["VerifyRateA"] = Math.Round(sumVerifyQtyA * 100.0 / sumPrintQtyA, 2);
                }
                else
                {
                    dr["VerifyRateA"] = 0;
                }

                dr["PrintQtyB"] = sumPrintQtyB;
                dr["VerifyQtyB"] = sumVerifyQtyB;
                if (sumPrintQtyB > 0)
                {
                    dr["VerifyRateB"] = Math.Round(sumVerifyQtyB * 100.0 / sumPrintQtyB, 2);
                }
                else
                {
                    dr["VerifyRateB"] = 0;
                }

                // 汇总
                dr["PrintQty"] = sumPrintQtyA + sumPrintQtyB;
                dr["VerifyQty"] = sumVerifyQtyA + sumVerifyQtyB;
                if (sumPrintQtyA+sumPrintQtyB > 0)
                {
                    dr["VerifyRate"] = Math.Round((sumVerifyQtyA+ sumVerifyQtyB) * 100.0 / (sumPrintQtyA+ sumPrintQtyB), 2);
                }
                else
                {
                    dr["VerifyRate"] = 0;
                }

                dt.Rows.Add(dr);
            }

            
        }

        private void SummaryPrintCode(DataTable dt, List<PrintCodeSByPrinterStateDto> codeList)
        {
            int printQtyA = 0, verifyQtyA = 0;
            int printQtyB = 0, verifyQtyB = 0;

            DataRow dr = dt.NewRow();

            dr["Kind"] = "";
            dr["KindName"] = "总计";

            dr["PrinterNo"] = "";
            dr["PrinterName"] = "";

            // A班的打码
            dr = MakeSummaryPrintCode(dr,  "A", codeList, ref printQtyA, ref verifyQtyA);

            // B班的打码
            dr = MakeSummaryPrintCode(dr,  "B", codeList, ref printQtyB, ref verifyQtyB);
            // A+B打码
            dr["PrintQty"] = printQtyA + printQtyB;
            dr["VerifyQty"] = verifyQtyA + verifyQtyB;
            if (printQtyA + printQtyB > 0)
            {
                dr["VerifyRate"] = Math.Round((verifyQtyA + verifyQtyB) * 100.0 / (printQtyA + printQtyB), 2);
            }
            else
            {
                dr["VerifyRate"] = 0;
            }

            dt.Rows.Add(dr);

            
        }

        private DataRow MakePrintCodePerPinter(DataRow dr,string printerNo, string shiftNo, List<PrintCodeSByPrinterStateDto> codeList,ref int printQty,ref int verifyQty)
        { 
            var list = codeList.Where(p => p.CPRINTER_NO == printerNo && p.CSHIFT_NO == shiftNo ).ToList();

            if (list.Count > 0)
            {
                dr[$"PrintQty{shiftNo}"] = list[0].CPRINT_QTY;
                dr[$"VerifyQty{shiftNo}"] = list[0].CVERIFY_QTY;
                dr[$"VerifyRate{shiftNo}"] = list[0].CVERIFY_RATE;

                printQty = list[0].CPRINT_QTY;
                verifyQty = list[0].CVERIFY_QTY;

                if (printQty > 0)
                {
                    dr[$"VerifyRate{shiftNo}"] = Math.Round(verifyQty * 100.0 / printQty, 2);
                }
                else
                {
                    dr[$"VerifyRate{shiftNo}"] = 0;
                }
                
            }
            else
            {
                dr[$"PrintQty{shiftNo}"] = 0;
                dr[$"VerifyQty{shiftNo}"] = 0;
                dr[$"VerifyRate{shiftNo}"] = 0;
            }
            
            return dr;
        }

        private DataRow MakeSummaryPrintCode(DataRow dr, string shiftNo, List<PrintCodeSByPrinterStateDto> codeList, ref int printQty, ref int verifyQty)
        {
            var list = codeList.Where(p =>  p.CSHIFT_NO == shiftNo).ToList();
            double verifyRate = 0;

            if (list.Count > 0)
            {
                printQty = list.Sum(p => p.CPRINT_QTY);
                verifyQty = list.Sum(p => p.CVERIFY_QTY);
                dr[$"PrintQty{shiftNo}"] = printQty;
                dr[$"VerifyQty{shiftNo}"] = verifyQty;
                verifyRate = Math.Round(verifyQty * 100.0 / printQty, 2);
                dr[$"VerifyRate{shiftNo}"] = verifyRate;

            }
            else
            {
                dr[$"PrintQty{shiftNo}"] = 0;
                dr[$"VerifyQty{shiftNo}"] = 0;
                dr[$"VerifyRate{shiftNo}"] = 0;
            }

            return dr;
        }

        private DataRow MakeSummaryPrintCodePerPinter(DataRow dr, string kind, string shiftNo, List<PrintCodeSByPrinterStateDto> codeList)
        {
            var list = codeList.Where(p => p.CTYPE == kind && p.CSHIFT_NO == shiftNo).ToList();

            if (list.Count > 0)
            {
                dr[$"PrintQty{shiftNo}"] = list[0].CPRINT_QTY;
                dr[$"VerifyQty{shiftNo}"] = list[0].CVERIFY_QTY;
                dr[$"VerifyRate{shiftNo}"] = list[0].CVERIFY_RATE;
            }
            else
            {
                dr[$"PrintQty{shiftNo}"] = 0;
                dr[$"VerifyQty{shiftNo}"] = 0;
                dr[$"VerifyRate{shiftNo}"] = 0;
            }

            return dr;
        }

        
        private async Task<bool> SetPnlCodeInfoByTransfer(long id,PnlCodeDto dto)
        { 
            var info = await _db.Queryable<TBL_SFC_PCB_PNL_TRANSFER>().Where(p=>p.CID == id).FirstAsync();

            if (info != null)
            {
                dto.PnlCode = info.CSCAN_BARCODE;
                dto.PrintTime = info.CDATETIME_CREATED;
                dto.PnlCodeType = "内转外";
                dto.PrintType = 4;
                dto.PrinterNo = info.CMACHINE_NAME;
                dto.TransferMode = $"转码(转自：{info.CFROM_ORDER_NO})";
                dto.OrderNo = info.CORDER_NO;
                dto.ItemNo = $"{info.CITEM_NO}.{info.CITEM_VERSION}";
                dto.ItemId = info.CITEM_ID;
            }

            return true;
        }

        private async Task<bool> SetPnlCodeInfo(long id, PnlCodeDto dto)
        {
            var info = await _db.Queryable<TBL_SFC_PCB_PNL>().Where(p => p.CID == id).FirstAsync();

            if (info != null)
            {
                dto.PnlCode = info.CSCAN_BARCODE;
                dto.PrintTime = info.CDATETIME_CREATED;
                
                dto.PrintType = info.printType;
                dto.PrinterNo = info.MachineName;
                if(dto.PrintType == 1)
                {
                    dto.TransferMode = "补码";
                    dto.PnlCodeType = "内转外";
                }
                else if(dto.PrintType == 2)
                {
                    dto.TransferMode = "/";
                    dto.PnlCodeType = "开料";
                }
                else
                {
                    dto.TransferMode = "/";
                    dto.PnlCodeType = "内层";
                }
                
                dto.OrderNo = info.CORDER_NO;
                dto.ItemId = info.CITEM_ID;
                dto.ItemNo = $"{info.CITEM_NO}.{info.CITEM_VERSION}";
            }

            return true;
        }

    }
}
