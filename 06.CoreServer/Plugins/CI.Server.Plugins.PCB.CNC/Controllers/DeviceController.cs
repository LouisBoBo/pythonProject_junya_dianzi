using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Plugins.PCB.CNC.Models;
using CI.Server.Plugins.PCB.CNC.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using Nest;
using SqlSugar;
using System;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.PCB.CNC
{
    /// <summary>
    /// 设备服务
    /// </summary>
    [Route("api/cnc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "CNC")]
    public class DeviceController : BaseRepository<TBL_EAP_DEVICE>
    {
        public DeviceController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 根据工单获取热熔机设备信息
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetRRJInfoByMoOrder(string orderNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                DeviceGetItemByMoOrderOutput output = new DeviceGetItemByMoOrderOutput();
                TBL_MO model = await DBProvider.MainDB.Queryable<TBL_MO>().Where(a => a.CORDER_NO == orderNo).FirstAsync();
                if (model == null || string.IsNullOrEmpty(model.CORDER_NO))
                {
                    model = await DBProvider.MainDB.Queryable<TBL_MO>().Where(a => SqlFunc.IsNull(a.CMO_LOT, "") == orderNo).FirstAsync();
                }
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = $"工单{orderNo}不存在，请重新扫描";
                    return rst;
                }
                var itemModel = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>().Where(a => a.CID == model.CITEM_ID).FirstAsync();
                if (itemModel == null)
                {
                    rst.Success = false;
                    rst.Content = $"工单{orderNo}对应产品Id不存在，请重新扫描";
                    return rst;
                }

                if (string.IsNullOrWhiteSpace(itemModel.CSIZE_LONG)|| string.IsNullOrWhiteSpace(itemModel.CSIZE_WIDTH) || string.IsNullOrWhiteSpace(itemModel.CCENTER_DISTANSE))
                {
                    rst.Success = false;
                    rst.Content = $"该产品热熔机参数未同步到Mes，请联系工程同步热熔机参数至Mes";
                    return rst;
                }

                output.CITEM_NO = itemModel.CITEM_NO;
                output.CITEM_VERSION = itemModel.CITEM_VERSION;
                
                output.CSIZE_LONG = itemModel.CSIZE_LONG;
                output.CSIZE_WIDTH = itemModel.CSIZE_WIDTH;
                output.CCENTER_DISTANSE = itemModel.CCENTER_DISTANSE;

                rst.Datas = output;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 根据工单获取设备压合pp信息
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetYHPPInfoByMoOrder(string orderNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<DeviceGetYHPPInfoByMoOrderOutput> list = new List<DeviceGetYHPPInfoByMoOrderOutput>();
                
                var p1 = new SugarParameter("@orderNumber", orderNo);
                var datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync($"[192.168.64.8].[sj_v20_live].dbo.dt_getdevyhpp", p1);

                var tgList = await DBProvider.MainDB.Queryable<TBL_MO>()
                    .InnerJoin<TBL_BD_ITEM>((a, b) => a.CITEM_ID == b.CID)
                    .InnerJoin<VM_ERP_TG>((a, b, c) => b.CITEM_NO == c.本厂型号 && b.CITEM_VERSION == c.版本)
                    .Where(a => a.CORDER_NO == orderNo)
                    .Select((a, b, c) =>c)
                    .ToListAsync();

                var lsList = await DBProvider.MainDB.Queryable<TBL_MO>()
                    .InnerJoin<TBL_BD_ITEM>((a, b) => a.CITEM_ID == b.CID)
                    .InnerJoin<VM_ERP_LS>((a, b, c) => b.CITEM_NO == c.本厂型号 && b.CITEM_VERSION == c.版本)
                    .Where(a => a.CORDER_NO == orderNo)
                    .Select((a, b, c) => c)
                    .ToListAsync();

                if (datas != null && datas.Rows.Count > 0)
                {
                    for (int i = 0; i < datas.Rows.Count; i++)
                    {
                        DeviceGetYHPPInfoByMoOrderOutput item = new DeviceGetYHPPInfoByMoOrderOutput()
                        {
                            WORK_ORDER_NUMBER = orderNo
                        };
                        if (datas.Rows[i]["压合PP"] != null)
                        {
                            item.YHPP = datas.Rows[i]["压合PP"].ToString()
                                .Split('+')
                                .ToArray().ToList();
                        }

                        if (datas.Rows[i]["CUSTOMER_PART_NUMBER"] != null)
                        {
                            item.CUSTOMER_PART_NUMBER = datas.Rows[i]["CUSTOMER_PART_NUMBER"].ToString();
                        }

                        if (datas.Rows[i]["CP_REV"] != null)
                        {
                            item.CP_REV = datas.Rows[i]["CP_REV"].ToString();
                        }
                        if (datas.Rows[i]["PARAMETER_VALUE"] != null)
                        {
                            item.PARAMETER_VALUE = datas.Rows[i]["PARAMETER_VALUE"].ToString();
                        }

                        //if (datas.Rows[i]["是否含卤素"] != null)
                        //{
                        //    item.ROHS = datas.Rows[i]["是否含卤素"].ToString();
                        //}

                        if (lsList != null && lsList.Count > 0)
                        {
                            item.ROHS = lsList[0].板材卤素;
                        }

                        if (tgList != null && tgList.Count > 0)
                        {
                            item.TG = tgList[0].板材TG;
                        }

                        list.Add(item);
                    }
                }
                rst.Datas = list;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

    }
}
