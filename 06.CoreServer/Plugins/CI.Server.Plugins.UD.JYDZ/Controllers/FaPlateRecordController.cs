using CI.Server.Infrastructure;
using CI.Server.Plugins.UD.JYDZ.DTO.FaPlate;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System.Data;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.RegularExpressions;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    /// <summary>
    /// 电镀FA记录。工艺部按产品型号发起，后续节点按角色办理。
    /// </summary>
    [Route("api/JYDZ/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class FaPlateRecordController : BaseRepository<TBL_FA_PLATE>
    {
        private const string RoleParent = "PlateFaRole";
        private static readonly string[] Nodes =
        {
            "工艺部申请", "电镀IPQC", "化验室", "蚀刻IPQC", "中测AOI", "工艺工程师审核", "品质工程师确认"
        };
        private static readonly string[] ReviewNodes = { "工艺工程师审核", "品质工程师确认" };
        /// <summary>电流密度、电镀时间的板电是合并格，数组第 2 位空着。</summary>
        private static readonly string[] ThickFields =
        {
            "CTHICK_BOARD_HOLE", "CTHICK_BOARD_SURF", "CTHICK_CU_HOLE", "CTHICK_CU_SURF", "CTHICK_SN_HOLE", "CTHICK_SN_SURF"
        };
        private static readonly string[] AsfFields =
        {
            "CASF_BOARD", null, "CASF_CU_HOLE", "CASF_CU_SURF", "CASF_SN_HOLE", "CASF_SN_SURF"
        };
        private static readonly string[] MinuteFields =
        {
            "CMIN_BOARD", null, "CMIN_CU_HOLE", "CMIN_CU_SURF", "CMIN_SN_HOLE", "CMIN_SN_SURF"
        };
        private static readonly Dictionary<string, PropertyInfo> BillProps =
            typeof(TBL_FA_PLATE).GetProperties().ToDictionary(p => p.Name);

        public FaPlateRecordController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {

        }

        /// <summary>
        /// 我发起的。只看当前账号发起的单据。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> GetMyList(FaPlateQueryDto dto)
        {
            var result = new FunctionResult();
            try
            {
                var account = GetCurrentAccount();
                var (rows, total) = await QueryList(dto, a => a.CAPPLICANT_ACCOUNT == account);
                result.Datas = rows;
                result.TotalRows = total;
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 待处理。当前用户角色命中字典 PlateFaRole 里的节点，且单据未完成。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> GetApproveList(FaPlateQueryDto dto)
        {
            var result = new FunctionResult();
            try
            {
                var nodes = await GetRoleNodes(GetCurrentAccount());
                if (nodes.Count == 0)
                {
                    result.Datas = new List<FaPlateListDto>();
                    result.TotalRows = 0;
                    result.Success = true;
                    return result;
                }
                var (rows, total) = await QueryList(dto, a => nodes.Contains(a.CCURR_NODE) && a.CIS_FINISH == 0);
                result.Datas = rows;
                result.TotalRows = total;
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 查询全部单据。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> GetQueryList(FaPlateQueryDto dto)
        {
            var result = new FunctionResult();
            try
            {
                var (rows, total) = await QueryList(dto, null);
                result.Datas = rows;
                result.TotalRows = total;
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 读取一张记录和流转记录。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetDetail(long id)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var bill = LoadBill(db, id);
                if (bill == null)
                {
                    result.Success = false;
                    result.Content = "记录不存在";
                    return result;
                }
                var logs = await db.Queryable<TBL_FA_PLATE_LOG>()
                    .Where(a => a.CBILL_ID == id && a.CSTATE == "A")
                    .OrderBy(a => a.CACTION_TIME, OrderByType.Asc)
                    .Select(a => new FaPlateLogDto
                    {
                        CNODE_NAME = a.CNODE_NAME,
                        CACTION_TYPE = a.CACTION_TYPE,
                        CTO_NODE = a.CTO_NODE,
                        CACTOR_NAME = a.CACTOR_NAME,
                        CACTION_TIME = a.CACTION_TIME,
                        CREMARK = a.CREMARK
                    }).ToListAsync();
                result.Datas = ToDetail(bill, logs);
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 保存或提交工艺部填写的第一至三节。提交后进入电镀IPQC。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> SaveLaunch(FaPlateSaveDto dto)
        {
            var result = new FunctionResult();
            try
            {
                dto ??= new FaPlateSaveDto();
                if (string.IsNullOrWhiteSpace(dto.CITEM_NO))
                {
                    result.Success = false;
                    result.Content = "请选择产品型号";
                    return result;
                }
                var db = DBProvider.MainDB;
                var account = GetCurrentAccount();
                var name = await GetDisplayName(account);
                var now = DateTime.Now;
                TBL_FA_PLATE bill;
                var isNew = dto.CID <= 0;
                if (isNew)
                {
                    bill = new TBL_FA_PLATE
                    {
                        CID = YitIdHelper.NextId(),
                        CBILL_NO = await NextBillNo(db),
                        CAPPLICANT_ACCOUNT = account,
                        CAPPLICANT_NAME = name,
                        CAPPLICANT_DEPT = await GetDeptName(account),
                        CAPPLY_TIME = now,
                        CUSER_CREATED = account,
                        CDATETIME_CREATED = now,
                        CSTATE = "A",
                        CCURR_NODE = "工艺部申请"
                    };
                }
                else
                {
                    bill = LoadBill(db, dto.CID);
                    if (bill == null)
                    {
                        result.Success = false;
                        result.Content = "记录不存在";
                        return result;
                    }
                    if (!string.Equals(bill.CAPPLICANT_ACCOUNT, account, StringComparison.OrdinalIgnoreCase))
                    {
                        result.Success = false;
                        result.Content = "只能修改自己申请的单据";
                        return result;
                    }
                    if (bill.CCURR_NODE != "工艺部申请")
                    {
                        result.Success = false;
                        result.Content = "当前节点不能修改申请资料";
                        return result;
                    }
                }
                CopyLaunch(bill, dto);
                if (string.IsNullOrWhiteSpace(bill.CMAKER)) bill.CMAKER = name;
                var fromNode = string.IsNullOrWhiteSpace(bill.CCURR_NODE) ? "工艺部申请" : bill.CCURR_NODE;
                if (dto.Submit)
                {
                    bill.CCURR_NODE = "电镀IPQC";
                    bill.CSTATUS = "流转中";
                }
                else if (bill.CSTATUS != "已退回")
                {
                    bill.CCURR_NODE = "工艺部申请";
                    bill.CSTATUS = "未提交";
                }
                bill.CIS_FINISH = 0;
                bill.CFINISH_TIME = null;
                bill.CUSER_MODIFIED = account;
                bill.CDATETIME_MODIFIED = now;
                if (isNew) await db.Insertable(bill).ExecuteCommandAsync();
                else await db.Updateable(bill).ExecuteCommandAsync();
                await AddLog(db, bill.CID, fromNode, dto.Submit ? "提交" : "保存", bill.CCURR_NODE, account, name, dto.CDEAL_CONTENT, now);
                result.Datas = bill.CID;
                result.Content = dto.Submit ? "已提交" : "已保存";
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 办理当前节点。填写节点写入对应区域，审核节点只签字并前进。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> Approve(FaPlateSaveDto dto)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var bill = LoadBill(db, dto.CID);
                if (bill == null || bill.CIS_FINISH == 1)
                {
                    result.Success = false;
                    result.Content = "记录不存在或已完成";
                    return result;
                }
                var account = GetCurrentAccount();
                var nodes = await GetRoleNodes(account);
                if (!nodes.Contains(bill.CCURR_NODE))
                {
                    result.Success = false;
                    result.Content = "当前账号不能办理这个节点";
                    return result;
                }
                var name = await GetDisplayName(account);
                var now = DateTime.Now;
                var fromNode = bill.CCURR_NODE;
                CopyNode(bill, dto, fromNode);
                if (fromNode == "工艺工程师审核") bill.CAUDITOR = name;
                if (fromNode == "品质工程师确认") bill.CQA = name;
                var next = NextNode(fromNode);
                bill.CCURR_NODE = next;
                bill.CUSER_MODIFIED = account;
                bill.CDATETIME_MODIFIED = now;
                if (next == "已完成")
                {
                    bill.CSTATUS = "已完成";
                    bill.CIS_FINISH = 1;
                    bill.CFINISH_TIME = now;
                }
                else
                {
                    bill.CSTATUS = "流转中";
                    bill.CIS_FINISH = 0;
                }
                await db.Updateable(bill).ExecuteCommandAsync();
                await AddLog(db, bill.CID, fromNode, ReviewNodes.Contains(fromNode) ? "通过" : "提交", next, account, name, dto.CDEAL_CONTENT, now);
                result.Content = "提交成功";
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 驳回到当前节点之前的环节。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> Reject(FaPlateRejectDto dto)
        {
            var result = new FunctionResult();
            try
            {
                if (dto == null || string.IsNullOrWhiteSpace(dto.CRETURN_NODE))
                {
                    result.Success = false;
                    result.Content = "请选择退回节点";
                    return result;
                }
                if (string.IsNullOrWhiteSpace(dto.CDEAL_CONTENT))
                {
                    result.Success = false;
                    result.Content = "请填写驳回意见";
                    return result;
                }
                var db = DBProvider.MainDB;
                var bill = LoadBill(db, dto.CID);
                if (bill == null || bill.CIS_FINISH == 1)
                {
                    result.Success = false;
                    result.Content = "记录不存在或已完成";
                    return result;
                }
                var account = GetCurrentAccount();
                var nodes = await GetRoleNodes(account);
                if (!nodes.Contains(bill.CCURR_NODE))
                {
                    result.Success = false;
                    result.Content = "当前账号不能办理这个节点";
                    return result;
                }
                var currentIndex = Array.IndexOf(Nodes, bill.CCURR_NODE);
                var returnIndex = Array.IndexOf(Nodes, dto.CRETURN_NODE);
                if (returnIndex < 0 || returnIndex >= currentIndex)
                {
                    result.Success = false;
                    result.Content = "退回节点必须在当前节点之前";
                    return result;
                }
                var name = await GetDisplayName(account);
                var now = DateTime.Now;
                var fromNode = bill.CCURR_NODE;
                if (returnIndex < Array.IndexOf(Nodes, "工艺工程师审核"))
                {
                    bill.CAUDITOR = null;
                    bill.CQA = null;
                }
                else if (returnIndex < Array.IndexOf(Nodes, "品质工程师确认"))
                {
                    bill.CQA = null;
                }
                bill.CCURR_NODE = dto.CRETURN_NODE;
                bill.CSTATUS = "已退回";
                bill.CIS_FINISH = 0;
                bill.CFINISH_TIME = null;
                bill.CUSER_MODIFIED = account;
                bill.CDATETIME_MODIFIED = now;
                await db.Updateable(bill).ExecuteCommandAsync();
                await AddLog(db, bill.CID, fromNode, "驳回", dto.CRETURN_NODE, account, name, dto.CDEAL_CONTENT, now);
                result.Content = "已驳回";
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 按产品型号搜索料号和版本。同一料号加同一版本只返回一条。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetItems(string condition, int pageIndex = 1, int pageSize = 20)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;

                var total = await db.Ado.SqlQuerySingleAsync<int>(@"
                    SELECT COUNT(1)
                    FROM (
                        SELECT a.CITEM_NO, ISNULL(a.CITEM_VERSION, '') AS CITEM_VERSION
                        FROM TBL_BD_ITEM a
                        WHERE (a.CSTATE = 'A' OR a.CSTATE IS NULL OR a.CSTATE = '')
                          AND (@kw = '' OR a.CITEM_NO LIKE '%' + @kw + '%')
                        GROUP BY a.CITEM_NO, ISNULL(a.CITEM_VERSION, '')
                    ) t", new SugarParameter("@kw", condition));
                var rows = await db.Ado.SqlQueryAsync<ItemOption>(@"
                    SELECT t.CITEM_NO, t.CITEM_VERSION, c.CUSTOMER_CODE, c.CUSTOMER_NAME
                    FROM (
                        SELECT a.CITEM_NO, ISNULL(a.CITEM_VERSION, '') AS CITEM_VERSION
                        FROM TBL_BD_ITEM a
                        WHERE (a.CSTATE = 'A' OR a.CSTATE IS NULL OR a.CSTATE = '') AND (@kw = '' OR a.CITEM_NO LIKE '%' + @kw + '%')
                        GROUP BY a.CITEM_NO, ISNULL(a.CITEM_VERSION, '')
                    ) t
                    OUTER APPLY (
                        SELECT TOP 1 a.CUSTOMER_CODE, b.CUSTOMER_NAME
                        FROM TBL_BD_ITEM a
                        LEFT JOIN TBL_BD_CUSTOMER b ON a.CUSTOMER_CODE = b.CUSTOMER_NO
                        WHERE a.CITEM_NO = t.CITEM_NO AND ISNULL(a.CITEM_VERSION, '') = t.CITEM_VERSION AND (a.CSTATE = 'A' OR a.CSTATE IS NULL OR a.CSTATE = '')
                        ORDER BY a.CID DESC
                    ) c
                    ORDER BY t.CITEM_NO, t.CITEM_VERSION
                    OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY",
                    new SugarParameter("@kw", condition),
                    new SugarParameter("@skip", (pageIndex - 1) * pageSize),
                    new SugarParameter("@take", pageSize));
                result.Datas = rows;
                result.TotalRows = total;
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 用产品型号和版本读取 ERP MI。Data0050.CUSTOMER_PART_NUMBER 是本厂产品编号。
        /// </summary>
        [HttpGet]
        public FunctionResult GetMi(string itemNo, string version)
        {
            var result = new FunctionResult();
            try
            {
                if (string.IsNullOrWhiteSpace(itemNo))
                {
                    result.Success = false;
                    result.Content = "请选择产品型号";
                    return result;
                }
                var erp = DBProvider.GetDB("ERPDB");
                var ver = version ?? "";
                var head = erp.Ado.SqlQuery<MiHead>(@"
                    select top 1
                        BoardThick = cast(A.FG_THICK as varchar(50)),
                        OuterOz = cast(A.outer_oz as varchar(50)),
                        Surface = cast(A.eng_tp as varchar(100))
                    from Data0050(nolock) A
                    where A.CUSTOMER_PART_NUMBER = @itemNo and A.CP_REV = @ver",
                    new SugarParameter("@itemNo", itemNo),
                    new SugarParameter("@ver", ver)).FirstOrDefault();
                if (head == null)
                {
                    result.Success = false;
                    result.Content = "ERP中未找到该产品型号和版本的MI";
                    return result;
                }
                var dto = new FaPlateMiDto
                {
                    CBOARD_THICK = NumberText(head.BoardThick),
                    CSURFACE = Clean(head.Surface)
                };
                SplitOz(dto, head.OuterOz);
                var globals = erp.Ado.SqlQuery<MiParam>(@"
                    select ParamName = C.PARAMETER_DESC, ParamValue = cast(B.PARAMETER_VALUE as varchar(200)), StepName = ''
                    from Data0050(nolock) P
                    inner join Data0025(nolock) A on A.ANCESTOR_PTR = P.RKEY and A.PARENT_PTR = 0
                    inner join Data0279(nolock) B on B.SOURCE_PTR = A.RKEY
                    inner join Data0278(nolock) C on C.RKEY = B.PARAMETER_PTR
                    where P.CUSTOMER_PART_NUMBER = @itemNo and P.CP_REV = @ver",
                    new SugarParameter("@itemNo", itemNo),
                    new SugarParameter("@ver", ver));
                var steps = erp.Ado.SqlQuery<MiParam>(@"
                    select ParamName = D.PARAMETER_DESC, ParamValue = cast(C.PARAMETER_VALUE as varchar(200)), StepName = E.DEPT_NAME
                    from Data0050(nolock) P
                    inner join Data0025(nolock) A on A.ANCESTOR_PTR = P.RKEY and A.PARENT_PTR = 0
                    inner join Data0038(nolock) B on B.SOURCE_PTR = A.RKEY and B.FLOW_NO = 0
                    inner join Data0494(nolock) C on C.ROUTE_STEP_PTR = B.RKEY
                    inner join Data0278(nolock) D on D.RKEY = C.PARAMETER_PTR
                    left join Data0034(nolock) E on E.RKEY = B.DEPT_PTR
                    where P.CUSTOMER_PART_NUMBER = @itemNo and P.CP_REV = @ver",
                    new SugarParameter("@itemNo", itemNo),
                    new SugarParameter("@ver", ver));
                foreach (var item in globals) ApplyParam(dto, item, false);
                foreach (var item in steps) ApplyParam(dto, item, (item.StepName ?? "").Contains("电镀"));
                var customers = erp.Ado.SqlQuery<FaPlateCustomerDto>(@"
                    select distinct CCUST_CODE = C.CUST_CODE, CCUSTOMER_NAME = C.CUSTOMER_NAME
                    from Data0050(nolock) A
                    inner join Data0059(nolock) B on B.cust_part_ptr = A.RKEY
                    inner join Data0010(nolock) C on C.RKEY = B.customer_ptr
                    where A.CUSTOMER_PART_NUMBER = @itemNo and A.CP_REV = @ver",
                    new SugarParameter("@itemNo", itemNo),
                    new SugarParameter("@ver", ver));
                dto.Customers = customers.Where(a => !string.IsNullOrWhiteSpace(a.CCUSTOMER_NAME)).ToList();
                result.Datas = dto;
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 当前账号能办理的节点名称。字典父编码 PlateFaRole，字典代码等于角色编码。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetUserRole(string userName)
        {
            var result = new FunctionResult();
            try
            {
                var account = string.IsNullOrWhiteSpace(userName) ? GetCurrentAccount() : userName.Trim();
                result.Datas = await GetRoleNodes(account);
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 公共查询方法
        /// </summary>
        private async Task<(List<FaPlateListDto> rows, int total)> QueryList(FaPlateQueryDto dto, Expression<Func<TBL_FA_PLATE, bool>>? extra)
        {
            dto ??= new FaPlateQueryDto();
            var db = DBProvider.MainDB;
            RefAsync<int> total = 0;
            var query = db.Queryable<TBL_FA_PLATE>().Where(a => a.CSTATE == "A");
            if (extra != null) query = query.Where(extra);
            query = query
                .WhereIF(dto.StartTime.HasValue, a => a.CAPPLY_TIME >= dto.StartTime)
                .WhereIF(dto.EndTime.HasValue, a => a.CAPPLY_TIME < dto.EndTime!.Value.AddDays(1))
                .WhereIF(dto.FinishStatus == "0", a => a.CIS_FINISH == 0)
                .WhereIF(dto.FinishStatus == "1", a => a.CIS_FINISH == 1)
                .WhereIF(!string.IsNullOrWhiteSpace(dto.ItemNo), a => a.CITEM_NO.Contains(dto.ItemNo))
                .WhereIF(!string.IsNullOrWhiteSpace(dto.BillNo), a => a.CBILL_NO.Contains(dto.BillNo))
                .WhereIF(!string.IsNullOrWhiteSpace(dto.CustomerCode), a => a.CCUSTOMER_NAME.Contains(dto.CustomerCode))
                .WhereIF(!string.IsNullOrWhiteSpace(dto.ApplyName), a => a.CAPPLICANT_NAME.Contains(dto.ApplyName))
                .WhereIF(!string.IsNullOrWhiteSpace(dto.CurrNode), a => a.CCURR_NODE == dto.CurrNode);
            var pageIndex = dto.PageIndex < 1 ? 1 : dto.PageIndex;
            var pageSize = dto.PageSize < 1 ? 20 : dto.PageSize;
            var rows = await query.OrderBy(a => a.CAPPLY_TIME, OrderByType.Desc)
                .Select(a => new FaPlateListDto
                {
                    CID = a.CID,
                    CBILL_NO = a.CBILL_NO,
                    CITEM_NO = a.CITEM_NO,
                    CITEM_VERSION = a.CITEM_VERSION,
                    CCUSTOMER_NAME = a.CCUSTOMER_NAME,
                    CCURR_NODE = a.CCURR_NODE,
                    CAPPLICANT_NAME = a.CAPPLICANT_NAME,
                    CAPPLICANT_DEPT = a.CAPPLICANT_DEPT,
                    CAPPLY_TIME = a.CAPPLY_TIME,
                    CSTATUS = a.CSTATUS,
                    CIS_FINISH = a.CIS_FINISH
                }).ToPageListAsync(pageIndex, pageSize, total);
            return (rows, total.Value);
        }

        private static void CopyLaunch(TBL_FA_PLATE bill, FaPlateSaveDto dto)
        {
            bill.CLINE = Clean(dto.CLINE);
            bill.CFA_DATE = dto.CFA_DATE;
            bill.CITEM_NO = Clean(dto.CITEM_NO);
            bill.CITEM_VERSION = Clean(dto.CITEM_VERSION);
            bill.CCUSTOMER_NAME = Clean(dto.CCUSTOMER_NAME);
            bill.CSURFACE = Clean(dto.CSURFACE);
            bill.CAB_TYPE = Clean(dto.CAB_TYPE);
            bill.CBOARD_LEN = Clean(dto.CBOARD_LEN);
            bill.CBOARD_WID = Clean(dto.CBOARD_WID);
            bill.CMIN_LINE_W = Clean(dto.CMIN_LINE_W);
            bill.CMIN_LINE_S = Clean(dto.CMIN_LINE_S);
            bill.CBOARD_THICK = Clean(dto.CBOARD_THICK);
            bill.CMIN_HOLE = Clean(dto.CMIN_HOLE);
            bill.CASPECT_L = Clean(dto.CASPECT_L);
            bill.CASPECT_R = Clean(dto.CASPECT_R);
            bill.CBASE_CU1 = Clean(dto.CBASE_CU1);
            bill.CBASE_CU2 = Clean(dto.CBASE_CU2);
            bill.CTL_PCT = Clean(dto.CTL_PCT);
            bill.CBL_PCT = Clean(dto.CBL_PCT);
            bill.CTL_FT = Clean(dto.CTL_FT);
            bill.CBL_FT = Clean(dto.CBL_FT);
            WriteIndexed(bill, ThickFields, dto.Thick);
            WriteIndexed(bill, AsfFields, dto.Asf);
            WriteIndexed(bill, MinuteFields, dto.Minutes);
            bill.CCLAMP = Clean(dto.CCLAMP);
            bill.CQTY = Clean(dto.CQTY);
            bill.CEDGE_BAR = Clean(dto.CEDGE_BAR);
            bill.CTANK_NO = Clean(dto.CTANK_NO);
            bill.CMAKER = Clean(dto.CMAKER);
        }

        private static void CopyNode(TBL_FA_PLATE bill, FaPlateSaveDto dto, string node)
        {
            if (node == "电镀IPQC")
            {
                for (var row = 1; row <= 4; row++)
                {
                    for (var col = 1; col <= 9; col++)
                    {
                        var value = dto.CuPoints != null && dto.CuPoints.Count >= row && dto.CuPoints[row - 1] != null && dto.CuPoints[row - 1].Count >= col
                            ? dto.CuPoints[row - 1][col - 1]
                            : null;
                        SetProp(bill, $"CCU_P{row}_{col:00}", value);
                    }
                }
            }
            else if (node == "化验室")
            {
                for (var i = 1; i <= 4; i++)
                {
                    var slice = dto.Slice != null && dto.Slice.Count >= i ? dto.Slice[i - 1] : null;
                    SetProp(bill, $"CSLICE{i}_WALL_CU", slice?.WallCu);
                    SetProp(bill, $"CSLICE{i}_SURF_CU", slice?.SurfCu);
                    SetProp(bill, $"CSLICE{i}_WALL_SN", slice?.WallSn);
                    SetProp(bill, $"CSLICE{i}_SURF_SN", slice?.SurfSn);
                }
                bill.CCU_JUDGE = Clean(dto.CCU_JUDGE);
                bill.CCU_USER = Clean(dto.CCU_USER);
                bill.CCU_JUDGE_DIMM = Clean(dto.CCU_JUDGE_DIMM);
                bill.CCU_USER_DIMM = Clean(dto.CCU_USER_DIMM);
            }
            else if (node == "蚀刻IPQC")
            {
                for (var i = 1; i <= 6; i++)
                {
                    var hole = dto.Holes != null && dto.Holes.Count >= i ? dto.Holes[i - 1] : null;
                    SetProp(bill, $"CHOLE{i}_REQUIRE", hole?.Require);
                    SetProp(bill, $"CHOLE{i}_ACTUAL", hole?.Actual);
                    SetProp(bill, $"CHOLE{i}_RESULT", hole?.Result);
                }
                bill.CAPPEAR_ACTUAL = Clean(dto.CAPPEAR_ACTUAL);
                bill.CREQ_LINE = Clean(dto.CREQ_LINE);
                bill.CACT_LINE = Clean(dto.CACT_LINE);
                bill.CETCH_RESULT = Clean(dto.CETCH_RESULT);
                bill.CETCH_USER_LEFT = Clean(dto.CETCH_USER_LEFT);
                bill.CETCH_USER_RIGHT = Clean(dto.CETCH_USER_RIGHT);
            }
            else if (node == "中测AOI")
            {
                bill.CREMARK = Clean(dto.CREMARK);
            }
        }

        private static FaPlateDetailDto ToDetail(TBL_FA_PLATE bill, List<FaPlateLogDto> logs)
        {
            var dto = new FaPlateDetailDto
            {
                CID = bill.CID,
                CBILL_NO = bill.CBILL_NO,
                CSTATUS = bill.CSTATUS,
                CIS_FINISH = bill.CIS_FINISH,
                CCURR_NODE = bill.CCURR_NODE,
                CAPPLICANT_NAME = bill.CAPPLICANT_NAME,
                CAPPLICANT_DEPT = bill.CAPPLICANT_DEPT,
                CAPPLY_TIME = bill.CAPPLY_TIME,
                CLINE = bill.CLINE,
                CFA_DATE = bill.CFA_DATE,
                CITEM_NO = bill.CITEM_NO,
                CITEM_VERSION = bill.CITEM_VERSION,
                CCUSTOMER_NAME = bill.CCUSTOMER_NAME,
                CSURFACE = bill.CSURFACE,
                CAB_TYPE = bill.CAB_TYPE,
                CBOARD_LEN = bill.CBOARD_LEN,
                CBOARD_WID = bill.CBOARD_WID,
                CMIN_LINE_W = bill.CMIN_LINE_W,
                CMIN_LINE_S = bill.CMIN_LINE_S,
                CBOARD_THICK = bill.CBOARD_THICK,
                CMIN_HOLE = bill.CMIN_HOLE,
                CASPECT_L = bill.CASPECT_L,
                CASPECT_R = bill.CASPECT_R,
                CBASE_CU1 = bill.CBASE_CU1,
                CBASE_CU2 = bill.CBASE_CU2,
                CTL_PCT = bill.CTL_PCT,
                CBL_PCT = bill.CBL_PCT,
                CTL_FT = bill.CTL_FT,
                CBL_FT = bill.CBL_FT,
                Thick = ReadIndexed(bill, ThickFields),
                Asf = ReadIndexed(bill, AsfFields),
                Minutes = ReadIndexed(bill, MinuteFields),
                CCLAMP = bill.CCLAMP,
                CQTY = bill.CQTY,
                CEDGE_BAR = bill.CEDGE_BAR,
                CTANK_NO = bill.CTANK_NO,
                CMAKER = bill.CMAKER,
                CAUDITOR = bill.CAUDITOR,
                CQA = bill.CQA,
                CCU_JUDGE = bill.CCU_JUDGE,
                CCU_USER = bill.CCU_USER,
                CCU_JUDGE_DIMM = bill.CCU_JUDGE_DIMM,
                CCU_USER_DIMM = bill.CCU_USER_DIMM,
                CAPPEAR_ACTUAL = bill.CAPPEAR_ACTUAL,
                CREQ_LINE = bill.CREQ_LINE,
                CACT_LINE = bill.CACT_LINE,
                CETCH_RESULT = bill.CETCH_RESULT,
                CETCH_USER_LEFT = bill.CETCH_USER_LEFT,
                CETCH_USER_RIGHT = bill.CETCH_USER_RIGHT,
                CREMARK = bill.CREMARK,
                Logs = logs ?? new List<FaPlateLogDto>()
            };
            dto.CuPoints = new List<List<string>>();
            for (var row = 1; row <= 4; row++)
            {
                var line = new List<string>();
                for (var col = 1; col <= 9; col++) line.Add(GetProp(bill, $"CCU_P{row}_{col:00}") ?? "");
                dto.CuPoints.Add(line);
            }
            dto.Slice = new List<FaPlateSliceDto>();
            for (var i = 1; i <= 4; i++)
            {
                dto.Slice.Add(new FaPlateSliceDto
                {
                    WallCu = GetProp(bill, $"CSLICE{i}_WALL_CU"),
                    SurfCu = GetProp(bill, $"CSLICE{i}_SURF_CU"),
                    WallSn = GetProp(bill, $"CSLICE{i}_WALL_SN"),
                    SurfSn = GetProp(bill, $"CSLICE{i}_SURF_SN")
                });
            }
            dto.Holes = new List<FaPlateHoleDto>();
            for (var i = 1; i <= 6; i++)
            {
                dto.Holes.Add(new FaPlateHoleDto
                {
                    Require = GetProp(bill, $"CHOLE{i}_REQUIRE"),
                    Actual = GetProp(bill, $"CHOLE{i}_ACTUAL"),
                    Result = GetProp(bill, $"CHOLE{i}_RESULT")
                });
            }
            return dto;
        }

        private static void ApplyParam(FaPlateMiDto dto, MiParam item, bool platingStep)
        {
            var name = (item.ParamName ?? "").Replace(" ", "");
            var value = Clean(item.ParamValue);
            if (name.Length == 0 || value == null) return;
            var overwrite = platingStep;
            if (name.Contains("表面处理")) Put(dto.CSURFACE, v => dto.CSURFACE = v, value, overwrite);
            else if (name.Contains("线宽") && name.Contains("线距")) FillLine(dto, value, overwrite);
            else if (name.Contains("最小线宽") || (name.Contains("线宽") && name.Contains("最小"))) FillLine(dto, value, overwrite);
            else if (name.Contains("最小线距") || (name.Contains("线距") && name.Contains("最小"))) Put(dto.CMIN_LINE_S, v => dto.CMIN_LINE_S = v, NumberText(value), overwrite);
            else if (name.Contains("最小孔径") || name.Contains("最小钻孔") || name.Contains("最小钻咀")) Put(dto.CMIN_HOLE, v => dto.CMIN_HOLE = v, value, overwrite);
            else if (name.Contains("生产板") || name.Contains("拼板尺寸") || name.Contains("PNL")) FillSize(dto, value, overwrite);
            else if (name.Contains("电镀面积")) FillArea(dto, name, value, overwrite);
            else if (name.Contains("孔铜") && !name.Contains("锡")) PutThick(dto, name.Contains("图形") ? 2 : 0, value, overwrite);
            else if ((name.Contains("表铜") || name.Contains("面铜")) && !name.Contains("锡")) PutThick(dto, name.Contains("图形") ? 3 : 1, value, overwrite);
            else if (name.Contains("孔壁锡") || name.Contains("孔锡")) PutThick(dto, 4, value, overwrite);
            else if (name.Contains("表面锡") || name.Contains("面锡") || name.Contains("表锡")) PutThick(dto, 5, value, overwrite);
        }

        /// <summary>线宽/线距拆进两个格子。单独一个数时只填线宽。</summary>
        private static void FillLine(FaPlateMiDto dto, string value, bool overwrite)
        {
            var parts = value.Split(new[] { '/', '／' }, StringSplitOptions.None);
            Put(dto.CMIN_LINE_W, v => dto.CMIN_LINE_W = v, NumberText(parts[0]), overwrite);
            if (parts.Length > 1) Put(dto.CMIN_LINE_S, v => dto.CMIN_LINE_S = v, NumberText(parts[1]), overwrite);
        }

        private static void FillSize(FaPlateMiDto dto, string value, bool overwrite)
        {
            var match = Regex.Match(value, @"(\d+(\.\d+)?)\s*[xX×*]\s*(\d+(\.\d+)?)");
            if (!match.Success) return;
            Put(dto.CBOARD_LEN, v => dto.CBOARD_LEN = v, match.Groups[1].Value, overwrite);
            Put(dto.CBOARD_WID, v => dto.CBOARD_WID = v, match.Groups[3].Value, overwrite);
        }

        private static void FillArea(FaPlateMiDto dto, string name, string value, bool overwrite)
        {
            var top = name.Contains("TL") || name.Contains("顶") || name.Contains("元件") || name.Contains("C面");
            var bottom = name.Contains("BL") || name.Contains("底") || name.Contains("焊接") || name.Contains("S面");
            var percent = name.Contains("%") || name.Contains("百分比") || value.Contains("%");
            if (top && percent) Put(dto.CTL_PCT, v => dto.CTL_PCT = v, value, overwrite);
            else if (bottom && percent) Put(dto.CBL_PCT, v => dto.CBL_PCT = v, value, overwrite);
            else if (top) Put(dto.CTL_FT, v => dto.CTL_FT = v, value, overwrite);
            else if (bottom) Put(dto.CBL_FT, v => dto.CBL_FT = v, value, overwrite);
        }

        private static void PutThick(FaPlateMiDto dto, int index, string value, bool overwrite)
        {
            if (dto.Thick == null || dto.Thick.Count <= index) return;
            if (overwrite || string.IsNullOrWhiteSpace(dto.Thick[index])) dto.Thick[index] = value;
        }

        private static void Put(string current, Action<string> set, string value, bool overwrite)
        {
            if (overwrite || string.IsNullOrWhiteSpace(current)) set(value);
        }

        private static void SplitOz(FaPlateMiDto dto, string oz)
        {
            var text = Clean(oz);
            if (text == null) return;
            var parts = text.Split(new[] { '/', '／' }, StringSplitOptions.None);
            var first = NumberText(parts[0]);
            if (first != null) dto.CBASE_CU1 = first;
            if (parts.Length > 1)
            {
                var second = NumberText(parts[1]);
                if (second != null) dto.CBASE_CU2 = second;
            }
        }

        /// <summary>去掉 mm、OZ 这类单位，只留数值。斜杠和空格也去掉。</summary>
        private static string NumberText(string value)
        {
            var text = Clean(value);
            if (text == null) return null;
            text = Regex.Replace(text, @"mm|mil|μm|um|oz", "", RegexOptions.IgnoreCase);
            text = text.Trim(' ', '/', '／');
            return string.IsNullOrWhiteSpace(text) ? null : text;
        }

        /// <summary>
        /// 新建申请时生成单号，格式 FA + yyyyMMdd + 4位流水，例如 FA202611180001。由程序取号，不使用触发器。
        /// </summary>
        private async Task<string> NextBillNo(ISqlSugarClient db)
        {
            var date = DateTime.Now.ToString("yyyyMMdd");
            var sequence = await db.Ado.SqlQuerySingleAsync<long>(@"
                SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
                BEGIN TRANSACTION;
                DECLARE @value BIGINT;
                SELECT @value = CLAST_SEQUENCE + 1
                FROM TBL_FA_PLATE_NO_SEQUENCE WITH (UPDLOCK, HOLDLOCK)
                WHERE CNO_PREFIX = @prefix AND CNO_DATE = @date;
                IF @value IS NULL
                BEGIN
                    SET @value = 1;
                    INSERT INTO TBL_FA_PLATE_NO_SEQUENCE
                        (CID, CNO_PREFIX, CNO_DATE, CLAST_SEQUENCE, CSTATE, CDATETIME_CREATED, CDATETIME_MODIFIED)
                    VALUES (@cid, @prefix, @date, @value, 'A', GETDATE(), GETDATE());
                END
                ELSE
                BEGIN
                    UPDATE TBL_FA_PLATE_NO_SEQUENCE
                    SET CLAST_SEQUENCE = @value, CDATETIME_MODIFIED = GETDATE()
                    WHERE CNO_PREFIX = @prefix AND CNO_DATE = @date;
                END
                COMMIT TRANSACTION;
                SELECT @value;",
                new SugarParameter("@prefix", "FA"),
                new SugarParameter("@date", date),
                new SugarParameter("@cid", YitIdHelper.NextId()));
            return "FA" + date + sequence.ToString("0000");
        }

        private async Task AddLog(ISqlSugarClient db, long billId, string node, string action, string toNode, string account, string name, string remark, DateTime time)
        {
            await db.Insertable(new TBL_FA_PLATE_LOG
            {
                CID = YitIdHelper.NextId(),
                CBILL_ID = billId,
                CNODE_NAME = node,
                CACTION_TYPE = action,
                CTO_NODE = toNode,
                CACTOR_ACCOUNT = account,
                CACTOR_NAME = name,
                CACTION_TIME = time,
                CREMARK = Clean(remark),
                CSTATE = "A",
                CUSER_CREATED = account,
                CDATETIME_CREATED = time,
                CDATETIME_MODIFIED = time
            }).ExecuteCommandAsync();
        }

        /// <summary>
        /// 按主键读取主表。字段过多时 SqlSugar 的实体映射会报 invalid program，这里用结果集逐列赋值。
        /// </summary>
        private static TBL_FA_PLATE LoadBill(ISqlSugarClient db, long id)
        {
            var table = db.Ado.GetDataTable(
                "SELECT * FROM TBL_FA_PLATE WHERE CID = @id AND CSTATE = 'A'",
                new SugarParameter("@id", id));
            if (table.Rows.Count == 0) return null;
            var row = table.Rows[0];
            var bill = new TBL_FA_PLATE();
            foreach (var prop in BillProps.Values)
            {
                if (!prop.CanWrite || !row.Table.Columns.Contains(prop.Name)) continue;
                var value = row[prop.Name];
                if (value == null || value == DBNull.Value) continue;
                var target = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                prop.SetValue(bill, target == typeof(string) ? value.ToString() : Convert.ChangeType(value, target));
            }
            return bill;
        }

        private async Task<List<string>> GetRoleNodes(string account)
        {
            var rows = await DBProvider.MainDB.Ado.SqlQueryAsync<string>(@"
                SELECT d.CDIC_NAME
                FROM TBL_SYS_USER u
                INNER JOIN TBL_SYS_USER_ROLE_MAP m ON u.CID = m.CUSER_ID
                INNER JOIN TBL_SYS_ROLE r ON m.CROLE_ID = r.CID
                INNER JOIN TBL_SYS_DICTIONARY d ON d.CPARENT = @parent AND d.CDIC_CODE = r.CROLE_CODE AND d.CSTATE = 'A'
                WHERE u.CUSER_NAME = @account",
                new SugarParameter("@parent", RoleParent),
                new SugarParameter("@account", account));
            return rows.Where(a => !string.IsNullOrWhiteSpace(a)).Distinct().ToList();
        }

        private async Task<string> GetDeptName(string account)
        {
            return await DBProvider.MainDB.Ado.SqlQuerySingleAsync<string>(@"
                SELECT TOP 1 o.CORG_NAME
                FROM TBL_SYS_USER u
                LEFT JOIN TBL_SYS_USER_ORG_MAP m ON u.CID = m.CUSER_ID
                LEFT JOIN TBL_SYS_ORGANIZATION o ON m.CORG_ID = o.CID
                WHERE u.CUSER_NAME = @account",
                new SugarParameter("@account", account));
        }

        /// <summary>
        /// 按账号取显示名。登录声明里带 name 的经常是用户主键，纯数字不能当姓名。
        /// </summary>
        private async Task<string> GetDisplayName(string account)
        {
            var display = await DBProvider.MainDB.Ado.SqlQuerySingleAsync<string>(
                "SELECT TOP 1 CDISPLAY_NAME FROM TBL_SYS_USER WHERE CUSER_NAME = @account",
                new SugarParameter("@account", account));
            if (!string.IsNullOrWhiteSpace(display)) return display;
            var claim = HttpContext?.User?.Claims.FirstOrDefault(x =>
                x.Type.Equals("name", StringComparison.OrdinalIgnoreCase)
                || x.Type.EndsWith("/name", StringComparison.OrdinalIgnoreCase))?.Value;
            if (!string.IsNullOrWhiteSpace(claim) && claim != "undefined" && !claim.All(char.IsDigit))
                return claim;
            return account;
        }

        private string GetCurrentAccount()
        {
            var account = CurrentUserName?.Trim();
            return string.IsNullOrEmpty(account) || account == "undefined" ? "00000001" : account;
        }

        private static string NextNode(string node)
        {
            var index = Array.IndexOf(Nodes, node);
            if (index < 0 || index >= Nodes.Length - 1) return "已完成";
            return Nodes[index + 1];
        }

        private static void WriteIndexed(TBL_FA_PLATE bill, string[] fields, IList<string> values)
        {
            for (var i = 0; i < fields.Length; i++)
            {
                if (fields[i] == null) continue;
                SetProp(bill, fields[i], values != null && i < values.Count ? values[i] : null);
            }
        }

        private static List<string> ReadIndexed(TBL_FA_PLATE bill, string?[] fields)
        {
            return fields.Select(field => field == null ? "" : GetProp(bill, field) ?? "").ToList();
        }

        private static void SetProp(TBL_FA_PLATE bill, string name, string value)
        {
            if (BillProps.TryGetValue(name, out var prop)) prop.SetValue(bill, Clean(value));
        }

        private static string GetProp(TBL_FA_PLATE bill, string name)
        {
            return BillProps.TryGetValue(name, out var prop) ? prop.GetValue(bill) as string : null;
        }

        private static string Clean(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            return value.Trim();
        }

        private class ItemOption
        {
            public string CITEM_NO { get; set; }
            public string CITEM_VERSION { get; set; }
            public string CUSTOMER_CODE { get; set; }
            public string CUSTOMER_NAME { get; set; }
        }

        private class MiHead
        {
            public string BoardThick { get; set; }
            public string OuterOz { get; set; }
            public string Surface { get; set; }
        }

        private class MiParam
        {
            public string ParamName { get; set; }
            public string ParamValue { get; set; }
            public string StepName { get; set; }
        }
    }
}