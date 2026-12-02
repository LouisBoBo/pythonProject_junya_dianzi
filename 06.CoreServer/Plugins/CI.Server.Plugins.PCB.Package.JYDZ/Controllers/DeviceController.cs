using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using Microsoft.AspNetCore.Mvc;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.PCB.Package
{
    [Route("api/Package/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Package")]
    public class DeviceController : BaseRepository<TBL_BD_ITEM>
    {
        public DeviceController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 分拣机LOT卡信息获取
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> GetLotData(LotModel model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrEmpty(model.OrderNo))
                {
                    rst.Success = false;
                    rst.Content = "工单号不能为空！";
                    return rst;
                }

                var mo = await DBProvider.MainDB.Queryable<TBL_MO>().FirstAsync(a => a.CORDER_NO == model.OrderNo);
                if (mo == null)
                {
                    rst.Success = false;
                    rst.Content = $"工单【{model.OrderNo}】不存在！";
                    return rst;
                }

                var itemModel = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>().FirstAsync(a => a.CID == mo.CITEM_ID);
                if (itemModel == null)
                {
                    rst.Success = false;
                    rst.Content = $"工单【{model.OrderNo}】料号信息不存在！";
                    return rst;
                }

                var datas = new LotInfo
                {
                    OrderNo = model.OrderNo,
                    DateCode = mo.CCYCLE,
                    PlanQty = (int)mo.CPLAN_QTY,
                    //SetThick = itemModel.CHEIGHT,
                    CustomerCode = mo.CUST_CODE
                };

                //SET单片重量
                if (itemModel.CITEM_WEIGHT > 0)
                {
                    datas.SETWeight = itemModel.CITEM_WEIGHT;
                }

                var erp_db = DBProvider.GetDB("ERPDB");

                var pro = await erp_db.Ado.SqlQuerySingleAsync<dynamic>($@"select 
                    LotNo=A.WORK_ORDER_NUMBER, --Lot号
                    PNLCount=A.PANELS, --PNL数量
                    SETCount=A.SETS_QTY, --SET数量
                    PCSCount=A.QUAN_SCH, --PCS数量
                    PartId=B.RKEY, --部件Id
                    PartNo=B.MANU_PART_NUMBER, --部件编号
                    PrNo=C.CUSTOMER_PART_NUMBER, --产品编号
                    Ver=C.CP_REV --版本型号
                    from Data0006(nolock) A --工单
                    inner join Data0025(nolock) B on A.BOM_PTR = B.RKEY  --部件
                    inner join Data0050(nolock) C on B.ANCESTOR_PTR = C.RKEY  --产品
                    where A.WORK_ORDER_NUMBER = '{mo.CMO_LOT}'");

                if (pro != null)
                {
                    //料号
                    datas.ItemNO = itemModel.CITEM_NO + pro.Ver;

                    var paramList = await erp_db.Ado.SqlQueryAsync<ERPParamDto>($@"
                        select 
                        PId=B.Rkey,
                        ParamId=C.RKEY,
                        ParamName=C.PARAMETER_DESC,
                        ParamValue=B.PARAMETER_VALUE,
                        ParamUnit=E.UNIT_NAME
                        from Data0025(nolock) A
                        inner join Data0279(nolock) B on B.SOURCE_PTR=A.RKEY
                        inner join Data0278(nolock) C on C.RKEY=B.PARAMETER_PTR
                        left join Data0002(nolock) E on E.RKEY=C.UNIT_PTR --单位
                        where A.RKEY='{pro.PartId}'
                        order by C.PARAMETER_DESC");

                    if (paramList != null && paramList.Count > 0)
                    {
                        //SET长
                        if (decimal.TryParse(paramList.FirstOrDefault(m => m.ParamId == "1227")?.ParamValue, out decimal SetLength))
                        {
                            datas.SetLength = Math.Ceiling(SetLength) + 1;
                        }
                        //SET宽
                        if (decimal.TryParse(paramList.FirstOrDefault(m => m.ParamId == "1228")?.ParamValue, out decimal SetWidth))
                        {
                            datas.SetWidth = Math.Ceiling(SetWidth) + 1;
                        }
                        //拼板数
                        if (int.TryParse(paramList.FirstOrDefault(m => m.ParamId == "1218")?.ParamValue, out int SETCount))
                        {
                            datas.PCSPerSET = SETCount;
                        }
                    }
                }

                var soa = await DBProvider.MainDB.Queryable<TBL_BD_FJZ>().FirstAsync(a => a.OrderNo == model.OrderNo);
                if (soa != null)
                {
                    var soas = await DBProvider.MainDB.Queryable<TBL_BD_FJZ_ITEM>().Where(a => a.CMAIN_ID == soa.CID).Select(x => new ERRDetail()
                    {
                        SetBarcode = x.SETCODE
                    }).ToListAsync();
                    if (soas != null && soas.Count > 0)
                    {
                        datas.ErrSETDetail = soas;
                    }
                }

                rst.Datas = datas;
                rst.Success = true;
                rst.Content = $"工单【{model.OrderNo}】获取成功";
                return rst;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 分拣机分堆结果上传接口
        /// </summary>
        /// <param name="setInfo"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UploadFjzData(SETInfo setInfo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var fjz = new TBL_BD_FJZ
                {
                    CID = YitIdHelper.NextId(),
                    MachineCode = setInfo.MachineCode,
                    OrderNo = setInfo.OrderNo,
                    ItemNo = setInfo.ItemNo,
                    DateCode = setInfo.DateCode,
                    Fail = setInfo.Fail,
                    CORDER_NUMBER = setInfo.CORDER_NUMBER,
                    SortingID = setInfo.SortingID,
                    SortingQRCode = setInfo.SortingQRCode,
                    PCS_OK = setInfo.PCS_OK,
                    PCS_NG = setInfo.PCS_NG,
                    SortingTime = setInfo.SortingTime
                };
                await DBProvider.MainDB.Insertable<TBL_BD_FJZ>(fjz).ExecuteCommandAsync();

                if (setInfo.SETCodeList != null && setInfo.SETCodeList.Count > 0)
                {
                    var fjz_item_list = new List<TBL_BD_FJZ_ITEM>();

                    foreach (var code in setInfo.SETCodeList)
                    {
                        fjz_item_list.Add(new TBL_BD_FJZ_ITEM
                        {
                            CMAIN_ID = fjz.CID,
                            SETCODE = code
                        });
                    }

                    await DBProvider.MainDB.Insertable<TBL_BD_FJZ_ITEM>(fjz_item_list).ExecuteCommandAsync();
                }
                rst.Success = true;
                rst.Content = "上传成功";
                return rst;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
    }
}