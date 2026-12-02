using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.Helpers;
using CI.Server.Plugins.PCB.Package.JYDZ.Dto;
using Microsoft.Extensions.Logging;
using Nest;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using SqlSugar;
using System.Data;
using System.Text;

namespace CI.Server.Plugins.PCB.Package.JYDZ.Bll
{
    /// <summary>
    /// Epr数据源
    /// </summary>

    public class ErpDataSource
    {
        private SqlSugarClient _db;
        private ILogger _logger;

        public ErpDataSource(SqlSugarClient db, ILogger logger)
        {
            _db = db;
            _logger = logger;
        }

        /// <summary>
        /// 跟产品编号取订单和包装结存
        /// </summary>
        /// <param name="itemNo"></param>
        /// <returns></returns>
        public async Task<InPkgInitDto> GetOrderAndBalanceByItemNo(string itemNo)
        {
            //_logger.LogInformation($"SaveStatusData参数：{JsonConvert.SerializeObject(model)}");

            var rs = await _db.Ado.GetDataSetAllAsync($@"exec SP_ERP_GET_ORDER_AND_BALANCE '{itemNo}'");

            if (rs == null || rs.Tables.Count != 2)
            {
                throw new  Exception("未查询到订单和结存信息，请核对产品编号");
            }

            if (rs.Tables[0].Rows.Count == 0)
            {
                throw new Exception("该产品编号在包装没有结存");
            }

            if (rs.Tables[1].Rows.Count == 0)//|| rs.Tables[1].Rows[0]["QTY_BACKLOG"] == DBNull.Value
            {
                throw new Exception("未查询到该产品的订单信息");
            }

           

            InPkgInitDto result = new InPkgInitDto
            {
                 BalanceInfo = rs.Tables[0],
                OrderList = rs.Tables[1]
            };
            return result;
        }

        /// <summary>
        /// 根据工单号取订单和包装结存
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public async Task<InPkgInitDto> GetOrderAndBalanceByOrderNo(string orderNo)
        {
            //_logger.LogInformation($"SaveStatusData参数：{JsonConvert.SerializeObject(model)}");

            var rs = await _db.Ado.GetDataSetAllAsync($@"exec SP_ERP_GET_ORDER_AND_BALANCE_BY_ORDER_NO '{orderNo}'");

            if (rs == null || rs.Tables.Count != 2)
            {
                throw new Exception("未查询到订单和结存信息，请核对工单号");
            }

            if (rs.Tables[0].Rows.Count == 0)
            {
                throw new Exception("该工单在包装没有结存");
            }

            if (rs.Tables[1].Rows.Count == 0)
            {
                throw new Exception("未查询到该产品的订单信息");
            }



            InPkgInitDto result = new InPkgInitDto
            {
                BalanceInfo = rs.Tables[0],
                OrderList = rs.Tables[1]
            };
            return result;
        }
    }
}
