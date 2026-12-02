using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SqlSugar;

namespace CI.Server.Plugins.QM.IPQC
{
    [Route("api/qm/ipqc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "IPQC")]
    public class InspectAuditController : BaseRepository<TBL_QM_INSPECT_RECORD>
    {
        public InspectAuditController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration,
           ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 审核列表:只获取待审核状态数据
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetAuditData(long typeId, long templateId, string orderNo, string itemNo, long? processId, string startTime, string endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                DateTime dts = Convert.ToDateTime(startTime);
                DateTime dte = Convert.ToDateTime(endTime);
                if (processId == null)
                    processId = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD, TBL_BD_PROCESS, TBL_BD_ITEM,
                    view_UserInfo, TBL_NP_TEMPLATE>((a, b, c, d, e) => new object[] {
                        JoinType.Left, a.CPROCESS_ID == b.CID, JoinType.Left, a.CITEM_ID == c.CID, JoinType.Left, a.CINSPECT_USER_NAME == d.UserID,
                        JoinType.Left, a.CTEMPLATE_ID==e.CID
                })
                    .Where(a => a.CSTATUS == 1 && a.CINSPECT_TIME >= dts && a.CINSPECT_TIME <= dte)
                    .WhereIF(typeId != 0, a => a.CINSPECT_TYPE == typeId)
                    .WhereIF(processId != 0, a => a.CPROCESS_ID == processId)
                    .WhereIF(templateId != 0, (a, b, c, d, e) => e.CID == templateId && e.CTEMPLATE_TYPE_ID == 3)
                    .WhereIF(orderNo != "", a => a.CSCAN_BARCODE.Contains(orderNo))
                    .WhereIF(itemNo != "", (a, b, c, d, e) => c.CITEM_NO.Contains(itemNo))
                    .Select((a, b, c, d, e) => new TBL_QM_INSPECT_RECORD
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CPROCESS_NAME = b.CPROCESS_NAME,
                        CITEM_NO = c.CITEM_NO,
                        CDISPLAY_NAME = d.UserName,
                        CTEMPLATE_NAME = e.CTEMPLATE_NAME
                    })
                    .OrderBy(a => a.CDATETIME_CREATED, SqlSugar.OrderByType.Asc)
                    .ToPageListAsync(pageIndex, pageSize, totalCount);
                foreach (var item in datas)
                {
                    if (string.IsNullOrEmpty(item.CMO_LOT))
                    {
                        item.CMO_LOT = item.CSCAN_BARCODE;
                    }
                }
                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 检验记录审核接口
        /// </summary>
        /// <param name="list">记录列表</param>
        [HttpPost]
        public async Task<FunctionResult> SaveAudit(List<TBL_QM_INSPECT_RECORD> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list == null || list.Count == 0)
                {
                    rst.Content = "请先勾选需要审核的记录";
                    rst.Success = false;
                    return rst;
                }
                int okCount = 0;
                int ngCount = 0;
                string msg = "";


                if (string.IsNullOrEmpty(CurrentUserName) || CurrentUserName == "undefined")
                {
                    rst.Content = "请先登录";
                    rst.Success = false;
                    return rst;
                }
                foreach (var obj in list)
                {
                    TBL_QM_INSPECT_RECORD model = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD>().Where(a => a.CID == obj.CID).FirstAsync();
                    if (model == null)
                    {
                        msg = "检验记录数据查询失败";
                        ngCount++;
                        continue;
                    }
                    if (model.CSTATUS == 2 || model.CSTATUS == 3)
                    {
                        msg = $"检验单号{model.CINSPECT_CODE}已审核，不需要重新审核";
                        ngCount++;
                        continue;
                    }
                    string user = CurrentUserName;
                    DateTime dt = DateTime.Now;
                    model.CCHECK_USER_NAME = user;
                    model.CCHECK_TIME = dt;
                    model.CSTATUS = obj.CSTATUS;
                    model.CCHECK_REMARK = obj.CCHECK_REMARK;
                    int intT = await DBProvider.MainDB.Updateable<TBL_QM_INSPECT_RECORD>(model).ExecuteCommandAsync();
                    if (intT != 1)
                    {
                        msg = $"检验单号{model.CINSPECT_CODE}审核失败";
                        ngCount++;
                        continue;
                    }
                    okCount++;
                }
                rst.Content = $"{okCount.ToString()}条记录审核成功，{ngCount.ToString()}条记录审核失败({msg})";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 工单下拉框
        /// </summary>
        /// <param name="condition">关键字查询</param>
        /// <param name="number">获取数量</param>
        [HttpGet]
        public async Task<FunctionResult> GetOrderNo(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD>().Where(x => x.CSCAN_BARCODE.Contains(condition))
                    .Select(x => new
                    {
                        x.CSCAN_BARCODE
                    }).GroupBy(x => x.CSCAN_BARCODE).OrderBy(x => x.CSCAN_BARCODE, SqlSugar.OrderByType.Asc).Take(number).ToListAsync();
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 模糊搜索获取模板数据
        /// </summary>
        /// <param name="condition">关键字查询</param>
        /// <param name="number">获取数量</param>
        [HttpGet]
        public async Task<FunctionResult> GetTemplate(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //只查询模板类型=IPQC模板
                var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>()
                .Where(a => a.CTEMPLATE_TYPE_ID == 3 && (SqlFunc.IsNull(a.CTEMPLATE_CODE, "") + a.CTEMPLATE_NAME).Contains(condition))
                .Select(a => new
                {
                    CTEMPLATE_ID = a.CID,
                    a.CTEMPLATE_NAME
                }).OrderBy(a => a.CTEMPLATE_NAME).Take(number).ToListAsync();
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 模糊搜索获取产品数据
        /// </summary>
        /// <param name="condition">关键字查询</param>
        /// <param name="number">获取数量</param>
        [HttpGet]
        public async Task<FunctionResult> GetItemNo(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_QM_INSPECT_RECORD, TBL_BD_ITEM>((a, b) => new object[] { JoinType.Inner, a.CITEM_ID == b.CID })
                    .Where((a, b) => b.CITEM_NO.Contains(condition))
                    .Select((a, b) => new
                    {
                        b.CITEM_NO
                    }).MergeTable().GroupBy(b => b.CITEM_NO).OrderBy(b => b.CITEM_NO, SqlSugar.OrderByType.Asc).Take(number).ToListAsync();
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 同步生产记录到ERP
        /// </summary>
        /// <param name="startDate"></param>
        /// <returns></returns>

		[HttpGet]
		public async Task<FunctionResult> SyncProductRecord(DateTime startDate)
		{
			FunctionResult rst = new FunctionResult();
            try
            {
                string sql = $@"insert into [192.168.64.8].[sj_v20_live].[dbo].TB_LotPassStation(ID,crtime,lastuptime,lotno,prno,ver,pnlqty,inspecttime,processNo,processName)
	select a.cid,a.CSTART_TIME,a.CSTART_TIME,a.CSCAN_BARCODE,a1.citem_no,a1.CITEM_VERSION,a.CWORK_NUMBER,a.CSTART_TIME,a2.CPROCESS_NO,a2.CPROCESS_NAME from TBL_SFC_WS_LOG a 
	inner join tbl_bd_item a1 on a.citem_id=a1.cid
	inner join TBL_BD_PROCESS a2 on a.CPROCESS_ID=a2.cid
	left join [192.168.64.8].[sj_v20_live].[dbo].TB_LotPassStation b on a.cid=b.id
	where b.id is null and a.CDATETIME_CREATED>='{startDate.ToString("yyyy-MM-dd")}'";

                rst.Datas = await DBProvider.MainDB.Ado.ExecuteCommandAsync(sql);
            }

            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
			return rst;
		}

        /// <summary>
        ///  新增不需要验证的工单
        /// </summary>
        /// <param name="lotNo"></param>
        /// <returns></returns>
		[HttpGet]
		public async Task<FunctionResult> InsertLotNoNotVerify(string lotNo)
		{
			FunctionResult rst = new FunctionResult();
			try
			{
                if (string.IsNullOrEmpty(lotNo))
                {
                    throw new Exception("工单号不能为空");
                }
				string sql = $@"insert into [192.168.64.8].[sj_v20_live].[dbo].T_NOT_VERIFY_LOT(lot_no) values('{lotNo}')";

				rst.Datas = await DBProvider.MainDB.Ado.ExecuteCommandAsync(sql);
			}

			catch (Exception ex)
			{
				rst.Success = false;
				rst.Content = ex.Message;
			}
			return rst;
		}

        /// <summary>
        ///  删除不需要验证的工单
        /// </summary>
        /// <param name="lotNo"></param>
        /// <returns></returns>
		[HttpGet]
		public async Task<FunctionResult> DeleteLotNoNotVerify(string lotNo)
		{
			FunctionResult rst = new FunctionResult();
			try
			{
				if (string.IsNullOrEmpty(lotNo))
				{
					throw new Exception("工单号不能为空");
				}
				string sql = $@"delete from [192.168.64.8].[sj_v20_live].[dbo].T_NOT_VERIFY_LOT where lot_no='{lotNo}'";

				rst.Datas = await DBProvider.MainDB.Ado.ExecuteCommandAsync(sql);
			}

			catch (Exception ex)
			{
				rst.Success = false;
				rst.Content = ex.Message;
			}
			return rst;
		}

		/// <summary>
		///  删除不需要验证的工单
		/// </summary>
		
		/// <returns></returns>
		[HttpGet]
		public async Task<FunctionResult> GetAllLotNotVerify(string lotNo)
		{
			FunctionResult rst = new FunctionResult();
			try
			{
				
				string sql = $@"select * from [192.168.64.8].[sj_v20_live].[dbo].T_NOT_VERIFY_LOT";
                if (!string.IsNullOrEmpty(lotNo))
                {
                    sql += $" where lot_no='{lotNo}'";
                }

				rst.Datas = await DBProvider.MainDB.Ado.GetDataTableAsync(sql);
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
