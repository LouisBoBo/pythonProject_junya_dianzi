using CI.Server.Infrastructure.BASE;
using CI.Server.Plugins.QM.IPQC.Models;
using NetTaste;
using SqlSugar;
using System.Security.Cryptography;

namespace CI.Server.Plugins.QM.IPQC.Utils
{
    public class InspectRecordFacade
    {
        private readonly SqlSugarClient db;
        public InspectRecordFacade(SqlSugarClient db)
        {
            this.db = db;
        }

        /// <summary>
        /// 新增物理实验室记录
        /// </summary>
        /// <param name="InspectRecord"></param>
        /// <param name="InspectItem"></param>        
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> InsertPlAsync(List<TBL_QM_INSPECT_RECORD> InspectRecord, List<TBL_QM_INSPECTION_RECORD_ITEM> InspectItem, string user)
        {
            foreach (var item in InspectRecord)
            {
                string orderNo = item.CSCAN_BARCODE;
                long orderId = 0;
                if (!string.IsNullOrEmpty(orderNo))
                {
                    TBL_MO moModel = await db.Queryable<TBL_MO>().Where(it => it.CORDER_NO == item.CSCAN_BARCODE).FirstAsync();
                    if (moModel == null)
                    {
                        return Tuple.Create(false, $"工单编号{item.CSCAN_BARCODE}不存在");
                    }
                    orderId = moModel.CID;
                }
                TBL_BD_ITEM itemModel = await db.Queryable<TBL_BD_ITEM>().Where(it => it.CID == item.CITEM_ID).FirstAsync();
                if (itemModel == null)
                {
                    return Tuple.Create(false, $"产品{item.CITEM_NO}不存在");
                }
                TBL_QM_PL_LOG tBL_QM_PL_LOG = new TBL_QM_PL_LOG
                {
                    CUSER_CREATED = user,
                    CDATETIME_CREATED = DateTime.Now,
                    CINSPECT_CODE = item.CINSPECT_CODE,
                    CIS_LAB = "Y",
                    CSCAN_BARCODE = orderNo,
                    // IPQC 1:首件 2：巡检
                    //物理实验室 1：首件 3：批量  
                    // IPQC 的巡检对应 物理实验室的 批量
                    CINSPECT_TYPE = item.CINSPECT_TYPE == 1 ? 1 : 3,
                    CUNIT = item.CUNIT,
                    CSUBMIT_QTY = item.CINSPECT_QTY,
                    CORDER_ID = orderId,
                    CITEM_ID = item.CITEM_ID!.Value,
                    CUSTOMER_CODE = itemModel.CUSTOMER_CODE,
                    CMO_LOT = item.CMO_LOT,
                    CPROCESS_ID = item.CPROCESS_ID,
                    CRESULT = 0,
                    CSTATUS = 1,//0待接收，1已接收待检验，2已检待审核，3审核通过，4审核不通过
                    CSHIFT = (DateTime.Now.Hour > 8 && DateTime.Now.Hour < 20) ? "白班" : "晚班",
                    CSUBMIT_TIME = DateTime.Now,
                    CSUBMIT_USER = user,
                    CRECEIVE_TIME = DateTime.Now,
                    CRECEIVE_USER = user,
                    CTEMPLATE_ID = item.CTEMPLATE_ID,
                };

                var logRes = await db.Insertable(tBL_QM_PL_LOG).ExecuteCommandAsync();
                if (logRes != 1)
                {
                    return Tuple.Create(false, $"新增PL_LOG 主表失败");
                }


                foreach (var temp in InspectItem)
                {
                    TBL_QM_PL_LOG_ITEM inspectRecordItem = new TBL_QM_PL_LOG_ITEM
                    {
                        CPL_LOG_ID = tBL_QM_PL_LOG.CID,
                        CTEMPLATE_ITEM_ID = temp.CTEMPLATE_ITEM_ID,
                        CUSER_CREATED = user,
                        CTEMPLATE_ITEM_CODE = temp.CTEMPLATE_ITEM_CODE,
                        CTEMPLATE_ITEM_NAME = temp.CTEMPLATE_ITEM_NAME,
                        CTEMPLATE_ITEM_DESC = temp.CTEMPLATE_ITEM_DESC,
                        CTEMPLATE_ITEM_TAG = temp.CTEMPLATE_ITEM_TAG,
                        CSUBMIT_REQUEST = temp.CTEMPLATE_ITEM_DESC,
                        CSEQ = temp.CSEQ,
                        CRESULT = 0,
                        CSTANDARD_MIN_VALUE = temp.CSTANDARD_MIN_VALUE,
                        CSTANDARD_MAX_VALUE = temp.CSTANDARD_MAX_VALUE,
                        CTEXTBOX_QTY = temp.CINPUT_COUNT!.Value
                    };

                    var logItemRes = await db.Insertable(inspectRecordItem).ExecuteCommandAsync();
                    if (logItemRes != 1)
                    {
                        return Tuple.Create(false, $"新增PL_LOG_ITEM 子表失败");
                    }
                }
            }

            return Tuple.Create(true, "成功");

        }

    }
}
