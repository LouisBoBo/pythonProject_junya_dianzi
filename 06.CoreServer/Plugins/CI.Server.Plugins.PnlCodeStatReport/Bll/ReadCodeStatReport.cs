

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
    public class ReadCodeStatReport
    {
        private SqlSugarClient _db;


        public ReadCodeStatReport(SqlSugarClient db)
        {
            _db = db;
        }


        /// <summary>
        /// 打码记录查询
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<FunctionResult> SearchReadCodeList(PrintCodeSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();          

            try
            {
                ReadCodeStatDto result = new ReadCodeStatDto();
                // 取读码记录
                result.CodeList = await GetReadCodeList(dto);
                if (string.IsNullOrEmpty(dto.SearchKey))
                {
                    // 生成OK、NG数量
                    SetReadRate(result, dto);
                    result.ShowBar = true;
                }
                else
                {
                    result.ShowBar = false;
                }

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

        /// <summary>
        /// 统计读码器读码率
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<DataTable> StatReaderReadRate(PrintCodeSearchDto dto)
        {
            if (dto.SDate == null || dto.EDate == null)
            {
                throw new Exception("必须指定日期");
            }
            string sDate = ((DateTime)dto.SDate).ToString("yyyy-MM-dd");
            string eDate = ((DateTime)dto.EDate).AddDays(1).ToString("yyyy-MM-dd");
           
            var data = await _db.Ado.GetDataTableAsync($"EXEC [SP_STAT_READ_RATE_BY_READER]  '{sDate}','{eDate}','{dto.PrinterNo}'");
            
            return data;
        }

        public async Task<DataTable> PnlCodeTraceBack(string pnlCodeOrLotNo)
        {
            if (string.IsNullOrEmpty(pnlCodeOrLotNo))
            {
                throw new Exception("工单号或pnl码不能为空");
            }          

            var data = await _db.Ado.GetDataTableAsync($"EXEC [SP_STAT_PNL_TRACEBACK]  '{pnlCodeOrLotNo}'");

            return data;
        }

        

        public async Task<DataTable> GetPnlListByLotNoInReader(string lotNo, string readerNo)
        {
            if (string.IsNullOrEmpty(lotNo) || string.IsNullOrEmpty(readerNo))
            {
                throw new Exception("工单号或pnl码不能为空");
            }

            string sql = $@"select CID,CDATETIME_CREATED,CCONTENT from TBL_SFC_PCB_PNL_LOG where corder_no='{lotNo}' and cmachine_no='{readerNo}'";
            var data = await _db.Ado.GetDataTableAsync(sql);


            return data;
        }


        public async Task<List<TBL_SFC_PCB_PNL_LOG>> GetReadCodeList(PrintCodeSearchDto dto)
        {
            if (dto.SDate == null || dto.EDate == null)
            {
                throw new Exception("必须指定日期");
            }

            var exp = Expressionable.Create<TBL_SFC_PCB_PNL_LOG>();

            exp.And(p => p.CWORK_DAY >= dto.SDate && p.CWORK_DAY < ((DateTime)dto.EDate).AddDays(1));


            if (!string.IsNullOrEmpty(dto.PrinterNo))
            {
                exp.And((a) => a.CMACHINE_NO.Equals(dto.PrinterNo));
            }

            if (!string.IsNullOrEmpty(dto.SearchKey))
            {
                exp.And((a) => a.CCONTENT.Contains(dto.SearchKey) || a.CORDER_NO.Contains(dto.SearchKey) || a.CITEM_NO.Contains(dto.SearchKey));
            }

            if (!string.IsNullOrEmpty(dto.CustCode))
            {
                exp.And((a) => a.CUST_CODE.Equals(dto.CustCode));
            }


            FunctionResult rst = new FunctionResult();
            RefAsync<int> totalNumber = 0;

            var datas = await _db.Queryable<TBL_SFC_PCB_PNL_LOG>().Where(exp.ToExpression())
                   .OrderByDescending(a => a.CID)
                   .ToOffsetPageAsync(dto.PageIndex, dto.PageSize, totalNumber);
            dto.TotalRowCount = totalNumber;
            return datas;
        }


        private void SetReadRate(ReadCodeStatDto readRateDto, PrintCodeSearchDto dto)
        {
            string sql = "";

            string filter = @$" where CWORK_DAY>='{((DateTime)dto.SDate).ToString("yyyy-MM-dd")}'
                and CWORK_DAY<'{((DateTime)dto.EDate).AddDays(1).ToString("yyyy-MM-dd")}'
            ";
            if (!string.IsNullOrEmpty(dto.PrinterNo))
            {
                filter += $" and CMACHINE_NO = '{dto.PrinterNo}'";
            }

            if (!string.IsNullOrEmpty(dto.SearchKey))
            {
                filter += $" and (CCONTENT like  '%{dto.SearchKey}%' or CORDER_NO like  '%{dto.SearchKey}%' or CITEM_NO like  '%{dto.SearchKey}%')";
            }

            sql = $@"select count(cid) CQTY,1 AS KIND from tbl_sfc_pcb_pnl_log {filter}
                UNION ALL
                select count(cid) CQTY,0 AS KIND from TBL_SFC_PCB_PNL_LOG_NG {filter}
                ";
            DataTable dt = _db.Ado.GetDataTable(sql);

            if (dt.Rows.Count == 0)
                return;

            readRateDto.OKQty = GetQty(dt, 1);
            readRateDto.NGQty = GetQty(dt, 0);
            readRateDto.TotalQty = readRateDto.OKQty+readRateDto.NGQty;
            if (readRateDto.TotalQty > 0)
            {
                readRateDto.OKRate = Math.Round(readRateDto.OKQty * 100.0 / readRateDto.TotalQty, 2);
            }
        }

        private int GetQty(DataTable dt, int kind)
        {
            DataRow[] drs = dt.Select($"KIND={kind}");
            if (drs.Length > 0 && drs[0][0] != DBNull.Value)
            {
                return int.Parse(drs[0][0].ToString());
            }
            return 0;
        }

    }
}
