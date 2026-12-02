using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.BASE;
using CI.Server.Plugins.UD.JYDZ.DTO;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Nest;
using NPOI.POIFS.Crypt.Dsig;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SqlSugar;
using System.Data;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    /// <summary>
    /// 测试品质日报表
    /// </summary>
    [Route("api/JYDZ/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Package")]
    public class RepairController : BaseRepository<TBL_BD_PRODUCTRATE>
    {
        public RepairController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
           // PluginCode = PluginConsts.PluginCode;
        }


        /// <summary>
        /// 查询成品板合格率
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllPROData(string condition,DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_PRODUCTRATE>()
                    .LeftJoin<VM_ITEM_BOARD_TYPE>((a,b)=>a.Product==b.CUSTOMER_PART_NUMBER)                    
                .Where(a => (a.ProductionBoardType + SqlFunc.IsNull(a.Product, "")).Contains(condition) && a.CDATETIME_CREATED>=startTime && a.CDATETIME_CREATED<=endTime)
                .OrderBy(a => a.CID, SqlSugar.OrderByType.Desc)
                .Select((a,b) => new TBL_BD_PRODUCTRATE
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    BOARD_TYPE=b.BOARD_TYPE
                }).ToPageListAsync(pageIndex,pageSize,totalCount);

                var productNoList = datas.Select(e => e.Product)
                    .Distinct().ToList();

                var customerList = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                    .LeftJoin<TBL_MO>((a, b) => a.CID == b.CITEM_ID)
                    .LeftJoin<TBL_BD_CUSTOMER>((a, b, c) => b.CUST_CODE == c.CUSTOMER_NO)
                    .Where((a,b,c)=> productNoList.Contains(a.CITEM_NO))
                    .Select((a, b, c) => new
                    {
                        a.CITEM_NO,
                        c.CUSTOMER_NO,
                        c.CUSTOMER_NAME
                    }
                    ).ToListAsync();

                foreach (var item in datas)
                {
                    var customer = customerList.FirstOrDefault(e => e.CITEM_NO == item.Product
                    && !string.IsNullOrWhiteSpace(e.CUSTOMER_NO)
                    );
                    if (customer!=null)
                    {
                        item.CUST_CODE = customer.CUSTOMER_NO;
                        item.CUST_NAME = customer.CUSTOMER_NAME;
                    }
                }

                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }


        /// <summary>
        /// 维修合格率报表
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAll_REPData(string condition, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_REPAIRRATE>()
                     .LeftJoin<VM_ITEM_BOARD_TYPE>((a, b) => a.REPAIRNO == b.CUSTOMER_PART_NUMBER)
                .Where(a => (a.ProductionBoardType + SqlFunc.IsNull(a.REPAIRNO, "")).Contains(condition) && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED <= endTime)
                .OrderBy(a => a.CID, SqlSugar.OrderByType.Desc)
                .Select((a,b) => new TBL_BD_REPAIRRATE
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    BOARD_TYPE = b.BOARD_TYPE
                }).ToPageListAsync(pageIndex, pageSize, totalCount);

                var productNoList = datas.Select(e => e.REPAIRNO)
                        .Distinct().ToList();
                var customerList = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                    .LeftJoin<TBL_MO>((a, b) => a.CID == b.CITEM_ID)
                    .LeftJoin<TBL_BD_CUSTOMER>((a, b, c) => b.CUST_CODE == c.CUSTOMER_NO)
                    .Where((a, b, c) => productNoList.Contains(a.CITEM_NO))
                    .Select((a, b, c) => new
                    {
                        a.CITEM_NO,
                        c.CUSTOMER_NO,
                        c.CUSTOMER_NAME
                    }
                    ).ToListAsync();

                foreach (var item in datas)
                {
                    var customer = customerList.FirstOrDefault(e => e.CITEM_NO == item.REPAIRNO
                    && !string.IsNullOrWhiteSpace(e.CUSTOMER_NO)
                    );
                    if (customer != null)
                    {
                        item.CUST_CODE = customer.CUSTOMER_NO;
                        item.CUST_NAME = customer.CUSTOMER_NAME;
                    }
                }


                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }


        /// <summary>
        /// 维修合格率报表
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAll_ErrorData(string condition, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_ERRORMSG>()
                    .LeftJoin<VM_ITEM_BOARD_TYPE>((a, b) => a.REPAIRTYPE == b.CUSTOMER_PART_NUMBER)
                .Where(a =>  a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED <= endTime && (a.REPAIRTYPE + SqlFunc.IsNull(a.ERROR_MSG, "")).Contains(condition))
                .OrderBy(a => a.CID, SqlSugar.OrderByType.Desc)
                .Select((a,b) => new TBL_BD_ERRORMSG
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    BOARD_TYPE = b.BOARD_TYPE

                }).ToPageListAsync(pageIndex, pageSize, totalCount);

                var productNoList = datas.Select(e => e.REPAIRTYPE)
                        .Distinct().ToList();

                var customerList = await DBProvider.MainDB.Queryable<TBL_BD_ITEM>()
                    .LeftJoin<TBL_MO>((a, b) => a.CID == b.CITEM_ID)
                    .LeftJoin<TBL_BD_CUSTOMER>((a, b, c) => b.CUST_CODE == c.CUSTOMER_NO)
                    .Where((a, b, c) => productNoList.Contains(a.CITEM_NO))
                    .Select((a, b, c) => new
                    {
                        a.CITEM_NO,
                        c.CUSTOMER_NO,
                        c.CUSTOMER_NAME
                    }
                    ).ToListAsync();

                foreach (var item in datas)
                {
                    var customer = customerList.FirstOrDefault(e => e.CITEM_NO == item.REPAIRTYPE
                    && !string.IsNullOrWhiteSpace(e.CUSTOMER_NO)
                    );
                    if (customer != null)
                    {
                        item.CUST_CODE = customer.CUSTOMER_NO;
                        item.CUST_NAME = customer.CUSTOMER_NAME;
                    }
                }

                rst.TotalRows = totalCount;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }


        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="Model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddData(RepairModel Model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var PRODUCTRATE = Model.TBL_BD_PRODUCTRATE.ToList();
                var REPAIRRATE = Model.TBL_BD_REPAIRRATE.ToList();
                var ERRORMSG = Model.TBL_BD_ERRORMSG.ToList();

                var result = DBProvider.MainDB.Insertable<TBL_BD_PRODUCTRATE>(PRODUCTRATE).ExecuteCommand();
                var result2 = DBProvider.MainDB.Insertable<TBL_BD_REPAIRRATE>(REPAIRRATE).ExecuteCommand();
                var result3 = DBProvider.MainDB.Insertable<TBL_BD_ERRORMSG>(ERRORMSG).ExecuteCommand();

                //如果产品是汽车板，且通过了小于100%，发消息给PCB-测试部门的主管
                if (PRODUCTRATE.Count>0)
                {
                    var itemCodeList = PRODUCTRATE
                        .Where(e=>e.TestCount != e.PassCount)
                        .Select(e => e.Product)
                        .Distinct()
                        .ToList();
                    if (itemCodeList.Count>0)
                    {
                        var itemNoList = await DBProvider.MainDB.Queryable<VM_ITEM_BOARD_TYPE>()
                       .Where(e => itemCodeList.Contains(e.CUSTOMER_PART_NUMBER))
                       .Where(e => e.BOARD_TYPE == "汽车板")
                       .Select(e => e.CUSTOMER_PART_NUMBER)
                       .Distinct()
                       .ToListAsync();
                        if (itemNoList.Count > 0)
                        {
                            var user = await DBProvider.MainDB.Queryable<TBL_MSG_USER>().Where(a => a.CACCOUNT == "cs").FirstAsync();//暂时使用测试账号
                            var userDisplayNameList = new List<string>();
                            string sql = $@"SELECT u.* FROM TBL_SYS_USER u 
				        inner join TBL_SYS_USER_ROLE_MAP ur on u.CID  =ur.CUSER_ID 
				        inner join TBL_SYS_ROLE r on ur.CROLE_ID =r.CID 
				        INNER join tbl_sys_user_org_map uo on u.CID =uo.CUSER_ID 
				        INNER join tbl_sys_organization o on uo.CORG_ID =o.CID 
				        WHERE 1=1 
				        and r.CROLE_CODE ='Supervisor' 
				        and uo.CIS_DEFAULT ='Y' 
				        and o.CORG_CODE ='0301' 
				        order by CID DESC";

                            DataTable dt = await DBProvider.MainDB.Ado.GetDataTableAsync(sql);

                            if (dt != null && dt.Rows.Count > 0)
                            {
                                foreach (DataRow dr in dt.Rows)
                                {
                                    userDisplayNameList.Add(dr["cdisplay_name"].ToString());
                                }
                            }

                            var msgUserList = DBProvider.MainDB.Queryable<TBL_MSG_USER>().Where(a => userDisplayNameList.Contains(a.CUSER_NAME)).ToList();

                            Push_Message pm = new Push_Message();
                            pm.users = new List<TBL_MSG_USER>();
                            if (user != null)
                            {
                                pm.users.Add(user);
                            }
                            if (msgUserList.Count > 0)
                            {
                                pm.users.AddRange(msgUserList);
                            }
                            pm.title = $"汽车板测试直通率提示";
                            pm.content = $"以下汽车板料号测试直通率不为100%：{string.Join('、', itemNoList)}";

                            var rst1 = await PostApiDataAsync<FunctionResult>($@"http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair", pm);//调用推送接口
                            if (rst1 != null && rst1.Success == false)
                            {
                            }
                        }
                    }
                }

                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "新增数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "新增成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        public class RepairModel
        { 
          public List<TBL_BD_PRODUCTRATE> TBL_BD_PRODUCTRATE { get; set; }

          public List<TBL_BD_REPAIRRATE> TBL_BD_REPAIRRATE { get; set; }

            public List<TBL_BD_ERRORMSG> TBL_BD_ERRORMSG { get; set; }
        }

        /// <summary>
        /// 维修查询  [接口迁移时间：2024-8-9]
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="errorCode"></param>
        /// <param name="workshop"></param>
        /// <param name="Status"></param>
        /// <param name="repairStatus"></param>
        /// <param name="departmnt">部门(品质/工艺)</param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetRepairDatas(string condition, string errorCode, string workshop, string Status, string repairStatus,string departmnt, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR, TBL_BD_WC_D, TBL_EAM_ERROR_CODE, TBL_SYS_DICTIONARY, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC>((a, b, c, d, e, f, g, h, p) => new object[] { JoinType.Inner, a.CWC_ID == b.CID, JoinType.Inner, a.CERROR_ID == c.CID,
                    JoinType.Left, a.CSTATUS == d.CDIC_CODE, JoinType.Left, a.CAPPLY_MAN == e.CUSER_NAME, JoinType.Left, a.CASSIGNMENT_MAN == f.CUSER_NAME, JoinType.Left, a.CREPAIR_MAN == g.CUSER_NAME, JoinType.Left, a.CCLOSE_MAN == h.CUSER_NAME, JoinType.Left, b.CPARENT == p.CID })
                    .Where((a, b, c, d, e, f, g, h) => (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "") + SqlFunc.IsNull(c.CERROR_NAME, "")+SqlFunc.IsNull(a.CAPPLY_MAN,"")+SqlFunc.IsNull(a.CASSIGNMENT_MAN,"")+SqlFunc.IsNull(a.CREPAIR_MAN,"")).Contains(condition) && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED < endTime)
                    .WhereIF(errorCode != "", (a, b, c, d, e, f, g, h, p) => SqlFunc.IsNull(c.CERROR_CODE, "") == errorCode)
                    .WhereIF(repairStatus != "", (a, b, c, d, e, f, g, h, p) => SqlFunc.IsNull(a.CSTATUS, "") == repairStatus)
                    .WhereIF(Status != "", (a, b, c, d, e, f, g, h, p) => SqlFunc.IsNull(a.CSTATUS, "") == Status)
                    .WhereIF(workshop != "", (a, b, c, d, e, f, g, h, p) => (SqlFunc.IsNull(p.CWC_NO, "") + SqlFunc.IsNull(p.CWC_NAME, "")).Contains(workshop))
                    .WhereIF(!string.IsNullOrWhiteSpace(departmnt), (a, b, c, d, e, f, g, h, p) => SqlFunc.IsNull(a.CAUDIT_DEPARTMNT, "") == departmnt)
                    .OrderBy((a, b, c, d, e, f, g, h) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d, e, f, g, h, p) => new TBL_EAM_REPAIR
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CAPPLY_MAN_NAME = SqlFunc.IsNull(e.CDISPLAY_NAME, a.CAPPLY_MAN),
                        CSTATUS_NAME = SqlFunc.IIF((a.CSTATUS == "EAM_REPAIR_STATUS_NEW" || a.CSTATUS == "EAM_REPAIR_STATUS_ASSIGNMENT") && a.CWAIT_MATERIAL_DATE != null, "待料中", d.CDIC_NAME),
                        CASSIGNMENT_MAN_NAME = SqlFunc.IsNull(f.CDISPLAY_NAME, a.CASSIGNMENT_MAN),
                        CREPAIR_MAN_NAME = SqlFunc.IsNull(g.CDISPLAY_NAME, a.CREPAIR_MAN),
                        CCLOSE_MAN_NAME = SqlFunc.IsNull(h.CDISPLAY_NAME, a.CCLOSE_MAN),
                        CWC_NAME = p.CWC_NAME + "--" + b.CWC_NAME,
                        CWC_NO = b.CWC_NO,
                        CERROR_CODE = c.CERROR_CODE,
                        CERROR_NAME = c.CERROR_NAME
                    }).ToPageListAsync(pageIndex, pageSize, totalCount);

                var repairIds = datas.Select(x => x.CID).ToList();
                var images = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_IMG>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();  //&& x.CTYPE == 1
                var materials = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MATERIAL>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                //指派用户
                var users = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MAN>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                //所有关联的设备子表【只需要查询一层子集(否则关联子集过多) 时间：2024-8-9】
                var cwcIds = datas.Select(x => x.CWC_ID).ToList();
                var wclist= await DBProvider.MainDB.Queryable<TBL_BD_WC_D>().Where(x => cwcIds.Contains(x.CPARENT==null?-1:Convert.ToInt64(x.CPARENT))).ToListAsync();
                //查询设备维修选中的子表【时间：2024-8-12】
                var cwc_Cids = datas.Select(x => x.CWC_CHILDREN).ToList();
                var wcclist = await DBProvider.MainDB.Queryable<TBL_BD_WC_D>().Where(x => cwc_Cids.Contains(x.CID)).ToListAsync();

                foreach (var item in datas)
                {
                    var Imgs = images.Where(x => x.CREPAIR_ID == item.CID).ToList();
                    if (Imgs.Count > 0)
                    {
                        item.ImageList = Imgs;
                    }
                    var Materials = materials.Where(x => x.CREPAIR_ID == item.CID).ToList();
                    if (Materials.Count > 0)
                    {
                        item.MaterialList = Materials;
                    }
                    //指派用户
                    var repairusers = users.Where(x => x.CREPAIR_ID == item.CID).ToList();
                    if (repairusers.Count > 0)
                    {
                        item.CREPAIR_MAN_PRE_LIST = repairusers.Select(x => new TBL_EAM_REPAIR.REPAIR_USER { CODE = x.CREPAIR_MAN_CODE_PRE, NAME = x.CREPAIR_MAN_NAME_PRE }).ToList();
                    }
                    //查询关联的子设备
                    var device = wclist.Where(x => x.CPARENT == item.CWC_ID).ToList();
                    if (device.Count > 0)
                    {
                        item.WC_List = device;
                    }
                    var childrenModel= wcclist.Where(x => x.CID == item.CWC_CHILDREN).FirstOrDefault();
                    if (childrenModel!=null)
                    {
                        item.CWC_Children = childrenModel;
                    }

                }

                rst.Datas = datas;
                rst.Success = true;
                rst.TotalRows = totalCount;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        [HttpGet]
        public async Task<FunctionResult> GetRepairDetail(long id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var model = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR, TBL_BD_WC_D, TBL_EAM_ERROR_CODE, TBL_SYS_DICTIONARY, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC_D>((a, b, c, d, e, f, g, h, p) => new object[] { JoinType.Left, a.CWC_ID == b.CID, JoinType.Left, a.CERROR_ID == c.CID,
                    JoinType.Left, a.CSTATUS == d.CDIC_CODE, JoinType.Left, a.CAPPLY_MAN == e.CUSER_NAME, JoinType.Left, a.CASSIGNMENT_MAN == f.CUSER_NAME, JoinType.Left, a.CREPAIR_MAN == g.CUSER_NAME, JoinType.Left, a.CCLOSE_MAN == h.CUSER_NAME, JoinType.Left, b.CPARENT == p.CID })
                    .Where((a, b, c, d, e, f, g, h, p) => a.CID == id)
                    .Select((a, b, c, d, e, f, g, h, p) => new TBL_EAM_REPAIR
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CAPPLY_MAN_NAME = SqlFunc.IsNull(e.CDISPLAY_NAME, a.CAPPLY_MAN),
                        CSTATUS_NAME = SqlFunc.IIF((a.CSTATUS == "EAM_REPAIR_STATUS_NEW" || a.CSTATUS == "EAM_REPAIR_STATUS_ASSIGNMENT") && a.CWAIT_MATERIAL_DATE != null, "待料中", d.CDIC_NAME),
                        CASSIGNMENT_MAN_NAME = SqlFunc.IsNull(f.CDISPLAY_NAME, a.CASSIGNMENT_MAN),
                        CREPAIR_MAN_NAME = SqlFunc.IsNull(g.CDISPLAY_NAME, a.CREPAIR_MAN),
                        CCLOSE_MAN_NAME = SqlFunc.IsNull(h.CDISPLAY_NAME, a.CCLOSE_MAN),
                        CWC_NAME = p.CWC_NAME + "--" + b.CWC_NAME,
                        CWC_NO = b.CWC_NO,
                        CERROR_CODE = c.CERROR_CODE,
                        CERROR_NAME = c.CERROR_NAME,
                        //CSTATION_NAME = a.CSTATION_NAME
                    })
                    .FirstAsync();

                if (model == null)
                {
                    throw new Exception("错误操作，该维修单不存在！");
                }




                // 图片
                model.ImageList = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_IMG>().Where(x => x.CREPAIR_ID == id).ToListAsync();
                // 物料
                model.MaterialList = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MATERIAL>().Where(x => x.CREPAIR_ID==id).ToListAsync();
                //指派用户
                model.RepairManList = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MAN>().Where(x => x.CREPAIR_ID==id).ToListAsync();

                rst.Success = true;
                rst.Datas = model;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        //维修查询[对比GetRepairDatas少了部门条件，多了维修单据编码  接口迁移时间：2024-8-29]
        [HttpPost]
        public async Task<FunctionResult> GetRepairDatasTwo(DeviceRepaireSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR, TBL_BD_WC_D, TBL_EAM_ERROR_CODE, TBL_SYS_DICTIONARY, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC_D>((a, b, c, d, e, f, g, h, p) => new object[] { JoinType.Left, a.CWC_ID == b.CID, JoinType.Left, a.CERROR_ID == c.CID,
                    JoinType.Left, a.CSTATUS == d.CDIC_CODE, JoinType.Left, a.CAPPLY_MAN == e.CUSER_NAME, JoinType.Left, a.CASSIGNMENT_MAN == f.CUSER_NAME, JoinType.Left, a.CREPAIR_MAN == g.CUSER_NAME, JoinType.Left, a.CCLOSE_MAN == h.CUSER_NAME, JoinType.Left, b.CPARENT == p.CID })
                    .Where((a, b, c, d, e, f, g, h) => ((SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "") + SqlFunc.IsNull(c.CERROR_NAME, "") + SqlFunc.IsNull(e.CDISPLAY_NAME, "") + SqlFunc.IsNull(f.CDISPLAY_NAME, "") + SqlFunc.IsNull(a.CAPPLY_MAN, "")).Contains(dto.SearchKey) || (SqlFunc.IsNull(a.CASSIGNMENT_MAN, "") + SqlFunc.IsNull(a.CREPAIR_MAN, "") + SqlFunc.IsNull(g.CDISPLAY_NAME, "") + a.CREPAIR_CODE_JOIN).Contains(dto.SearchKey)))
                   .WhereIF(dto.SDate != null, (a,b,c,d,e,f,g,h,p)=> a.CAPPLY_DATE>=dto.SDate)
                   .WhereIF(dto.EDate != null , (a, b, c, d, e, f, g, h, p) => a.CAPPLY_DATE < ((DateTime)dto.EDate).AddDays(1))
                    .WhereIF(dto.ConfirmResult != 11, (a, b, c, d, e, f, g, h, p) => a.CCONFIRM_RESULT == dto.ConfirmResult)
                     .WhereIF(dto.AssignMode !=0, (a, b, c, d, e, f, g, h, p) =>a.CACCEPT_MODE == dto.AssignMode)
                    .WhereIF(dto.AccpOverTimeStatus != 2, (a, b, c, d, e, f, g, h, p) => a.CIS_OVERTIME_ACCP == dto.AccpOverTimeStatus)
                     .WhereIF(!string.IsNullOrEmpty( dto.DeviceStatus) , (a, b, c, d, e, f, g, h, p) => a.CCLOSE_ISCLOSE == dto.DeviceStatus)
                     .WhereIF(dto.DeviceStatus == "Y" && dto.StopReason !=0, (a, b, c, d, e, f, g, h, p) => a.CSTOP_REASON == dto.StopReason)
                    .WhereIF(dto.ConfOverTimeStatus ==1, (a, b, c, d, e, f, g, h, p) => a.CCLOSE_MAN == "自动确认")
                    .WhereIF(!string.IsNullOrEmpty( dto.RepairStatus), (a, b, c, d, e, f, g, h, p) =>a.CSTATUS == dto.RepairStatus)
                   
                    .WhereIF(!string.IsNullOrEmpty(dto.RepairType) , (a, b, c, d, e, f, g, h, p) => a.REPAIR_TYPE == dto.RepairType)
                    .WhereIF(!string.IsNullOrEmpty(dto.Workshop), (a, b, c, d, e, f, g, h, p) => (p.CWC_NO+p.CWC_NAME).Contains(dto.Workshop))
                    .OrderBy((a, b, c, d, e, f, g, h) => a.CAPPLY_DATE, OrderByType.Desc)
                    .Select((a, b, c, d, e, f, g, h, p) => new TBL_EAM_REPAIR
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CAPPLY_MAN_NAME = SqlFunc.IsNull(e.CDISPLAY_NAME, a.CAPPLY_MAN),
                        CSTATUS_NAME = SqlFunc.IIF((a.CSTATUS == "EAM_REPAIR_STATUS_NEW" || a.CSTATUS == "EAM_REPAIR_STATUS_ASSIGNMENT") && a.CWAIT_MATERIAL_DATE != null, "待料中", d.CDIC_NAME),
                        CASSIGNMENT_MAN_NAME = SqlFunc.IsNull(f.CDISPLAY_NAME, a.CASSIGNMENT_MAN),
                        CREPAIR_MAN_NAME = SqlFunc.IsNull(g.CDISPLAY_NAME, a.CREPAIR_MAN),
                        CCLOSE_MAN_NAME = SqlFunc.IsNull(h.CDISPLAY_NAME, a.CCLOSE_MAN),
                        CWC_NAME =  b.CWC_NAME,
                        CWC_NO = b.CWC_NO,
                        CERROR_CODE = c.CERROR_CODE,
                        CERROR_NAME = c.CERROR_NAME,
                        
                        //CSTATION_NAME = a.CSTATION_NAME
                    }).ToPageListAsync(dto.PageIndex, dto.PageSize, totalCount);

                var repairIds = datas.Select(x => x.CID).ToList();
                var images = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_IMG>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();  //&& x.CTYPE == 1
                var materials = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MATERIAL>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                //指派用户
                var users = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MAN>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                var childrenIds = datas.Select(x => x.CWC_CHILDREN).ToList();
                var childrenList = await DBProvider.MainDB.Queryable<TBL_BD_WC_D>().Where(x => childrenIds.Contains(x.CID)).ToListAsync();

                foreach (var item in datas)
                {
                    var Imgs = images.Where(x => x.CREPAIR_ID == item.CID).ToList();
                    if (Imgs.Count > 0)
                    {
                        item.ImageList = Imgs;
                    }
                    var Materials = materials.Where(x => x.CREPAIR_ID == item.CID).ToList();
                    if (Materials.Count > 0)
                    {
                        item.MaterialList = Materials;
                    }
                    //指派用户
                    var repairusers = users.Where(x => x.CREPAIR_ID == item.CID).ToList();
                    if (repairusers.Count > 0)
                    {
                        item.CREPAIR_MAN_PRE_LIST = repairusers.Select(x => new TBL_EAM_REPAIR.REPAIR_USER { CODE = x.CREPAIR_MAN_CODE_PRE, NAME = x.CREPAIR_MAN_NAME_PRE }).ToList();
                    }
                    var childrenModel = childrenList.Where(x => x.CID == item.CWC_CHILDREN).FirstOrDefault();
                    if (childrenModel != null)
                    {
                        item.CWC_Children = childrenModel;
                    }
                }

                rst.Datas = datas;
                rst.Success = true;
                rst.TotalRows = totalCount;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 审核查询   时间：2024-8-9
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="errorCode"></param>
        /// <param name="workshop"></param>
        /// <param name="Status"></param>
        /// <param name="repairStatus"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetRepairDatas_Web(string condition, string errorCode, string workshop, string Status, string repairStatus, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                string userName = CurrentUserName;//"zj";//SqlFunc.IsNull(CurrentUserName, "lh");
                if (userName == "UNKNOWN" || string.IsNullOrEmpty(userName))
                {
                    rst.Success = false;
                    rst.Content = "未获取到登录用户!";
                }

                int SCcount = 0;
                int PZcount = 0;
                VIEW_SCSH SCSHModel = DBProvider.MainDB.Queryable<VIEW_SCSH>().Where(a => a.CUSER_NAME == userName).First();

                if (SCSHModel != null)
                {
                    SCcount = 1;//有生产权限
                }

                VIEW_PZSH PZSHModel = DBProvider.MainDB.Queryable<VIEW_PZSH>().Where(a => a.CUSER_NAME == userName).First();

                if (PZSHModel != null)
                {
                    PZcount = 1;//有品质权限
                }


                RefAsync<int> totalCount = 0;
                if (SCcount > 0 && PZcount > 0)
                {
                    var datas = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR, TBL_BD_WC_D, TBL_EAM_ERROR_CODE, TBL_SYS_DICTIONARY, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC>((a, b, c, d, e, f, g, h, p) => new object[] { JoinType.Inner, a.CWC_ID == b.CID, JoinType.Left, a.CERROR_ID == c.CID,
                    JoinType.Left, a.CSTATUS == d.CDIC_CODE, JoinType.Left, a.CAPPLY_MAN == e.CUSER_NAME, JoinType.Left, a.CASSIGNMENT_MAN == f.CUSER_NAME, JoinType.Left, a.CREPAIR_MAN == g.CUSER_NAME, JoinType.Left, a.CCLOSE_MAN == h.CUSER_NAME, JoinType.Left, b.CPARENT == p.CID })
                        .Where((a, b, c, d, e, f, g, h) => (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "") + SqlFunc.IsNull(c.CERROR_NAME, "") + SqlFunc.IsNull(a.CAPPLY_MAN, "") + SqlFunc.IsNull(a.CASSIGNMENT_MAN, "") + SqlFunc.IsNull(a.CREPAIR_MAN, "")).Contains(condition) && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED < endTime
                        && a.CSTATUS == "EAM_REPAIR_STATUS_COMPLETE")
                        .WhereIF(errorCode != "", (a, b, c, d, e, f, g, h, p) => SqlFunc.IsNull(c.CERROR_CODE, "") == errorCode)
                        .WhereIF(repairStatus != "", (a, b, c, d, e, f, g, h, p) => SqlFunc.IsNull(a.CSTATUS, "") == repairStatus)
                        .WhereIF(Status != "", (a, b, c, d, e, f, g, h, p) => SqlFunc.IsNull(a.CSTATUS, "") == Status)
                        .WhereIF(workshop != "", (a, b, c, d, e, f, g, h, p) => (SqlFunc.IsNull(p.CWC_NO, "") + SqlFunc.IsNull(p.CWC_NAME, "")).Contains(workshop))
                        .OrderBy((a, b, c, d, e, f, g, h) => a.CDATETIME_CREATED, OrderByType.Desc)
                        .Select((a, b, c, d, e, f, g, h, p) => new TBL_EAM_REPAIR
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CAPPLY_MAN_NAME = SqlFunc.IsNull(e.CDISPLAY_NAME, a.CAPPLY_MAN),
                            CSTATUS_NAME = SqlFunc.IIF((a.CSTATUS == "EAM_REPAIR_STATUS_NEW" || a.CSTATUS == "EAM_REPAIR_STATUS_ASSIGNMENT") && a.CWAIT_MATERIAL_DATE != null, "待料中", d.CDIC_NAME),
                            CASSIGNMENT_MAN_NAME = SqlFunc.IsNull(f.CDISPLAY_NAME, a.CASSIGNMENT_MAN),
                            CREPAIR_MAN_NAME = SqlFunc.IsNull(g.CDISPLAY_NAME, a.CREPAIR_MAN),
                            CCLOSE_MAN_NAME = SqlFunc.IsNull(h.CDISPLAY_NAME, a.CCLOSE_MAN),
                            CWC_NAME = p.CWC_NAME + "--" + b.CWC_NAME,
                            CWC_NO = b.CWC_NO,
                            CERROR_CODE = c.CERROR_CODE,
                            CERROR_NAME = c.CERROR_NAME

                        }).ToPageListAsync(pageIndex, pageSize, totalCount);

                    var repairIds = datas.Select(x => x.CID).ToList();
                    var images = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_IMG>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();  //&& x.CTYPE == 1
                    var materials = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MATERIAL>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                    //指派用户
                    var users = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MAN>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                    //所有关联的设备子表【只需要查询一层子集(否则关联子集过多) 时间：2024-8-9】
                    var cwcIds = datas.Select(x => x.CWC_ID).ToList();
                    var wclist = await DBProvider.MainDB.Queryable<TBL_BD_WC_D>().Where(x => cwcIds.Contains(x.CPARENT == null ? -1 : Convert.ToInt64(x.CPARENT))).ToListAsync();
                    //查询设备维修选中的子表【时间：2024-8-12】
                    var cwc_Cids = datas.Select(x => x.CWC_CHILDREN).ToList();
                    var wcclist = await DBProvider.MainDB.Queryable<TBL_BD_WC_D>().Where(x => cwc_Cids.Contains(x.CID)).ToListAsync();
                    foreach (var item in datas)
                    {
                        var Imgs = images.Where(x => x.CREPAIR_ID == item.CID).ToList();
                        if (Imgs.Count > 0)
                        {
                            item.ImageList = Imgs;
                        }
                        var Materials = materials.Where(x => x.CREPAIR_ID == item.CID).ToList();
                        if (Materials.Count > 0)
                        {
                            item.MaterialList = Materials;
                        }
                        //指派用户
                        var repairusers = users.Where(x => x.CREPAIR_ID == item.CID).ToList();
                        if (repairusers.Count > 0)
                        {
                            item.CREPAIR_MAN_PRE_LIST = repairusers.Select(x => new TBL_EAM_REPAIR.REPAIR_USER { CODE = x.CREPAIR_MAN_CODE_PRE, NAME = x.CREPAIR_MAN_NAME_PRE }).ToList();
                        }
                        //查询关联的子设备
                        var device = wclist.Where(x => x.CPARENT == item.CID).ToList();
                        if (device.Count > 0)
                        {
                            item.WC_List = device;
                        }
                        var childrenModel = wcclist.Where(x => x.CID == item.CWC_CHILDREN).FirstOrDefault();
                        if (childrenModel != null)
                        {
                            item.CWC_Children = childrenModel;
                        }
                    }

                    rst.Datas = datas;
                    rst.Success = true;
                    rst.TotalRows = totalCount;
                }
                else if (SCcount > 0 && PZcount == 0)
                {
                    var datas = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR, TBL_BD_WC_D, TBL_EAM_ERROR_CODE, TBL_SYS_DICTIONARY, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC>((a, b, c, d, e, f, g, h, p) => new object[] { JoinType.Inner, a.CWC_ID == b.CID, JoinType.Left, a.CERROR_ID == c.CID,
                    JoinType.Left, a.CSTATUS == d.CDIC_CODE, JoinType.Left, a.CAPPLY_MAN == e.CUSER_NAME, JoinType.Left, a.CASSIGNMENT_MAN == f.CUSER_NAME, JoinType.Left, a.CREPAIR_MAN == g.CUSER_NAME, JoinType.Left, a.CCLOSE_MAN == h.CUSER_NAME, JoinType.Left, b.CPARENT == p.CID })
                        .Where((a, b, c, d, e, f, g, h) => (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "") + SqlFunc.IsNull(c.CERROR_NAME, "") + SqlFunc.IsNull(a.CAPPLY_MAN, "") + SqlFunc.IsNull(a.CASSIGNMENT_MAN, "") + SqlFunc.IsNull(a.CREPAIR_MAN, "")).Contains(condition)
                        && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED < endTime
                        && a.CSTATUS == "EAM_REPAIR_STATUS_COMPLETE" && SqlFunc.IsNull(a.CAUDIT_DEPARTMNT, "").Contains("工艺"))
                        .WhereIF(errorCode != "", (a, b, c, d, e, f, g, h, p) => SqlFunc.IsNull(c.CERROR_CODE, "") == errorCode)
                        .WhereIF(repairStatus != "", (a, b, c, d, e, f, g, h, p) => SqlFunc.IsNull(a.CSTATUS, "") == repairStatus)
                        .WhereIF(Status != "", (a, b, c, d, e, f, g, h, p) => SqlFunc.IsNull(a.CSTATUS, "") == Status)
                        .WhereIF(workshop != "", (a, b, c, d, e, f, g, h, p) => (SqlFunc.IsNull(p.CWC_NO, "") + SqlFunc.IsNull(p.CWC_NAME, "")).Contains(workshop))
                        .OrderBy((a, b, c, d, e, f, g, h) => a.CDATETIME_CREATED, OrderByType.Desc)
                        .Select((a, b, c, d, e, f, g, h, p) => new TBL_EAM_REPAIR
                        {
                            CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                            CAPPLY_MAN_NAME = SqlFunc.IsNull(e.CDISPLAY_NAME, a.CAPPLY_MAN),
                            CSTATUS_NAME = SqlFunc.IIF((a.CSTATUS == "EAM_REPAIR_STATUS_NEW" || a.CSTATUS == "EAM_REPAIR_STATUS_ASSIGNMENT") && a.CWAIT_MATERIAL_DATE != null, "待料中", d.CDIC_NAME),
                            CASSIGNMENT_MAN_NAME = SqlFunc.IsNull(f.CDISPLAY_NAME, a.CASSIGNMENT_MAN),
                            CREPAIR_MAN_NAME = SqlFunc.IsNull(g.CDISPLAY_NAME, a.CREPAIR_MAN),
                            CCLOSE_MAN_NAME = SqlFunc.IsNull(h.CDISPLAY_NAME, a.CCLOSE_MAN),
                            CWC_NAME = p.CWC_NAME + "--" + b.CWC_NAME,
                            CWC_NO = b.CWC_NO,
                            CERROR_CODE = c.CERROR_CODE,
                            CERROR_NAME = c.CERROR_NAME

                        }).ToPageListAsync(pageIndex, pageSize, totalCount);

                    var repairIds = datas.Select(x => x.CID).ToList();
                    var images = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_IMG>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();  //&& x.CTYPE == 1
                    var materials = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MATERIAL>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                    //指派用户
                    var users = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MAN>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                    //所有关联的设备子表【只需要查询一层子集(否则关联子集过多) 时间：2024-8-9】
                    var cwcIds = datas.Select(x => x.CWC_ID).ToList();
                    var wclist = await DBProvider.MainDB.Queryable<TBL_BD_WC_D>().Where(x => cwcIds.Contains(x.CPARENT == null ? -1 : Convert.ToInt64(x.CPARENT))).ToListAsync();
                    //查询设备维修选中的子表【时间：2024-8-12】
                    var cwc_Cids = datas.Select(x => x.CWC_CHILDREN).ToList();
                    var wcclist = await DBProvider.MainDB.Queryable<TBL_BD_WC_D>().Where(x => cwc_Cids.Contains(x.CID)).ToListAsync();
                    foreach (var item in datas)
                    {
                        var Imgs = images.Where(x => x.CREPAIR_ID == item.CID).ToList();
                        if (Imgs.Count > 0)
                        {
                            item.ImageList = Imgs;
                        }
                        var Materials = materials.Where(x => x.CREPAIR_ID == item.CID).ToList();
                        if (Materials.Count > 0)
                        {
                            item.MaterialList = Materials;
                        }
                        //指派用户
                        var repairusers = users.Where(x => x.CREPAIR_ID == item.CID).ToList();
                        if (repairusers.Count > 0)
                        {
                            item.CREPAIR_MAN_PRE_LIST = repairusers.Select(x => new TBL_EAM_REPAIR.REPAIR_USER { CODE = x.CREPAIR_MAN_CODE_PRE, NAME = x.CREPAIR_MAN_NAME_PRE }).ToList();
                        }
                        //查询关联的子设备
                        var device = wclist.Where(x => x.CPARENT == item.CID).ToList();
                        if (device.Count > 0)
                        {
                            item.WC_List = device;
                        }
                        var childrenModel = wcclist.Where(x => x.CID == item.CWC_CHILDREN).FirstOrDefault();
                        if (childrenModel != null)
                        {
                            item.CWC_Children = childrenModel;
                        }
                    }

                    rst.Datas = datas;
                    rst.Success = true;
                    rst.TotalRows = totalCount;
                }
                else if (SCcount == 0 && PZcount > 0)
                {
                    var datas = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR, TBL_BD_WC_D, TBL_EAM_ERROR_CODE, TBL_SYS_DICTIONARY, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC>((a, b, c, d, e, f, g, h, p) => new object[] { JoinType.Inner, a.CWC_ID == b.CID, JoinType.Left, a.CERROR_ID == c.CID,
                    JoinType.Left, a.CSTATUS == d.CDIC_CODE, JoinType.Left, a.CAPPLY_MAN == e.CUSER_NAME, JoinType.Left, a.CASSIGNMENT_MAN == f.CUSER_NAME, JoinType.Left, a.CREPAIR_MAN == g.CUSER_NAME, JoinType.Left, a.CCLOSE_MAN == h.CUSER_NAME, JoinType.Left, b.CPARENT == p.CID })
                            .Where((a, b, c, d, e, f, g, h) => (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "") + SqlFunc.IsNull(c.CERROR_NAME, "") + SqlFunc.IsNull(a.CAPPLY_MAN, "") + SqlFunc.IsNull(a.CASSIGNMENT_MAN, "") + SqlFunc.IsNull(a.CREPAIR_MAN, "")).Contains(condition) && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED < endTime
                            && a.CSTATUS == "EAM_REPAIR_STATUS_COMPLETE" && SqlFunc.IsNull(a.CAUDIT_DEPARTMNT, "").Contains("品质"))
                            .WhereIF(errorCode != "", (a, b, c, d, e, f, g, h, p) => SqlFunc.IsNull(c.CERROR_CODE, "") == errorCode)
                            .WhereIF(repairStatus != "", (a, b, c, d, e, f, g, h, p) => SqlFunc.IsNull(a.CSTATUS, "") == repairStatus)
                            .WhereIF(Status != "", (a, b, c, d, e, f, g, h, p) => SqlFunc.IsNull(a.CSTATUS, "") == Status)
                            .WhereIF(workshop != "", (a, b, c, d, e, f, g, h, p) => (SqlFunc.IsNull(p.CWC_NO, "") + SqlFunc.IsNull(p.CWC_NAME, "")).Contains(workshop))
                            .OrderBy((a, b, c, d, e, f, g, h) => a.CDATETIME_CREATED, OrderByType.Desc)
                            .Select((a, b, c, d, e, f, g, h, p) => new TBL_EAM_REPAIR
                            {
                                CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                                CAPPLY_MAN_NAME = SqlFunc.IsNull(e.CDISPLAY_NAME, a.CAPPLY_MAN),
                                CSTATUS_NAME = SqlFunc.IIF((a.CSTATUS == "EAM_REPAIR_STATUS_NEW" || a.CSTATUS == "EAM_REPAIR_STATUS_ASSIGNMENT") && a.CWAIT_MATERIAL_DATE != null, "待料中", d.CDIC_NAME),
                                CASSIGNMENT_MAN_NAME = SqlFunc.IsNull(f.CDISPLAY_NAME, a.CASSIGNMENT_MAN),
                                CREPAIR_MAN_NAME = SqlFunc.IsNull(g.CDISPLAY_NAME, a.CREPAIR_MAN),
                                CCLOSE_MAN_NAME = SqlFunc.IsNull(h.CDISPLAY_NAME, a.CCLOSE_MAN),
                                CWC_NAME = p.CWC_NAME + "--" + b.CWC_NAME,
                                CWC_NO = b.CWC_NO,
                                CERROR_CODE = c.CERROR_CODE,
                                CERROR_NAME = c.CERROR_NAME

                            }).ToPageListAsync(pageIndex, pageSize, totalCount);

                    var repairIds = datas.Select(x => x.CID).ToList();
                    var images = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_IMG>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();  //&& x.CTYPE == 1
                    var materials = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MATERIAL>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                    //指派用户
                    var users = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MAN>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                    //所有关联的设备子表【只需要查询一层子集(否则关联子集过多) 时间：2024-8-9】
                    var cwcIds = datas.Select(x => x.CWC_ID).ToList();
                    var wclist = await DBProvider.MainDB.Queryable<TBL_BD_WC_D>().Where(x => cwcIds.Contains(x.CPARENT == null ? -1 : Convert.ToInt64(x.CPARENT))).ToListAsync();
                    //查询设备维修选中的子表【时间：2024-8-12】
                    var cwc_Cids = datas.Select(x => x.CWC_CHILDREN).ToList();
                    var wcclist = await DBProvider.MainDB.Queryable<TBL_BD_WC_D>().Where(x => cwc_Cids.Contains(x.CID)).ToListAsync();
                    foreach (var item in datas)
                    {
                        var Imgs = images.Where(x => x.CREPAIR_ID == item.CID).ToList();
                        if (Imgs.Count > 0)
                        {
                            item.ImageList = Imgs;
                        }
                        var Materials = materials.Where(x => x.CREPAIR_ID == item.CID).ToList();
                        if (Materials.Count > 0)
                        {
                            item.MaterialList = Materials;
                        }
                        //指派用户
                        var repairusers = users.Where(x => x.CREPAIR_ID == item.CID).ToList();
                        if (repairusers.Count > 0)
                        {
                            item.CREPAIR_MAN_PRE_LIST = repairusers.Select(x => new TBL_EAM_REPAIR.REPAIR_USER { CODE = x.CREPAIR_MAN_CODE_PRE, NAME = x.CREPAIR_MAN_NAME_PRE }).ToList();
                        }
                        //查询关联的子设备
                        var device = wclist.Where(x => x.CPARENT == item.CID).ToList();
                        if (device.Count > 0)
                        {
                            item.WC_List = device;
                        }
                        var childrenModel = wcclist.Where(x => x.CID == item.CWC_CHILDREN).FirstOrDefault();
                        if (childrenModel != null)
                        {
                            item.CWC_Children = childrenModel;
                        }
                    }

                    rst.Datas = datas;
                    rst.Success = true;
                    rst.TotalRows = totalCount;
                }

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 获取备料或待备料的设备维修任务
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> GetStockDatas(SearchStockDTO dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (dto.Account == "UNKNOWN" || string.IsNullOrEmpty(dto.Account))
                {
                    rst.Success = false;
                    rst.Content = "请先登录!";
                }
                // 取主管所属的车间
                string sql = @$"select 
f.cwc_id 
from TBL_SYS_ROLE a join tbl_sys_user_role_map b on a.cid=b.crole_id
join tbl_sys_user c on b.cuser_id=c.cid
join tbl_sys_user_org_map d on c.cid=d.cuser_id
join tbl_sys_cwc_org_map f on d.corg_id=f.corg_id
where c.cuser_name='{dto.Account}' and a.crole_code='UN-20'";

                DataTable dt = await DBProvider.MainDB.Ado.GetDataTableAsync(sql);
                long wcId = 0;
                if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
                {
                    wcId = long.Parse(dt.Rows[0][0].ToString());
                }

                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<
                    TBL_EAM_REPAIR, 
                    TBL_BD_WC_D, 
                    TBL_EAM_ERROR_CODE,
                    TBL_SYS_DICTIONARY, 
                    TBL_SYS_USER, 
                    TBL_SYS_USER, 
                    TBL_SYS_USER, 
                    TBL_SYS_USER, 
                    TBL_BD_WC_D
                    >((a, b, c, d, e, f, g, h, p) => new object[] 
                    { 
                        JoinType.Left, a.CWC_ID == b.CID, 
                        JoinType.Left, a.CERROR_ID == c.CID,
                        JoinType.Left, a.CSTATUS == d.CDIC_CODE, 
                        JoinType.Left, a.CAPPLY_MAN == e.CUSER_NAME, 
                        JoinType.Left, a.CASSIGNMENT_MAN == f.CUSER_NAME, 
                        JoinType.Left, a.CREPAIR_MAN == g.CUSER_NAME, 
                        JoinType.Left, a.CCLOSE_MAN == h.CUSER_NAME, 
                        JoinType.Left, b.CPARENT == p.CID 
                    })
                    .Where((a, b, c, d, e, f, g, h) => ((SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "") + SqlFunc.IsNull(c.CERROR_NAME, "") + SqlFunc.IsNull(e.CDISPLAY_NAME, "") + SqlFunc.IsNull(f.CDISPLAY_NAME, "") + SqlFunc.IsNull(a.CAPPLY_MAN, "")).Contains(dto.SearchKey) || (SqlFunc.IsNull(a.CASSIGNMENT_MAN, "") + SqlFunc.IsNull(a.CREPAIR_MAN, "") + SqlFunc.IsNull(g.CDISPLAY_NAME, "") + a.CREPAIR_CODE_JOIN).Contains(dto.SearchKey)))
                    .Where((a, b, c, d, e, f, g, h) =>a.CIS_WAIT_MATERIAL==1)//需要备料
                    .Where((a, b, c, d, e, f, g, h) =>(a.CAPPLY_MAN == dto.Account || a.CSTATION_ID == wcId))//主管姓名或车间
                    .WhereIF(dto.SDate != null, (a, b, c, d, e, f, g, h, p) => a.CAPPLY_DATE >= dto.SDate)
                    .WhereIF(dto.EDate != null, (a, b, c, d, e, f, g, h, p) => a.CAPPLY_DATE < ((DateTime)dto.EDate).AddDays(1))
                    .WhereIF(!string.IsNullOrEmpty(dto.RepairStatus) && dto.RepairStatus == "0", (a, b, c, d, e, f, g, h, p) => a.CSTATUS == "EAM_REPAIR_STATUS_CLOSE" && a.CMATERIAL_PREPARATION_AUDIT == null)
                    .WhereIF(!string.IsNullOrEmpty(dto.RepairStatus) && dto.RepairStatus == "1", (a, b, c, d, e, f, g, h, p) => a.CSTATUS == "EAM_REPAIR_STATUS_CLOSE" && a.CMATERIAL_PREPARATION_AUDIT != null)
                    .WhereIF(!string.IsNullOrEmpty(dto.RepairStatus) && dto.RepairStatus == "2", (a, b, c, d, e, f, g, h, p) => a.CSTATUS != "EAM_REPAIR_STATUS_CLOSE" && a.CMATERIAL_PREPARATION_AUDIT == null)
                    .WhereIF(!string.IsNullOrEmpty(dto.RepairStatus) && dto.RepairStatus == "3", (a, b, c, d, e, f, g, h, p) => a.CSTATUS != "EAM_REPAIR_STATUS_CLOSE" && a.CMATERIAL_PREPARATION_AUDIT != null)
                    .OrderBy((a, b, c, d, e, f, g, h) => a.CAPPLY_DATE, OrderByType.Desc)
                    .Select((a, b, c, d, e, f, g, h, p) => new TBL_EAM_REPAIR
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CAPPLY_MAN_NAME = SqlFunc.IsNull(e.CDISPLAY_NAME, a.CAPPLY_MAN),
                        CSTATUS_NAME = SqlFunc.IIF((a.CSTATUS == "EAM_REPAIR_STATUS_NEW" || a.CSTATUS == "EAM_REPAIR_STATUS_ASSIGNMENT") && a.CWAIT_MATERIAL_DATE != null, "待料中", d.CDIC_NAME),
                        CASSIGNMENT_MAN_NAME = SqlFunc.IsNull(f.CDISPLAY_NAME, a.CASSIGNMENT_MAN),
                        CREPAIR_MAN_NAME = SqlFunc.IsNull(g.CDISPLAY_NAME, a.CREPAIR_MAN),
                        CCLOSE_MAN_NAME = SqlFunc.IsNull(h.CDISPLAY_NAME, a.CCLOSE_MAN),
                        CWC_NAME = b.CWC_NAME,
                        CWC_NO = b.CWC_NO,
                        CERROR_CODE = c.CERROR_CODE,
                        CERROR_NAME = c.CERROR_NAME,
                        //CSTATION_NAME = a.CSTATION_NAME
                    }).ToPageListAsync(dto.PageIndex, dto.PageSize, totalCount);

                var repairIds = datas.Select(x => x.CID).ToList();
                var images = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_IMG>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();  //&& x.CTYPE == 1
                var materials = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MATERIAL>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                //指派用户
                var users = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MAN>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                var childrenIds = datas.Select(x => x.CWC_CHILDREN).ToList();
                var childrenList = await DBProvider.MainDB.Queryable<TBL_BD_WC_D>().Where(x => childrenIds.Contains(x.CID)).ToListAsync();

                foreach (var item in datas)
                {
                    var Imgs = images.Where(x => x.CREPAIR_ID == item.CID).ToList();
                    if (Imgs.Count > 0)
                    {
                        item.ImageList = Imgs;
                    }
                    var Materials = materials.Where(x => x.CREPAIR_ID == item.CID).ToList();
                    if (Materials.Count > 0)
                    {
                        item.MaterialList = Materials;
                    }
                    //指派用户
                    var repairusers = users.Where(x => x.CREPAIR_ID == item.CID).ToList();
                    if (repairusers.Count > 0)
                    {
                        item.CREPAIR_MAN_PRE_LIST = repairusers.Select(x => new TBL_EAM_REPAIR.REPAIR_USER { CODE = x.CREPAIR_MAN_CODE_PRE, NAME = x.CREPAIR_MAN_NAME_PRE }).ToList();
                    }
                    var childrenModel = childrenList.Where(x => x.CID == item.CWC_CHILDREN).FirstOrDefault();
                    if (childrenModel != null)
                    {
                        item.CWC_Children = childrenModel;
                    }
                }
                rst.Datas = datas;
                rst.Success = true;
                rst.TotalRows = totalCount;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 备料审核(通过)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AuditStockData(AuditStockDTO dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (dto.CIDS.Count <= 0)
                {
                    rst.Success = false;
                    rst.Content = "请先选择要审核的数据";
                    return rst;
                }
                if (dto.CMATERIAL_AUDIT_MAN.IsNullOrEmpty())
                {
                    rst.Success = false;
                    rst.Content = "请先登录系统";
                    return rst;
                }
               
                int okSuccess = 0;
                int errSuccess = 0;
                foreach (var item in dto.CIDS)
                {
                    TBL_EAM_REPAIR data = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR>().Where(n => n.CID == item).FirstAsync();
                    if (data == null)
                    {
                        errSuccess++;
                        continue;
                    }
                    //如果已审核
                    if (!data.CMATERIAL_PREPARATION_AUDIT.IsNullOrEmpty())
                    {
                        errSuccess++;
                        continue;
                    }

                    data.CMATERIAL_AUDIT_TIME = DateTime.Now;
                    data.CMATERIAL_AUDIT_MAN = dto.CMATERIAL_AUDIT_MAN;
                    data.CMATERIAL_PREPARATION_AUDIT = "1";
                    // 加 15 分钟
                    DateTime newDate = data.CAPPLY_DATE.AddMinutes(15);
                    if (data.CWAIT_MATERIAL_DATE> newDate)
                    {
                        data.CTIMING_START = newDate;
                    }
                    else
                    {
                        data.CTIMING_START = data.CWAIT_MATERIAL_DATE;
                    }
                    var update = await DBProvider.MainDB.Updateable<TBL_EAM_REPAIR>(data).ExecuteCommandAsync();
                    if (update>0)
                    {
                        //消息推送
                        //var user = await DBProvider.MainDB.Queryable<TBL_SYS_USER, TBL_MSG_USER>((a, b) => new object[] 
                        //{ 
                        //    JoinType.Inner, a.CID == b.CUSER_ID 
                        //})
                        //.Where((a, b) => a.CUSER_NAME == )
                        //.Select((a, b) => new TBL_MSG_USER 
                        //{ 
                        //    CID = SqlFunc.GetSelfAndAutoFill(b.CID) 
                        //}).FirstAsync();
                        var user = await DBProvider.MainDB.Queryable<TBL_MSG_USER>().Where(a=> a.CACCOUNT == "cs").FirstAsync();//暂时使用测试账号
                        var wc = await DBProvider.MainDB.Queryable<TBL_BD_WC>().FirstAsync(x => x.CID == data.CWC_ID);
                        if (user != null)
                        {
                            Push_Message pm = new Push_Message();
                            pm.users = new List<TBL_MSG_USER>();
                            pm.users.Add(user);
                            pm.title = "备料审核消息推送 维修单号：(" + data.CREPAIR_CODE_JOIN + ")";
                            pm.content = "尊敬的" + user.CUSER_NAME + "，您申请的维修设备" + wc.CWC_NO + "|" + wc.CWC_NAME + "的备料审核已通过，请尽快安排维修！";

                            var rst1 = await PostApiDataAsync<FunctionResult>($@"http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair", pm);//调用推送接口
                            if (rst1 != null && rst1.Success == false)
                            {
                                rst.Success = false;
                                rst.Content = "推送备料审核消息失败！";
                                return rst;
                            }
                        }
                        okSuccess++;
                    }
                    else
                    {
                        errSuccess++;
                    }
                }
                rst.Success = true;
                rst.Content = $"审核成功{okSuccess}条，失败{errSuccess}条";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 备料审核驳回(不通过)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AuditStockNoPass(AuditStockDTO dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (dto.CIDS.Count <= 0)
                {
                    rst.Success = false;
                    rst.Content = "请先选择要审核的数据";
                    return rst;
                }
                if (dto.CMATERIAL_AUDIT_MAN.IsNullOrEmpty())
                {
                    rst.Success = false;
                    rst.Content = "请先登录系统";
                    return rst;
                }

                int okSuccess = 0;
                int errSuccess = 0;
                foreach (var item in dto.CIDS)
                {
                    TBL_EAM_REPAIR data = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR>().Where(n => n.CID == item).FirstAsync();
                    if (data == null)
                    {
                        errSuccess++;
                        continue;
                    }
                    //如果已完成
                    if (data.CSTATUS == "EAM_REPAIR_STATUS_CLOSE")
                    {
                        errSuccess++;
                        continue;
                    }
                    //如果已审核
                    if (!data.CMATERIAL_PREPARATION_AUDIT.IsNullOrEmpty())
                    {
                        errSuccess++;
                        continue;
                    }
                    data.CMATERIAL_AUDIT_TIME = DateTime.Now;
                    data.CMATERIAL_AUDIT_MAN = dto.CMATERIAL_AUDIT_MAN;
                    data.CMATERIAL_PREPARATION_AUDIT = "0";
                    
                    var update = await DBProvider.MainDB.Updateable<TBL_EAM_REPAIR>(data).ExecuteCommandAsync();
                    if (update > 0)
                    {
                        var user = await DBProvider.MainDB.Queryable<TBL_MSG_USER>().Where(a => a.CACCOUNT == "cs").FirstAsync();//暂时使用测试账号
                        var wc = await DBProvider.MainDB.Queryable<TBL_BD_WC>().FirstAsync(x => x.CID == data.CWC_ID);
                        if (user != null)
                        {
                            Push_Message pm = new Push_Message();
                            pm.users = new List<TBL_MSG_USER>();
                            pm.users.Add(user);
                            pm.title = "备料审核消息推送 维修单号：(" + data.CREPAIR_CODE_JOIN + ")";
                            pm.content = "尊敬的" + user.CUSER_NAME + "，您申请的维修设备" + wc.CWC_NO + "|" + wc.CWC_NAME + "的备料审核已被驳回！";

                            var rst1 = await PostApiDataAsync<FunctionResult>($@"http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair", pm);//调用推送接口
                            if (rst1 != null && rst1.Success == false)
                            {
                                rst.Success = false;
                                rst.Content = "推送备料审核消息失败！";
                                return rst;
                            }
                        }
                        okSuccess++;
                    }
                    else
                    {
                        errSuccess++;
                    }
                }
                rst.Success = true;
                rst.Content = $"驳回成功{okSuccess}条，失败{errSuccess}条";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        public class VIEW_SCSH
        {
            public string CUSER_NAME { get; set; }
            public string CROLE_CODE { get; set; }
            public string CROLE_NAME { get; set; }
        }

        public class VIEW_PZSH
        {
            public string CUSER_NAME { get; set; }
            public string CROLE_CODE { get; set; }
            public string CROLE_NAME { get; set; }
        }

        //报修
        [HttpPost]
        public async Task<FunctionResult> AddRepair(TBL_EAM_REPAIR repair)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                var tool = new ToolController(UnitOfWork, HContext, Configuration, LoggerFactory);
                repair.CID = YitIdHelper.NextId();
                repair.CREPAIR_CODE = await tool.GetCodeByRule("REPAIR_CODE_RULE");
                repair.CSTATUS = "EAM_REPAIR_STATUS_NEW";
                repair.CAPPLY_DATE = DateTime.Now;

                if (string.IsNullOrEmpty(repair.CCLOSE_ISCLOSE))
                {
                    repair.CCLOSE_ISCLOSE = "N";
                }

                if (repair.CCLOSE_ISCLOSE == "Y" && repair.CSTOP_REASON == 0)
                {
                    throw new Exception("必须指定停机原因");
                }

                string time = DateTime.Now.ToString("yyyyMMdd");
                int number = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR>().Where(x => x.CDATETIME_CREATED.ToString("yyyyMMdd") == time).CountAsync() + 1;


                string cwc_no = "";

                if (repair.CTYPE == 1)//厂房报修
                {
                    cwc_no = "CF";
                    repair.REPAIR_TYPE = "厂房设施";
                }
                else
                {
                    //获取车间编号
                    if (!string.IsNullOrWhiteSpace(repair.CWC_NO))
                    {
                        if (repair.CWC_NO == "wlsys" || repair.CWC_NO == "hxsys")
                        {
                            cwc_no = repair.CWC_NO.ToUpper();
                        }
                        else
                        {
                            var entity = await DBProvider.MainDB.Queryable<TBL_BD_WC_D>().Where(x => x.CID == repair.CWC_ID).FirstAsync();
                            if (entity != null && !string.IsNullOrEmpty(entity.CPATH))
                            {
                                string[] sArray = entity.CPATH.Split('\\');
                                var id = sArray[0];
                                var model = await DBProvider.MainDB.Queryable<TBL_BD_WC>().Where(x => x.CID.ToString() == id).FirstAsync();
                                cwc_no = model != null ? model.CWC_NO : "";

                                //取车间ID和车间名称
                                repair.CSTATION_ID = model != null ? model.CID : -1;
                                repair.CSTATION_NAME = model != null ? model.CWC_NAME : "";
                            }
                        }
                    }

                    repair.REPAIR_TYPE = "设备设施";
                }
                


                repair.CREPAIR_CODE_JOIN = "LNDZ-" + cwc_no + "-" + DateTime.Now.ToString("yyyyMMdd") + "-" + number.ToString().PadLeft(3, '0');

                await DBProvider.MainDB.Insertable<TBL_EAM_REPAIR>(repair).ExecuteCommandAsync();
                if (repair.ImageList.Count > 0)
                {
                    foreach (var item in repair.ImageList)
                    {
                        item.CREPAIR_ID = repair.CID;
                        item.CTYPE = 1;
                    }
                    await DBProvider.MainDB.Insertable<TBL_EAM_REPAIR_IMG>(repair.ImageList).ExecuteCommandAsync();
                }

                // 如果不是厂房设施，新增设备异常处理记录
                if(repair.CTYPE != 1)
                {
                    var eq = await DBProvider.MainDB.Queryable<TBL_BD_WC_D>()
                        .Where(x => x.CID == repair.CWC_ID)
                        .FirstAsync();

                    var eqAbnormalData = new TBL_ABNORMAL_DATA
                    {
                        CID = YitIdHelper.NextId(),
                        CABNORMAL_TYPE = 0,
                        CABNORMAL_DESC = $"{repair.CSTATION_NAME} {eq.CWC_NAME} {repair.CERROR_DESC}",
                        CREPAIR_ID = repair.CID,
                        CHANDLE_STATE = 0,
                    };
                    await DBProvider.MainDB.Insertable(eqAbnormalData).ExecuteCommandAsync();
                }


                //                //推送车间负责人设备报修消息
                //                var pushusers = await DBProvider.MainDB.SqlQueryable<TBL_MSG_USER>($@"select distinct f.*
                //from TBL_BD_WC_PROCESS_LINK a
                //inner join TBL_BD_PROCESS_USER_LINK b on a.CPROCESS_ID = b.CPROCESS_ID
                //inner join TBL_SYS_USER c on b.CUSER_ID = c.CID
                //inner join TBL_SYS_USER_ROLE_MAP d on c.CID = d.CUSER_ID
                //inner join TBL_SYS_ROLE e on d.CROLE_ID = e.CID 
                //inner join TBL_MSG_USER f on c.CID = f.CUSER_ID
                //where e.CROLE_CODE = 'Maintenance admin' and a.CWC_ID = '{repair.CWC_ID}'").ToListAsync();
                //                if (pushusers.Count > 0) 
                //                {
                //                    Push_Message pm = new Push_Message();
                //                    pm.users = pushusers;
                //                    pm.title = "设备报修消息推送";
                //                    pm.content = $"\n设备：({repair.CWC_NO}){repair.CWC_NAME}\n异常：{repair.CERROR_NAME}\n备注：{repair.CERROR_DESC}";
                //                    var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/msg/MsgEvent/PushMessage", pm).ConfigureAwait(false);
                //                    //if (rst1 != null && rst1.Success == false)
                //                    //{
                //                    //    rst.Success = false;
                //                    //    rst.Content = "推送指派消息失败！";
                //                    //    return rst;
                //                    //}
                //                }



                rst.Success = true;
                rst.Content = "报修成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }


       
        //维修指派
        [HttpGet]
        public async Task<FunctionResult> GetNewRepairDatas(string condition,string assignStatus, string repairType, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR, TBL_BD_WC_D, TBL_EAM_ERROR_CODE, TBL_SYS_DICTIONARY, TBL_SYS_USER, TBL_BD_WC_D>((a, b, c, d, e, p) => new object[] { JoinType.Left, a.CWC_ID == b.CID,
                    JoinType.Left, a.CERROR_ID == c.CID, JoinType.Left, a.CSTATUS == d.CDIC_CODE, JoinType.Left, a.CAPPLY_MAN == e.CUSER_NAME, JoinType.Left, b.CPARENT == p.CID })
                    .Where((a, b, c, d, e) => ((SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "") + SqlFunc.IsNull(c.CERROR_NAME, "") + SqlFunc.IsNull(e.CDISPLAY_NAME, "") + SqlFunc.IsNull(a.CAPPLY_MAN, "")).Contains(condition) || (SqlFunc.IsNull(a.CASSIGNMENT_MAN, "") + SqlFunc.IsNull(a.CREPAIR_MAN, "") + a.CREPAIR_CODE_JOIN).Contains(condition)) 
                    && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED < endTime.AddDays(1)                  
                    && a.CSTATUS == assignStatus // 可重新指派
                    && a.CWAIT_MATERIAL_DATE == null
                    )                    
                    .WhereIF(repairType != "", (a, b, c, d, e, p) => SqlFunc.IsNull(a.REPAIR_TYPE, "") == repairType)
                    .OrderBy((a, b, c, d, e) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d, e, p) => new TBL_EAM_REPAIR
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CWC_NO = b.CWC_NO,
                        CWC_NAME = p.CWC_NAME + "--" + b.CWC_NAME,
                        CERROR_CODE = c.CERROR_CODE,
                        CERROR_NAME = c.CERROR_NAME,
                        CSTATUS_NAME = d.CDIC_NAME,
                        CAPPLY_MAN_NAME = e.CDISPLAY_NAME
                    }).ToPageListAsync(pageIndex, pageSize, totalCount);

                var repairIds = datas.Select(x => x.CID).ToList();
                var Imgs = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_IMG>().Where(x => repairIds.Contains(x.CREPAIR_ID) && x.CTYPE == 1).ToListAsync();
                var childrenIds = datas.Select(x => x.CWC_CHILDREN).ToList();
                var childrenList = await DBProvider.MainDB.Queryable<TBL_BD_WC_D>().Where(x => childrenIds.Contains(x.CID)).ToListAsync();

                if (Imgs.Count > 0)
                {
                    foreach (var item in datas)
                    {
                        var images = Imgs.Where(x => x.CREPAIR_ID == item.CID).ToList();
                        item.ImageList = images;
                    }
                }
                foreach (var item in datas)
                {
                    var childrenModel = childrenList.Where(x => x.CID == item.CWC_CHILDREN).FirstOrDefault();
                    if (childrenModel != null)
                    {
                        item.CWC_Children = childrenModel;
                    }
                }

                rst.Datas = datas;
                rst.Success = true;
                rst.TotalRows = totalCount;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 交接列表
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="repairType"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetHandOverDatas(string condition,string repairType)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR, TBL_BD_WC_D, TBL_EAM_ERROR_CODE, TBL_SYS_DICTIONARY, TBL_SYS_USER, TBL_BD_WC_D>((a, b, c, d, e, p) => new object[] { JoinType.Left, a.CWC_ID == b.CID,
                    JoinType.Left, a.CERROR_ID == c.CID, JoinType.Left, a.CSTATUS == d.CDIC_CODE, JoinType.Left, a.CAPPLY_MAN == e.CUSER_NAME, JoinType.Left, b.CPARENT == p.CID })
                    .Where((a, b, c, d, e) =>
                    (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "") + SqlFunc.IsNull(c.CERROR_NAME, "")).Contains(condition)                  
                    && a.CIS_HAND_OVER==1 && a.CSTATUS == "EAM_REPAIR_STATUS_REPAIR"
                    )
                     .WhereIF(repairType != "", (a, b, c, d, e, p) => SqlFunc.IsNull(a.REPAIR_TYPE, "") == repairType)
                    .OrderBy((a, b, c, d, e) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d, e, p) => new TBL_EAM_REPAIR
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CWC_NO = b.CWC_NO,
                        CWC_NAME = p.CWC_NAME + "--" + b.CWC_NAME,
                        CERROR_CODE = c.CERROR_CODE,
                        CERROR_NAME = c.CERROR_NAME,
                        CSTATUS_NAME = d.CDIC_NAME,
                        CAPPLY_MAN_NAME = e.CDISPLAY_NAME
                    }).ToListAsync();

                var repairIds = datas.Select(x => x.CID).ToList();
                var Imgs = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_IMG>().Where(x => repairIds.Contains(x.CREPAIR_ID) && x.CTYPE == 1).ToListAsync();
                var childrenIds = datas.Select(x => x.CWC_CHILDREN).ToList();
                var childrenList = await DBProvider.MainDB.Queryable<TBL_BD_WC_D>().Where(x => childrenIds.Contains(x.CID)).ToListAsync();

                if (Imgs.Count > 0)
                {
                    foreach (var item in datas)
                    {
                        var images = Imgs.Where(x => x.CREPAIR_ID == item.CID).ToList();
                        item.ImageList = images;
                    }
                }
                foreach (var item in datas)
                {
                    var childrenModel = childrenList.Where(x => x.CID == item.CWC_CHILDREN).FirstOrDefault();
                    if (childrenModel != null)
                    {
                        item.CWC_Children = childrenModel;
                    }
                }

                rst.Datas = datas;
                rst.Success = true;
                rst.TotalRows = totalCount;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        //提交指派数据
        [Obsolete]
        [HttpPost]
        public async Task<FunctionResult> UpdateAssignment_OLD(TBL_EAM_REPAIR model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var repair = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR>().Where(x => x.CID == model.CID).FirstAsync();
                if (repair == null)
                {
                    rst.Success = false;
                    rst.Content = "找不到指派的报修单数据！";
                    return rst;
                }
                if (model.CSTATUS == "EAM_REPAIR_STATUS_ASSIGNMENT")
                {
                    repair.CASSIGNMENT_DATE = DateTime.Now;
                    repair.CASSIGNMENT_MAN = model.CASSIGNMENT_MAN;
                }
                else
                {
                    repair.CUSER_MODIFIED = model.CUSER_MODIFIED;
                    repair.CDATETIME_MODIFIED = model.CDATETIME_MODIFIED;
                }
                repair.CSTATUS = model.CSTATUS;

                var wc = await DBProvider.MainDB.Queryable<TBL_BD_WC>().FirstAsync(x => x.CID == model.CWC_ID);

                var para = await DBProvider.MainDB.Queryable<TBL_SYS_PARAM>().FirstAsync(x => x.CPARAM_CODE == "REPAIR_MAN_PUSH");
                if (para != null && para.CPARAM_VALUE == "Y")
                {
                    var user = await DBProvider.MainDB.Queryable<TBL_SYS_USER, TBL_MSG_USER>((a, b) => new object[] { JoinType.Inner, a.CID == b.CUSER_ID })
                    .Where((a, b) => a.CUSER_NAME == repair.CASSIGNMENT_MAN)
                    .Select((a, b) => new TBL_MSG_USER { CID = SqlFunc.GetSelfAndAutoFill(b.CID) }).FirstAsync();
                    if (user != null)
                    {
                        Push_Message pm = new Push_Message();
                        pm.users = new List<TBL_MSG_USER>();
                        pm.users.Add(user);
                        pm.title = "维修指派消息推送 维修单号：(" + repair.CREPAIR_CODE_JOIN + ")";
                        pm.content = "尊敬的" + user.CUSER_NAME + "，设备" + wc.CWC_NO + "|" + wc.CWC_NAME + "的维修单已指派给您，请尽快安排维修！";

                        var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/msg/MsgEvent/PushMessage", pm);
                        if (rst1 != null && rst1.Success == false)
                        {
                            rst.Success = false;
                            rst.Content = "推送指派消息失败！";
                            return rst;
                        }
                    }
                }

                var result = await DBProvider.MainDB.Updateable<TBL_EAM_REPAIR>(repair).ExecuteCommandAsync();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "更新数据成功！";

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 提交指派数据（指派多人）
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UpdateAssignment(TBL_EAM_REPAIR model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var repair = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR, TBL_BD_WC, TBL_EAM_ERROR_CODE>((a, b, c) => new object[]
                { JoinType.Left,a.CWC_ID == b.CID,JoinType.Left,a.CERROR_ID == c.CID })
                    .Where((a, b, c) => a.CID == model.CID 
                    && (a.CSTATUS == "EAM_REPAIR_STATUS_NEW" || a.CSTATUS == "EAM_REPAIR_STATUS_ASSIGNMENT" || a.CSTATUS == "EAM_REPAIR_STATUS_REPAIR"))
                    .Select((a, b, c) => new TBL_EAM_REPAIR()
                    { CID = SqlFunc.GetSelfAndAutoFill(a.CID), CWC_NO = b.CWC_NO, CWC_NAME = b.CWC_NAME, CERROR_CODE = c.CERROR_CODE, CERROR_NAME = c.CERROR_NAME })
                    .FirstAsync();
                if (repair == null)
                {
                    rst.Success = false;
                    rst.Content = "找不到要指派的报修单数据，请刷新下数据！";
                    return rst;
                }
                if (model.CSTATUS == "EAM_REPAIR_STATUS_ASSIGNMENT")
                {//指派
                    if (model.CREPAIR_MAN_PRE_LIST.Count < 1)
                    {
                        rst.Success = false;
                        rst.Content = "请指定指派人员！";
                        return rst;
                    }

                    if (repair.CIS_HAND_OVER == 0)
                    {
                        repair.CASSIGNMENT_DATE = DateTime.Now;
                        repair.CASSIGNMENT_MAN = model.CASSIGNMENT_MAN; //CurrentUserName;
                        repair.CACCEPT_MODE = 2;
                        repair.CSTATUS = model.CSTATUS;
                    }
                }
                else
                {//驳回
                    rst.Success = false;
                    rst.Content = "发现新版本，请更新软件后再试！";
                    return rst;
                    //repair.CUSER_MODIFIED = model.CUSER_MODIFIED;
                    //repair.CDATETIME_MODIFIED = model.CDATETIME_MODIFIED;
                    //repair.CREMARK = model.CREMARK;

                    //repair.CSTATUS = model.CSTATUS;
                }

               

                if (model.CREPAIR_MAN_PRE_LIST.Count > 0)
                {
                    //删除原有指派人员信息
                    if (repair.CIS_HAND_OVER == 0)
                    {
                        await DBProvider.MainDB.Deleteable<TBL_EAM_REPAIR_MAN>().Where(x => x.CREPAIR_ID == repair.CID).ExecuteCommandAsync();
                        //新增指派人员信息
                        await DBProvider.MainDB.Insertable(model.CREPAIR_MAN_PRE_LIST.Select(x => new TBL_EAM_REPAIR_MAN()
                        {
                            CREPAIR_ID = repair.CID,
                            CREPAIR_CODE = repair.CREPAIR_CODE,
                            CREPAIR_MAN_CODE_PRE = x.CODE,
                            CREPAIR_MAN_NAME_PRE = x.NAME
                        }).ToList()).ExecuteCommandAsync();
                    }
                    else
                    {
                        //新增指派人员信息
                        await DBProvider.MainDB.Insertable(model.CREPAIR_MAN_PRE_LIST.Select(x => new TBL_EAM_REPAIR_MAN()
                        {
                            CREPAIR_ID = repair.CID,
                            CREPAIR_CODE = repair.CREPAIR_CODE,
                            CREPAIR_MAN_CODE_PRE = x.CODE,
                            CREPAIR_MAN_NAME_PRE = x.NAME,
                            CSTART_TIME = DateTime.Now     //指派成功，立即开始                      
                        }).ToList()).ExecuteCommandAsync();
                        // 将维修人修改为当前指派的人
                        repair.CREPAIR_MAN = model.CREPAIR_MAN_PRE_LIST[0].CODE;
                    }
                }
                if (repair.CIS_HAND_OVER == 1)
                {
                    repair.CIS_HAND_OVER = 2;// 交接完成
                }
                var result = await DBProvider.MainDB.Updateable<TBL_EAM_REPAIR>(repair).ExecuteCommandAsync();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "更新数据成功！";
                if (repair.CSTATUS == "EAM_REPAIR_STATUS_ASSIGNMENT")
                {
                    var para = await DBProvider.MainDB.Queryable<TBL_SYS_PARAM>().FirstAsync(x => x.CPARAM_CODE == "REPAIR_MAN_PUSH");
                    if (para != null && para.CPARAM_VALUE == "Y")
                    {
                        #region MyRegion
                        //var users = await DBProvider.MainDB.Queryable<TBL_SYS_USER, TBL_MSG_USER>((a, b) => new object[] { JoinType.Inner, a.CID == b.CUSER_ID })
                        //.Where((a, b) => SqlFunc.ContainsArray(model.CREPAIR_MAN_PRE_LIST.Select(x => x.CODE).ToArray(), a.CUSER_NAME))
                        //.Select((a, b) => new TBL_MSG_USER { CID = SqlFunc.GetSelfAndAutoFill(b.CID) }).ToListAsync();
                        //if (users.Count > 0)
                        //{
                        //    Push_Message pm = new Push_Message();
                        //    pm.users = new List<TBL_MSG_USER>();
                        //    pm.users.AddRange(users);
                        //    pm.title = "维修指派消息推送";
                        //    if (users.Count == 1)
                        //    {
                        //        pm.content = "尊敬的" + users[0].CUSER_NAME + "，维修单" + repair.CREPAIR_CODE + "已指派给您，请尽快安排维修！" + $"\n设备：({repair.CWC_NO}){repair.CWC_NAME}\n异常：{repair.CERROR_NAME}";
                        //    }
                        //    else
                        //    {
                        //        pm.content = "尊敬的" + String.Join('、', users.Select(x => x.CUSER_NAME)) + "，维修单" + repair.CREPAIR_CODE + "已指派给您几位，请尽快安排维修！" + $"\n设备：({repair.CWC_NO}){repair.CWC_NAME}\n异常：{repair.CERROR_NAME}";
                        //    }

                        //    var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/msg/MsgEvent/PushMessage", pm);
                        //    if (rst1 != null && rst1.Success == false)
                        //    {
                        //        rst.Success = false;
                        //        rst.Content = "推送指派消息失败！";
                        //        return rst;
                        //    }
                        //} 
                        #endregion

                        //获取要推送的群组用户
                        var usersModel = DBProvider.MainDB.Queryable<TBL_MSG_GROUP_USER, TBL_MSG_USER>((a, b) => new object[] {
                    JoinType.Inner, a.CUSER_ID==b.CID })
                                .Where((a, b) => a.CGROUP_ID == 207053137567815)
                                .Select((a, b) => new TBL_MSG_USER
                                {
                                    CACCOUNT = b.CACCOUNT
                                }).ToList();

                        List<TBL_MSG_USER> Listmsg = new List<TBL_MSG_USER>();

                        foreach (var item in usersModel)
                        {
                            TBL_MSG_USER msgModel = new TBL_MSG_USER();
                            msgModel.CACCOUNT = item.CACCOUNT;
                            Listmsg.Add(msgModel);
                        }
                        var users = Listmsg;//推送人

                        var repariUser = model.CREPAIR_MAN_PRE_LIST;

                        if (users.Count > 0)
                        {
                            Push_Message pm = new Push_Message();
                            pm.users = new List<TBL_MSG_USER>();
                            pm.users.AddRange(users);
                            //pm.title = "维修指派";
                            pm.title = "维修指派 维修单号：(" + repair.CREPAIR_CODE_JOIN + ")";


                            var userinfo = await DBProvider.MainDB.Queryable<TBL_SYS_USER>().Where(x => x.CUSER_NAME == repair.CAPPLY_MAN).FirstAsync();

                            if (users.Count == 1)
                            {
                                //pm.content = "维修单号:"+repair.CREPAIR_CODE + ",指派人:"+ repariUser[0].NAME+ "" + $"\n设备：({repair.CWC_NO}){repair.CWC_NAME}\n异常：{repair.CERROR_NAME}";
                                pm.content = "报修人:" + (userinfo != null ? userinfo.CDISPLAY_NAME : "") + "," + ",指派人:" + repariUser[0].NAME + "" + $"\n设备：({repair.CWC_NO}){repair.CWC_NAME}\n异常：{repair.CERROR_DESC}";

                            }
                            else
                            {

                                //pm.content = "维修单号:" + repair.CREPAIR_CODE + ",指派人:" + String.Join('、', users.Select(x => x.CUSER_NAME)) + "" + $"\n设备：({repair.CWC_NO}){repair.CWC_NAME}\n异常：{repair.CERROR_NAME}";
                                //pm.content = "报修人:" + (userinfo!=null? userinfo.CDISPLAY_NAME:"")  + ",指派人:" + String.Join('、', users.Select(x => x.CUSER_NAME)) + "" + $"\n设备：({repair.CWC_NO}){repair.CWC_NAME}\n异常：{repair.CERROR_DESC}";
                                pm.content = "报修人:" + (userinfo != null ? userinfo.CDISPLAY_NAME : "") + ",指派人:" + String.Join('、', repariUser.Select(x => x.NAME)) + "" + $"\n设备：({repair.CWC_NO}){repair.CWC_NAME}\n异常：{repair.CERROR_DESC}";
                            }

                            var rst1 = await PostApiDataAsync<FunctionResult>($@"http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair", pm);//调用推送接口
                            if (rst1 != null && rst1.Success == false)
                            {
                                rst.Success = false;
                                rst.Content = "推送指派消息失败！";
                                return rst;
                            }
                        }

                    }
                }
                else
                {
                    var para = await DBProvider.MainDB.Queryable<TBL_SYS_PARAM>().FirstAsync(x => x.CPARAM_CODE == "REPAIR_MAN_PUSH");
                    if (para != null && para.CPARAM_VALUE == "Y")
                    {
                        var users = await DBProvider.MainDB.Queryable<TBL_SYS_USER, TBL_MSG_USER>((a, b) => new object[] { JoinType.Inner, a.CDISPLAY_NAME == b.CUSER_NAME })
                        .Where((a, b) => a.CUSER_NAME == repair.CAPPLY_MAN)
                        .Select((a, b) => new TBL_MSG_USER { CID = SqlFunc.GetSelfAndAutoFill(b.CID) }).ToListAsync();

                        //获取要推送的群组用户
                        var usersModel = DBProvider.MainDB.Queryable<TBL_MSG_GROUP_USER, TBL_MSG_USER>((a, b) => new object[] {
                    JoinType.Inner, a.CUSER_ID==b.CID })
                                .Where((a, b) => a.CGROUP_ID == 207053137567815)
                                .Select((a, b) => new TBL_MSG_USER
                                {
                                    CACCOUNT = b.CACCOUNT
                                }).ToList();

                        List<TBL_MSG_USER> Listmsg = new List<TBL_MSG_USER>();

                        foreach (var item in usersModel)
                        {
                            TBL_MSG_USER msgModel = new TBL_MSG_USER();
                            msgModel.CACCOUNT = item.CACCOUNT;
                            Listmsg.Add(msgModel);
                        }
                        users = Listmsg;

                        if (users.Count > 0)
                        {
                            Push_Message pm = new Push_Message();
                            pm.users = new List<TBL_MSG_USER>();
                            pm.users.AddRange(users);
                            pm.title = "维修驳回";
                            //pm.content = "维修单" + repair.CREPAIR_CODE + "已被驳回！" + $"\n设备：({repair.CWC_NO}){repair.CWC_NAME}\n异常：{repair.CERROR_NAME}" + $"驳回原因：{model.CREMARK}";
                            pm.content = "维修单：" + repair.CREPAIR_CODE_JOIN + "已被驳回！" + $"\n设备：({repair.CWC_NO}){repair.CWC_NAME}\n异常：{repair.CERROR_NAME}" + $"驳回原因：{model.CREMARK}";

                            var rst1 = await PostApiDataAsync<FunctionResult>($@"http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair", pm);//调用推送接口
                            if (rst1 != null && rst1.Success == false)
                            {
                                rst.Success = false;
                                rst.Content = "推送指派消息失败！";
                                return rst;
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        //维修工作台数据
        [HttpGet]
        public async Task<FunctionResult> GetRepairConsole(string condition,string repairType, DateTime startTime, DateTime endTime, int pageIndex, int pageSize, string UserName)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = new List<TBL_EAM_REPAIR>();
                //1.先查询指派的维修单
                var repairdatas = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR, TBL_BD_WC_D, TBL_EAM_ERROR_CODE, TBL_SYS_DICTIONARY, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC_D>((a, b, c, d, e, f, p)
                    => new object[] { JoinType.Left, a.CWC_ID == b.CID, JoinType.Left, a.CERROR_ID == c.CID, JoinType.Left, a.CSTATUS == d.CDIC_CODE,
                    JoinType.Left, a.CAPPLY_MAN == e.CUSER_NAME,JoinType.Left,a.CASSIGNMENT_MAN==f.CUSER_NAME, JoinType.Left, b.CPARENT == p.CID })
                    .Where((a, b, c, d, e, f, p) => (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "") + SqlFunc.IsNull(c.CERROR_NAME, "") + SqlFunc.IsNull(a.CREPAIR_CODE_JOIN, "")).Contains(condition)
                    //&& a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED < endTime
                    && a.CIS_HAND_OVER !=1
                    && (a.CSTATUS == "EAM_REPAIR_STATUS_ASSIGNMENT" || a.CSTATUS== "EAM_REPAIR_STATUS_WAITING")
                    ).WhereIF(repairType != "", (a, b, c, d, e, f, p) => SqlFunc.IsNull(a.REPAIR_TYPE, "") == repairType)
                    .OrderBy((a, b, c, d, e, f, p) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d, e, f, p) => new TBL_EAM_REPAIR
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CWC_NO = b.CWC_NO,
                        CWC_NAME = p.CWC_NAME + "--" + b.CWC_NAME,
                        CERROR_CODE = c.CERROR_CODE,
                        CERROR_NAME = c.CERROR_NAME,
                        CSTATUS_NAME = d.CDIC_NAME, //SqlFunc.IIF(a.CWAIT_MATERIAL_DATE == null, d.CDIC_NAME, "待料中"),
                        CAPPLY_MAN_NAME = SqlFunc.IsNull(e.CDISPLAY_NAME, a.CAPPLY_MAN),
                        CASSIGNMENT_MAN_NAME = SqlFunc.IsNull(f.CDISPLAY_NAME, a.CASSIGNMENT_MAN)
                    }).ToListAsync();
                //1.1.查询指派给自己的维修单
                var selfrepairids = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MAN>()
                    .Where(x => SqlFunc.ContainsArray(repairdatas.Select(y => y.CID).ToArray(), x.CREPAIR_ID) && x.CREPAIR_MAN_CODE_PRE == UserName)
                    .Select(x => x.CREPAIR_ID)
                    .ToListAsync();
                var selfrepairdata = repairdatas.Where(x => selfrepairids.Contains(x.CID)).ToList();
                datas.AddRange(selfrepairdata);
                //3.查询未指派的维修单
                var newrepairdatas = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR, TBL_BD_WC_D, TBL_EAM_ERROR_CODE, TBL_SYS_DICTIONARY, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC_D, TBL_SYS_USER>((a, b, c, d, e, f, p, h) => new object[] { JoinType.Left, a.CWC_ID == b.CID, JoinType.Left, a.CERROR_ID == c.CID, JoinType.Left, a.CSTATUS == d.CDIC_CODE,
                    JoinType.Left, a.CAPPLY_MAN == e.CUSER_NAME,JoinType.Left,a.CASSIGNMENT_MAN==f.CUSER_NAME, JoinType.Left, b.CPARENT == p.CID,JoinType.Left,a.CREPAIR_MAN == h.CUSER_NAME })
                    .WhereIF(repairType != "", (a, b, c, d, e, f, p) => SqlFunc.IsNull(a.REPAIR_TYPE, "") == repairType)
                    .Where((a, b, c, d, e, f) => (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "") + SqlFunc.IsNull(c.CERROR_NAME, "") + SqlFunc.IsNull(a.CREPAIR_CODE_JOIN, "")).Contains(condition)
                    //&& a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED < endTime 
                    && a.CIS_HAND_OVER != 1
                    && (a.CSTATUS == "EAM_REPAIR_STATUS_NEW" || a.CSTATUS == "EAM_REPAIR_STATUS_WAITING"))
                    .OrderBy((a, b, c, d, e, f) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d, e, f, p, h) => new TBL_EAM_REPAIR
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CWC_NO = b.CWC_NO,
                        CWC_NAME = p.CWC_NAME + "--" + b.CWC_NAME,
                        CERROR_CODE = c.CERROR_CODE,
                        CERROR_NAME = c.CERROR_NAME,
                        CREPAIR_MAN_NAME = h.CDISPLAY_NAME,
                        CSTATUS_NAME =d.CDIC_NAME, //SqlFunc.IIF(a.CWAIT_MATERIAL_DATE == null, d.CDIC_NAME, "待料中"),
                        CAPPLY_MAN_NAME = SqlFunc.IsNull(e.CDISPLAY_NAME, a.CAPPLY_MAN),
                        CASSIGNMENT_MAN_NAME = SqlFunc.IsNull(f.CDISPLAY_NAME, a.CASSIGNMENT_MAN)
                    }).ToListAsync();
                var selfnewrep = newrepairdatas.Where(x => string.IsNullOrEmpty(x.CREPAIR_MAN) || x.CREPAIR_MAN == UserName).ToList();
                datas.AddRange(selfnewrep);
                //4.查询维修中的维修单
                var repairingdatas = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR, TBL_BD_WC_D, TBL_EAM_ERROR_CODE, TBL_SYS_DICTIONARY, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC_D, TBL_SYS_USER>((a, b, c, d, e, f, p, h) => new object[] { JoinType.Left, a.CWC_ID == b.CID, JoinType.Left, a.CERROR_ID == c.CID, JoinType.Left, a.CSTATUS == d.CDIC_CODE,
                    JoinType.Left, a.CAPPLY_MAN == e.CUSER_NAME,JoinType.Left,a.CASSIGNMENT_MAN==f.CUSER_NAME, JoinType.Left, b.CPARENT == p.CID ,JoinType.Left,a.CREPAIR_MAN == h.CUSER_NAME})
                    .WhereIF(repairType != "", (a, b, c, d, e, f, p) => SqlFunc.IsNull(a.REPAIR_TYPE, "") == repairType)
                    .Where((a, b, c, d, e, f) => (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "") + SqlFunc.IsNull(c.CERROR_NAME, "") + SqlFunc.IsNull(a.CREPAIR_CODE_JOIN, "")).Contains(condition)
                    //&& a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED < endTime 
                    && a.CIS_HAND_OVER != 1
                    && (a.CREPAIR_MAN == UserName)
                    && (a.CSTATUS == "EAM_REPAIR_STATUS_REPAIR"))
                    .OrderBy((a, b, c, d, e, f) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d, e, f, p, h) => new TBL_EAM_REPAIR
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CWC_NO = b.CWC_NO,
                        CWC_NAME = p.CWC_NAME + "--" + b.CWC_NAME,
                        CERROR_CODE = c.CERROR_CODE,
                        CERROR_NAME = c.CERROR_NAME,
                        CREPAIR_MAN_NAME = h.CDISPLAY_NAME,
                        CSTATUS_NAME = d.CDIC_NAME,
                        CAPPLY_MAN_NAME = e.CDISPLAY_NAME,
                        CASSIGNMENT_MAN_NAME = f.CDISPLAY_NAME
                    }).ToListAsync();
                datas.AddRange(repairingdatas);

                var repairIds = datas.Select(x => x.CID).ToList();
                var images = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_IMG>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                var materials = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MATERIAL>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                //指派用户
                var users = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MAN>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                var childrenIds = datas.Select(x => x.CWC_CHILDREN).ToList();
                var childrenList = await DBProvider.MainDB.Queryable<TBL_BD_WC_D>().Where(x => childrenIds.Contains(x.CID)).ToListAsync();

                foreach (var item in datas)
                {
                    var Imgs = images.Where(x => x.CREPAIR_ID == item.CID).ToList();
                    if (Imgs.Count > 0)
                    {
                        item.ImageList = Imgs;
                    }
                    var Materials = materials.Where(x => x.CREPAIR_ID == item.CID).ToList();
                    if (Materials.Count > 0)
                    {
                        item.MaterialList = Materials;
                    }
                    //指派用户
                    var repairusers = users.Where(x => x.CREPAIR_ID == item.CID).ToList();
                    if (repairusers.Count > 0)
                    {
                        item.CREPAIR_MAN_PRE_LIST = repairusers.Select(x => new TBL_EAM_REPAIR.REPAIR_USER { CODE = x.CREPAIR_MAN_CODE_PRE, NAME = x.CREPAIR_MAN_NAME_PRE }).ToList();
                    }
                    var childrenModel = childrenList.Where(x => x.CID == item.CWC_CHILDREN).FirstOrDefault();
                    if (childrenModel != null)
                    {
                        item.CWC_Children = childrenModel;
                    }
                }
                datas = datas.OrderByDescending(x => x.CAPPLY_DATE).ToList();
               // List<long> ids = datas.Select(n=>n.CID).ToList();
                rst.Datas = datas;
                rst.Success = true;
                rst.TotalRows = datas.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        //提交维修工作台数据
        [HttpPost]
        public async Task<FunctionResult> UpdateRepairConsole(TBL_EAM_REPAIR model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                string sql = "";
                DateTime startTime = DateTime.Now;

                var repair = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR>()
                    .LeftJoin<TBL_BD_WC_D>((a, b) => a.CWC_ID == b.CID)
                    .LeftJoin<TBL_BD_WC_D>((a, b, c) => b.CPARENT == c.CID)
                    .LeftJoin<TBL_EAM_ERROR_CODE>((a, b, c, d) => a.CERROR_ID == d.CID)
                    .LeftJoin<TBL_SYS_USER>((a, b, c, d, e) => a.CREPAIR_MAN == e.CUSER_NAME)
                    .LeftJoin<TBL_SYS_USER>((a, b, c, d, e, f) => a.CCLOSE_MAN == f.CUSER_NAME)
                    .Where((a, b, c, d, e, f) => a.CID == model.CID && (a.CSTATUS == "EAM_REPAIR_STATUS_NEW" || a.CSTATUS == "EAM_REPAIR_STATUS_ASSIGNMENT" ||
                    a.CSTATUS == "EAM_REPAIR_STATUS_REPAIR" || a.CSTATUS== "EAM_REPAIR_STATUS_WAITING")
                    ).Select((a, b, c, d, e, f) => new TBL_EAM_REPAIR
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CWC_NAME = c.CWC_NAME + "--" + b.CWC_NAME,
                        CWC_NO = b.CWC_NO,
                        CERROR_CODE = d.CERROR_CODE,
                        CERROR_NAME = d.CERROR_NAME,
                        CREPAIR_MAN_NAME = SqlFunc.IsNull(e.CDISPLAY_NAME, a.CREPAIR_MAN),
                        CCLOSE_MAN_NAME = SqlFunc.IsNull(f.CDISPLAY_NAME, a.CCLOSE_MAN)
                    }, true).FirstAsync();

                if (repair == null)
                {
                    rst.Success = false;
                    rst.Content = "找不到提交的报修单数据！";
                    return rst;
                }

                //如果是待料
                if (model.CSTATUS == "EAM_REPAIR_STATUS_WAITING")
                {
                    repair.CWAIT_MATERIAL_DATE = repair.CWAIT_MATERIAL_DATE??DateTime.Now;//待料开始时间
                    repair.CIS_WAIT_MATERIAL = 1;
                    repair.CREPAIR_MAN = model.CREPAIR_MAN;
                    repair.CDATETIME_MODIFIED = DateTime.Now;
                    repair.CUSER_MODIFIED = CurrentUserName;
                    repair.CSTATUS = model.CSTATUS;
                    repair.CREPAIR_TYPE = model.CREPAIR_TYPE;
                    repair.CIS_START_TIME = 0;//待料未开始

                    if (repair.CACCEPT_MODE == 1)
                    { 
                        // 自接(自己给自己指派)
                        repair.CASSIGNMENT_DATE = DateTime.Now;
                        repair.CASSIGNMENT_MAN =model.CREPAIR_MAN;
                    }
                    //相关车间主管账号信息
                    //var floor = await DBProvider.MainDB.Queryable<TBL_BD_FUNC_FOUR_CONF>().Where(a => a.WORKSHOP_NAME == model.CSTATION_NAME).FirstAsync();
                    ////楼层总管账号信息
                    //var housekeeper = await DBProvider.MainDB.Queryable<TBL_BD_FUNC_FOUR_CONF>().Where(a => a.CFLOOR == floor.CFLOOR && a.WORKSHOP_NAME.IsNullOrEmpty()).FirstAsync();
                    //List<string> userName = new List<string>();
                    //userName.Add(floor.CDIRECTOR_NAME);
                    //userName.Add(housekeeper.CDIRECTOR_NAME);
                    //var user = await DBProvider.MainDB.Queryable<TBL_MSG_USER>().Where(a => userName.Contains(a.CUSER_NAME)).ToListAsync();

                    var user = await DBProvider.MainDB.Queryable<TBL_MSG_USER>().Where(a => a.CACCOUNT == "cs").FirstAsync();//暂时使用测试账号
                    var wc = await DBProvider.MainDB.Queryable<TBL_BD_WC>().FirstAsync(x => x.CID == model.CWC_ID);
                    if (user != null)
                    {
                        Push_Message pm = new Push_Message();
                        pm.users = new List<TBL_MSG_USER>();
                        pm.users.Add(user);
                        pm.title = "待料消息推送 维修单号：(" + model.CREPAIR_CODE_JOIN + ")";
                        if (wc==null && model.CWC_ID==-1)
                        {
                            pm.content = "尊敬的" + user.CUSER_NAME + "，" + model.CREPAIR_MAN + "提交了【厂房设施】-【"+ repair.CSTATION_NAME+"】维修的待料信息，请及时处理";
                        }
                        else
                        {
                            pm.content = "尊敬的" + user.CUSER_NAME + "，" + model.CREPAIR_MAN + "提交了维修设备" + wc.CWC_NO + "|" + wc.CWC_NAME + "的待料信息";
                        }
                        
                        var rst1 = await PostApiDataAsync<FunctionResult>($@"http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair", pm);//调用推送接口
                        if (rst1 != null && rst1.Success == false)
                        {
                            rst.Success = false;
                            rst.Content = "推送待料审核消息失败！";
                            return rst;
                        }
                    }
                }
                else
                {
                    if (model.CSTATUS == "EAM_REPAIR_STATUS_REPAIR")
                    {
                        repair.CSTART_REPAIR_DATE = repair.CSTART_REPAIR_DATE??DateTime.Now;//维修开始时间
                        repair.CREPAIR_MAN = model.CREPAIR_MAN;

                        if (repair.CACCEPT_MODE == 1)
                        {
                            // 自接(自己给自己指派)
                            repair.CASSIGNMENT_DATE = repair.CASSIGNMENT_DATE??DateTime.Now;//派工时间
                            repair.CASSIGNMENT_MAN = model.CREPAIR_MAN;
                        }

                        // 计时
                        if (repair.CIS_START_TIME == 0)
                        {
                            // 开始计时
                            repair.CIS_START_TIME = 1;
                            // 开始计时时间（等于维修开始时间）
                            repair.CTIMING_START = repair.CTIMING_START??repair.CSTART_REPAIR_DATE;

                            if (repair.CIS_WAIT_MATERIAL == 1)
                            {
                                // 暂时默认以维修开始作为待料完成时间
                                repair.CMATERIAL_PREP_FINI_TIME = DateTime.Now;
                                // 需要待料,以待料完成时间15分钟为界限(正式)
                                startTime = (DateTime)repair.CMATERIAL_PREP_FINI_TIME;
                            }
                            else
                            {
                                // 以下单时间15分钟为界限
                               startTime = repair.CDATETIME_CREATED;
                            }

                            if (startTime.AddMinutes(15) < repair.CSTART_REPAIR_DATE)
                            {
                                // 如果下单时间超过15分钟，下单后15分钟开始计时
                                repair.CTIMING_START = repair.CDATETIME_CREATED.AddMinutes(15);
                                repair.CIS_OVERTIME_ACCP = 1;// 接单超时
                            }
                        }
                    }
                    else if (model.CSTATUS == "EAM_REPAIR_STATUS_COMPLETE" && string.IsNullOrEmpty(repair.CREPAIR_MAN))//如果是直接完成，给维修指派人赋值
                    {
                        repair.CREPAIR_MAN = model.CREPAIR_MAN;
                        repair.CASSIGNMENT_MAN = model.CREPAIR_MAN;
                        repair.CASSIGNMENT_DATE = DateTime.Now;
                        repair.CEND_REPAIR_DATE = DateTime.Now;
                    }
                    else
                    {
                        repair.CEND_REPAIR_DATE = DateTime.Now;
                    }
                    repair.CSTATUS = model.CSTATUS;
                    repair.CERROR_ID = model.CERROR_ID;
                    repair.CREPAIR_DESC = model.CREPAIR_DESC;
                    repair.CCAUSE = model.CCAUSE;
                    repair.CAUDIT_DEPARTMNT = model.CAUDIT_DEPARTMNT;
                    repair.CREMARK = model.CREMARK;
                    repair.CREPAIR_TYPE = model.CREPAIR_TYPE;
                }

                if (repair.CSTATUS == "EAM_REPAIR_STATUS_COMPLETE" && repair.CSTART_REPAIR_DATE == null)
                {
                    //repair.CSTART_REPAIR_DATE = repair.CEND_REPAIR_DATE;
                    rst.Success = false;
                    rst.Content = "还未开始,不能选择完成！";
                    return rst;
                }

                if (model.ImageList.Count > 0)
                {
                    foreach (var item in model.ImageList)
                    {
                        item.CREPAIR_ID = repair.CID;
                        item.CTYPE = 2;
                    }
                    var existimages = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_IMG>().Where(x => x.CREPAIR_ID == repair.CID).ToListAsync();
                    List<TBL_EAM_REPAIR_IMG> newimgs = new List<TBL_EAM_REPAIR_IMG>();
                    if (existimages != null)
                    {
                        newimgs = model.ImageList.Where(x => existimages.Where(y => y.CIMAGE_PATH == x.CIMAGE_PATH).Any() == false).ToList();
                    }
                    else
                    {
                        newimgs = model.ImageList;
                    }
                    var result1 = await DBProvider.MainDB.Insertable<TBL_EAM_REPAIR_IMG>(newimgs).ExecuteCommandAsync();
                    if (result1 < 1)
                    {
                        rst.Success = false;
                        rst.Content = "保存维修图片数据失败！";
                        return rst;
                    }
                }


                if (model.MaterialList.Count > 0)
                {
                    foreach (var item in model.MaterialList)
                    {
                        item.CREPAIR_ID = repair.CID;
                    }
                    //var existrepairs = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MATERIAL>().Where(x => x.CREPAIR_ID == repair.CID).ToListAsync();
                    //List<TBL_EAM_REPAIR_MATERIAL> newmaterial = new List<TBL_EAM_REPAIR_MATERIAL>();
                    //if (existrepairs != null)
                    //{
                    //    newmaterial = model.MaterialList.Where(x =>! existrepairs.Exists(y => y.CID == x.CID)).ToList();
                    //}
                    //else
                    //{
                    //    newmaterial = model.MaterialList;
                    //}

                    sql = $"delete from TBL_EAM_REPAIR_MATERIAL where CREPAIR_ID={repair.CID}";
                    await DBProvider.MainDB.Ado.ExecuteCommandAsync(sql);

                    var result1 = await DBProvider.MainDB.Insertable<TBL_EAM_REPAIR_MATERIAL>(model.MaterialList).ExecuteCommandAsync();
                    if (result1 < 1)
                    {
                        rst.Success = false;
                        rst.Content = "保存耗材数据失败！";
                        return rst;
                    }
                }
                

                var result = await DBProvider.MainDB.Updateable<TBL_EAM_REPAIR>(repair).ExecuteCommandAsync();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新数据失败！";
                    return rst;
                }

                if (repair.CSTATUS == "EAM_REPAIR_STATUS_COMPLETE")
                {
                     sql = $"update TBL_EAM_REPAIR_MAN set CEND_TIME=getdate() where CREPAIR_ID={model.CID} and CREPAIR_MAN_CODE_PRE ='{model.CREPAIR_MAN}'";
                    await DBProvider.MainDB.Ado.ExecuteCommandAsync(sql);
                }
                else if (repair.CSTATUS == "EAM_REPAIR_STATUS_REPAIR")
                {
                    if (repair.CACCEPT_MODE == 1)
                    {
                        // 插入维修人员
                        await DBProvider.MainDB.Insertable(new TBL_EAM_REPAIR_MAN()
                        {
                            CREPAIR_ID = repair.CID,
                            CREPAIR_CODE = repair.CREPAIR_CODE,
                            CREPAIR_MAN_CODE_PRE = model.CREPAIR_MAN,
                            CREPAIR_MAN_NAME_PRE = model.CREPAIR_MAN_NAME,
                            CSTART_TIME = repair.CSTART_REPAIR_DATE                    
                        }).ExecuteCommandAsync();
                    }
                    else
                    {
                        // 更新维修人员的开始时间
                        sql = $"update TBL_EAM_REPAIR_MAN set CEND_TIME=getdate() where CREPAIR_ID={model.CID} and CREPAIR_MAN_CODE_PRE ='{model.CREPAIR_MAN}'";
                        await DBProvider.MainDB.Ado.ExecuteCommandAsync(sql);
                    }
                }

                   


                rst.Success = true;
                rst.Content = "更新数据成功！";
                if (repair.CSTATUS == "EAM_REPAIR_STATUS_COMPLETE")
                {
                    //推送消息给到设备报修人员
                    var para = await DBProvider.MainDB.Queryable<TBL_SYS_PARAM>().FirstAsync(x => x.CPARAM_CODE == "REPAIR_MAN_PUSH");
                    if (para != null && para.CPARAM_VALUE == "Y")
                    {
                        //var users = await DBProvider.MainDB.Queryable<TBL_SYS_USER, TBL_MSG_USER>((a, b) => new object[] { JoinType.Inner, a.CID == b.CUSER_ID })
                        //.Where((a, b) => a.CUSER_NAME == repair.CAPPLY_MAN && a.CUSER_NAME == repair.CASSIGNMENT_MAN)
                        //.Select((a, b) => new TBL_MSG_USER { CID = SqlFunc.GetSelfAndAutoFill(b.CID) }).ToListAsync();
                        //if (users.Count > 0)
                        //{
                        //    Push_Message pm = new Push_Message();
                        //    pm.users = new List<TBL_MSG_USER>();
                        //    pm.users.AddRange(users);
                        //    pm.title = "维修完成消息推送";
                        //    pm.content = "维修单" + repair.CREPAIR_CODE + "已维修完成！" + $"\n设备：({repair.CWC_NO}){repair.CWC_NAME}\n异常：{repair.CERROR_NAME}\n请查看后将维修单关闭！";
                        //    var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/msg/MsgEvent/PushMessage", pm).ConfigureAwait(false);
                        //}

                        var users = await DBProvider.MainDB.Queryable<TBL_SYS_USER, TBL_MSG_USER>((a, b) => new object[] { JoinType.Inner, a.CDISPLAY_NAME == b.CUSER_NAME })
                        .Where((a, b) => a.CUSER_NAME == repair.CAPPLY_MAN)
                        .Select((a, b) => new TBL_MSG_USER { CID = SqlFunc.GetSelfAndAutoFill(b.CID) }).ToListAsync();

                        //获取要推送的群组用户
                        var usersModel = DBProvider.MainDB.Queryable<TBL_MSG_GROUP_USER, TBL_MSG_USER>((a, b) => new object[] {
                    JoinType.Inner, a.CUSER_ID==b.CID })
                                .Where((a, b) => a.CGROUP_ID == 207053137567815)
                                .Select((a, b) => new TBL_MSG_USER
                                {
                                    CACCOUNT = b.CACCOUNT
                                }).ToList();

                        List<TBL_MSG_USER> Listmsg = new List<TBL_MSG_USER>();

                        foreach (var item in usersModel)
                        {
                            TBL_MSG_USER msgModel = new TBL_MSG_USER();
                            msgModel.CACCOUNT = item.CACCOUNT;
                            Listmsg.Add(msgModel);
                        }
                        users = Listmsg;

                        if (users.Count > 0)
                        {
                            Push_Message pm = new Push_Message();
                            pm.users = new List<TBL_MSG_USER>();
                            pm.users.AddRange(users);
                            pm.title = "维修完成消息推送 维修单号：(" + repair.CREPAIR_CODE_JOIN + ")";
                            //pm.content = "维修单" + repair.CREPAIR_CODE + "已维修完成！" + $"\n设备：({repair.CWC_NO}){repair.CWC_NAME}\n异常：{repair.CERROR_DESC}\n请查看后将维修单关闭！";
                            pm.content = "已维修完成：(维修人员:" + repair.CREPAIR_MAN_NAME + $"\n设备：({repair.CWC_NO}){repair.CWC_NAME}\n异常：{repair.CERROR_DESC}\n请查看后将维修单关闭！)";


                            var rst1 = await PostApiDataAsync<FunctionResult>($@"http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair", pm);//调用推送接口
                            if (rst1 != null && rst1.Success == false)
                            {
                                rst.Success = false;
                                rst.Content = "推送指派消息失败！";
                                return rst;
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 退回重派
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>

        [HttpPost]
        public async Task<FunctionResult> UpdateReturn(TBL_EAM_REPAIR model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (!(model.CSTATUS == "EAM_REPAIR_STATUS_NEW" || 
                    model.CSTATUS == "EAM_REPAIR_STATUS_ASSIGNMENT"
                    || model.CSTATUS == "EAM_REPAIR_STATUS_WAITING"
                    || model.CSTATUS == "EAM_REPAIR_STATUS_REPAIR"
                    ))
                {
                    throw new Exception("只有维修单状态为待派工、已指派、待料中、维修中时，才可退回重派");
                }
                string sql = $"update TBL_EAM_REPAIR set CIS_RE_ASSIGN=1,CSTATUS='EAM_REPAIR_STATUS_NEW',CREPAIR_MAN='',CSTART_REPAIR_DATE=null where cid={model.CID}";

                await DBProvider.MainDB.Ado.ExecuteCommandAsync(sql);

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 退回交接
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>

        [HttpPost]
        public async Task<FunctionResult> UpdateHandOver(TBL_EAM_REPAIR model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (model.CSTATUS != "EAM_REPAIR_STATUS_REPAIR")
                {
                    throw new Exception("只有维修单为维修状态时，才可退回交接");
                }
                string sql = $"update TBL_EAM_REPAIR set CIS_HAND_OVER=1,CIS_HAND_TIME=getdate() where cid={model.CID}";

                await DBProvider.MainDB.Ado.ExecuteCommandAsync(sql);

                sql = $"update TBL_EAM_REPAIR_MAN set CEND_TIME=getdate() where CREPAIR_ID={model.CID} and CREPAIR_MAN_CODE_PRE='{model.CREPAIR_MAN}' and CEND_TIME IS NULL";
                await DBProvider.MainDB.Ado.ExecuteCommandAsync(sql);

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }





        //维修工作台驳回
        [HttpPost]
        public async Task<FunctionResult> WorkbenchReject(TBL_EAM_REPAIR model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (true)
                {
                    rst.Success = false;
                    rst.Content = "发现新版本，请先更新应用！";
                    return rst;
                }
                var repair = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR>()
                    .Where(x => x.CID == model.CID && (x.CSTATUS == "EAM_REPAIR_STATUS_NEW" || x.CSTATUS == "EAM_REPAIR_STATUS_ASSIGNMENT")
                    ).FirstAsync();
                if (repair == null)
                {
                    rst.Success = false;
                    rst.Content = "找不到允许驳回的报修单数据,请刷新数据！";
                    return rst;
                }
                repair.CUSER_MODIFIED = model.CUSER_MODIFIED;
                repair.CDATETIME_MODIFIED = model.CDATETIME_MODIFIED;
                repair.CREMARK = model.CREMARK;
                repair.CREPAIR_MAN = CurrentUserName;
                repair.CREPAIR_DESC = model.CREPAIR_DESC;
                repair.CSTATUS = model.CSTATUS;
                if (model.ImageList.Count > 0)
                {
                    foreach (var item in model.ImageList)
                    {
                        item.CREPAIR_ID = repair.CID;
                        item.CTYPE = 2;
                    }
                    var existimages = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_IMG>().Where(x => x.CREPAIR_ID == repair.CID).ToListAsync();
                    List<TBL_EAM_REPAIR_IMG> newimgs = new List<TBL_EAM_REPAIR_IMG>();
                    if (existimages != null)
                    {
                        newimgs = model.ImageList.Where(x => existimages.Where(y => y.CIMAGE_PATH == x.CIMAGE_PATH).Any() == false).ToList();
                    }
                    else
                    {
                        newimgs = model.ImageList;
                    }
                    var result1 = await DBProvider.MainDB.Insertable<TBL_EAM_REPAIR_IMG>(newimgs).ExecuteCommandAsync();
                    if (result1 < 1)
                    {
                        rst.Success = false;
                        rst.Content = "保存维修图片数据失败！";
                        return rst;
                    }
                }
                var result = await DBProvider.MainDB.Updateable<TBL_EAM_REPAIR>(repair).ExecuteCommandAsync();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新数据失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "更新数据成功！";
                var para = await DBProvider.MainDB.Queryable<TBL_SYS_PARAM>().FirstAsync(x => x.CPARAM_CODE == "REPAIR_MAN_PUSH");
                if (para != null && para.CPARAM_VALUE == "Y")
                {
                    //var users = await DBProvider.MainDB.Queryable<TBL_SYS_USER, TBL_MSG_USER>((a, b) => new object[] { JoinType.Inner, a.CID == b.CUSER_ID })
                    //.Where((a, b) => a.CUSER_NAME == repair.CAPPLY_MAN)
                    //.Select((a, b) => new TBL_MSG_USER { CID = SqlFunc.GetSelfAndAutoFill(b.CID) }).ToListAsync();
                    //if (users.Count > 0)
                    //{
                    //    Push_Message pm = new Push_Message();
                    //    pm.users = new List<TBL_MSG_USER>();
                    //    pm.users.AddRange(users);
                    //    pm.title = "维修驳回";
                    //    pm.content = "维修单" + repair.CREPAIR_CODE + "已被驳回！" + $"\n设备：({repair.CWC_NO}){repair.CWC_NAME}\n异常：{repair.CERROR_NAME}" + $"驳回原因：{repair.CREMARK}";


                    //    var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/msg/MsgEvent/PushMessage", pm);
                    //    if (rst1 != null && rst1.Success == false)
                    //    {
                    //        rst.Success = false;
                    //        rst.Content = "推送指派消息失败！";
                    //        return rst;
                    //    }
                    //}

                    var users = await DBProvider.MainDB.Queryable<TBL_SYS_USER, TBL_MSG_USER>((a, b) => new object[] { JoinType.Inner, a.CDISPLAY_NAME == b.CUSER_NAME })
                      .Where((a, b) => a.CUSER_NAME == repair.CAPPLY_MAN)
                      .Select((a, b) => new TBL_MSG_USER { CID = SqlFunc.GetSelfAndAutoFill(b.CID) }).ToListAsync();

                    //获取要推送的群组用户
                    var usersModel = DBProvider.MainDB.Queryable<TBL_MSG_GROUP_USER, TBL_MSG_USER>((a, b) => new object[] {
                    JoinType.Inner, a.CUSER_ID==b.CID })
                            .Where((a, b) => a.CGROUP_ID == 207053137567815)
                            .Select((a, b) => new TBL_MSG_USER
                            {
                                CACCOUNT = b.CACCOUNT
                            }).ToList();

                    List<TBL_MSG_USER> Listmsg = new List<TBL_MSG_USER>();

                    foreach (var item in usersModel)
                    {
                        TBL_MSG_USER msgModel = new TBL_MSG_USER();
                        msgModel.CACCOUNT = item.CACCOUNT;
                        Listmsg.Add(msgModel);
                    }
                    users = Listmsg;

                    if (users.Count > 0)
                    {
                        Push_Message pm = new Push_Message();
                        pm.users = new List<TBL_MSG_USER>();
                        pm.users.AddRange(users);
                        //pm.title = "维修驳回 维修单号：(" + repair.CREPAIR_CODE_JOIN + ")";
                        //pm.content = "维修单" + repair.CREPAIR_CODE + "已被驳回！" + $"\n设备：({repair.CWC_NO}){repair.CWC_NAME}\n异常：{repair.CERROR_NAME}" + $"驳回原因：{repair.CREMARK}";
                        pm.title = "维修驳回";
                        pm.content = "维修单" + repair.CREPAIR_CODE_JOIN + "已被驳回！" + $"\n设备：({repair.CWC_NO}){repair.CWC_NAME}\n异常：{repair.CERROR_NAME}" + $"驳回原因：{repair.CREMARK}";


                        var rst1 = await PostApiDataAsync<FunctionResult>($@"http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair", pm);//调用推送接口
                        if (rst1 != null && rst1.Success == false)
                        {
                            rst.Success = false;
                            rst.Content = "推送指派消息失败！";
                            return rst;
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        //故障关闭数据
        [HttpGet]
        public async Task<FunctionResult> GetRepairComplete(string condition, DateTime startTime, DateTime endTime, int pageIndex, int pageSize, string UserName)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                // string userName = UserName;//"zj";//SqlFunc.IsNull(CurrentUserName, "lh");
                if (UserName == "UNKNOWN" || string.IsNullOrEmpty(UserName))
                {
                    rst.Success = false;
                    rst.Content = "未获取到登录用户!";
                }

                RefAsync<int> totalCount = 0;

                // 取主管所属的车间
                string sql = @$"select 
f.cwc_id 
from TBL_SYS_ROLE a join tbl_sys_user_role_map b on a.cid=b.crole_id
join tbl_sys_user c on b.cuser_id=c.cid
join tbl_sys_user_org_map d on c.cid=d.cuser_id
join tbl_sys_cwc_org_map f on d.corg_id=f.corg_id
where c.cuser_name='{UserName}' and a.crole_code='UN-20'";

                DataTable dt = await DBProvider.MainDB.Ado.GetDataTableAsync(sql);
                long wcId = 0;
                if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
                {
                    wcId = long.Parse(dt.Rows[0][0].ToString());
                }

                // 本人下的维修单或所属车间主管的维修单
                var datas = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR, TBL_BD_WC_D, TBL_EAM_ERROR_CODE, TBL_SYS_DICTIONARY, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC_D>((a, b, c, d, e, f, g, p) => new object[] { JoinType.Left, a.CWC_ID == b.CID, JoinType.Left, a.CERROR_ID == c.CID,
                    JoinType.Left, a.CSTATUS == d.CDIC_CODE, JoinType.Left, a.CAPPLY_MAN == e.CUSER_NAME, JoinType.Left, a.CASSIGNMENT_MAN == f.CUSER_NAME,JoinType.Left,a.CREPAIR_MAN==g.CUSER_NAME, JoinType.Left, b.CPARENT == p.CID })
                    .Where((a, b, c, d, e, f, g) => (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "") + SqlFunc.IsNull(c.CERROR_NAME, "")).Contains(condition) && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED < endTime.AddDays(1) && (a.CSTATUS == "EAM_REPAIR_STATUS_COMPLETE")
                    && (a.CAPPLY_MAN == UserName || a.CSTATION_ID == wcId))
                    .OrderBy((a, b, c, d, e, f, g) => a.CEND_REPAIR_DATE, OrderByType.Desc)
                    .Select((a, b, c, d, e, f, g, p) => new TBL_EAM_REPAIR
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CWC_NO = b.CWC_NO,
                        CWC_NAME = p.CWC_NAME + "--" + b.CWC_NAME,
                        CERROR_CODE = c.CERROR_CODE,
                        CERROR_NAME = c.CERROR_NAME,
                        CSTATUS_NAME = d.CDIC_NAME,
                        CAPPLY_MAN_NAME = e.CDISPLAY_NAME,
                        CASSIGNMENT_MAN_NAME = f.CDISPLAY_NAME,
                        CREPAIR_MAN_NAME = g.CDISPLAY_NAME
                    })
                    .ToPageListAsync(pageIndex, pageSize, totalCount);

                //var repairIds = datas.Select(x => x.CID).ToList();
                //var images = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_IMG>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                //var materials = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MATERIAL>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                ////指派用户
                //var users = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MAN>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                //var childrenIds = datas.Select(x => x.CWC_CHILDREN).ToList();
                //var childrenList = await DBProvider.MainDB.Queryable<TBL_BD_WC_D>().Where(x => childrenIds.Contains(x.CID)).ToListAsync();
                //foreach (var item in datas)
                //{
                //    var Imgs = images.Where(x => x.CREPAIR_ID == item.CID).ToList();
                //    if (Imgs.Count > 0)
                //    {
                //        item.ImageList = Imgs;
                //    }
                //    var Materials = materials.Where(x => x.CREPAIR_ID == item.CID).ToList();
                //    if (Materials.Count > 0)
                //    {
                //        item.MaterialList = Materials;
                //    }
                //    //指派用户
                //    var repairusers = users.Where(x => x.CREPAIR_ID == item.CID).ToList();
                //    if (repairusers.Count > 0)
                //    {
                //        item.CREPAIR_MAN_PRE_LIST = repairusers.Select(x => new TBL_EAM_REPAIR.REPAIR_USER { CODE = x.CREPAIR_MAN_CODE_PRE, NAME = x.CREPAIR_MAN_NAME_PRE }).ToList();
                //    }
                //    var childrenModel = childrenList.Where(x => x.CID == item.CWC_CHILDREN).FirstOrDefault();
                //    if (childrenModel != null)
                //    {
                //        item.CWC_Children = childrenModel;
                //    }

                //}

                rst.Datas = datas;
                rst.Success = true;
                rst.TotalRows = totalCount;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }


        private async Task<FunctionResult> GetRepairCompleteBak(string condition, DateTime startTime, DateTime endTime, int pageIndex, int pageSize, string UserName)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                // string userName = UserName;//"zj";//SqlFunc.IsNull(CurrentUserName, "lh");
                if (UserName == "UNKNOWN" || string.IsNullOrEmpty(UserName))
                {
                    rst.Success = false;
                    rst.Content = "未获取到登录用户!";
                }

                int SCcount = 0;
                int PZcount = 0;
                VIEW_SCSH SCSHModel = DBProvider.MainDB.Queryable<VIEW_SCSH>().Where(a => a.CUSER_NAME == UserName).First();

                if (SCSHModel != null)
                {
                    SCcount = 1;//有生产权限
                }

                VIEW_PZSH PZSHModel = DBProvider.MainDB.Queryable<VIEW_PZSH>().Where(a => a.CUSER_NAME == UserName).First();

                if (PZSHModel != null)
                {
                    PZcount = 1;//有品质权限
                }

                RefAsync<int> totalCount = 0;

                if (SCcount > 0 && PZcount > 0)
                {
                    var datas = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR, TBL_BD_WC_D, TBL_EAM_ERROR_CODE, TBL_SYS_DICTIONARY, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC_D>((a, b, c, d, e, f, g, p) => new object[] { JoinType.Inner, a.CWC_ID == b.CID, JoinType.Left, a.CERROR_ID == c.CID,
                    JoinType.Left, a.CSTATUS == d.CDIC_CODE, JoinType.Left, a.CAPPLY_MAN == e.CUSER_NAME, JoinType.Left, a.CASSIGNMENT_MAN == f.CUSER_NAME,JoinType.Left,a.CREPAIR_MAN==g.CUSER_NAME, JoinType.Left, b.CPARENT == p.CID })
                    .Where((a, b, c, d, e, f, g) => (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "") + SqlFunc.IsNull(c.CERROR_NAME, "")).Contains(condition) && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED < endTime && (a.CSTATUS == "EAM_REPAIR_STATUS_COMPLETE"))
                    .OrderBy((a, b, c, d, e, f, g) => a.CDATETIME_CREATED, OrderByType.Desc)
                    .Select((a, b, c, d, e, f, g, p) => new TBL_EAM_REPAIR
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CWC_NO = b.CWC_NO,
                        CWC_NAME = p.CWC_NAME + "--" + b.CWC_NAME,
                        CERROR_CODE = c.CERROR_CODE,
                        CERROR_NAME = c.CERROR_NAME,
                        CSTATUS_NAME = d.CDIC_NAME,
                        CAPPLY_MAN_NAME = e.CDISPLAY_NAME,
                        CASSIGNMENT_MAN_NAME = f.CDISPLAY_NAME,
                        CREPAIR_MAN_NAME = g.CDISPLAY_NAME
                    }).ToPageListAsync(pageIndex, pageSize, totalCount);

                    var repairIds = datas.Select(x => x.CID).ToList();
                    var images = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_IMG>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                    var materials = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MATERIAL>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                    //指派用户
                    var users = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MAN>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                    var childrenIds = datas.Select(x => x.CWC_CHILDREN).ToList();
                    var childrenList = await DBProvider.MainDB.Queryable<TBL_BD_WC_D>().Where(x => childrenIds.Contains(x.CID)).ToListAsync();
                    foreach (var item in datas)
                    {
                        var Imgs = images.Where(x => x.CREPAIR_ID == item.CID).ToList();
                        if (Imgs.Count > 0)
                        {
                            item.ImageList = Imgs;
                        }
                        var Materials = materials.Where(x => x.CREPAIR_ID == item.CID).ToList();
                        if (Materials.Count > 0)
                        {
                            item.MaterialList = Materials;
                        }
                        //指派用户
                        var repairusers = users.Where(x => x.CREPAIR_ID == item.CID).ToList();
                        if (repairusers.Count > 0)
                        {
                            item.CREPAIR_MAN_PRE_LIST = repairusers.Select(x => new TBL_EAM_REPAIR.REPAIR_USER { CODE = x.CREPAIR_MAN_CODE_PRE, NAME = x.CREPAIR_MAN_NAME_PRE }).ToList();
                        }
                        var childrenModel = childrenList.Where(x => x.CID == item.CWC_CHILDREN).FirstOrDefault();
                        if (childrenModel != null)
                        {
                            item.CWC_Children = childrenModel;
                        }

                    }

                    rst.Datas = datas;
                    rst.Success = true;
                    rst.TotalRows = totalCount;
                }
                else if (SCcount > 0 && PZcount == 0)
                {
                    var datas = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR, TBL_BD_WC_D, TBL_EAM_ERROR_CODE, TBL_SYS_DICTIONARY, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC_D>((a, b, c, d, e, f, g, p) => new object[] { JoinType.Inner, a.CWC_ID == b.CID, JoinType.Left, a.CERROR_ID == c.CID,
                    JoinType.Left, a.CSTATUS == d.CDIC_CODE, JoinType.Left, a.CAPPLY_MAN == e.CUSER_NAME, JoinType.Left, a.CASSIGNMENT_MAN == f.CUSER_NAME,JoinType.Left,a.CREPAIR_MAN==g.CUSER_NAME, JoinType.Left, b.CPARENT == p.CID })
                       .Where((a, b, c, d, e, f, g) => (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "") + SqlFunc.IsNull(c.CERROR_NAME, "")).Contains(condition) && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED < endTime && (a.CSTATUS == "EAM_REPAIR_STATUS_COMPLETE")
                       && SqlFunc.IsNull(a.CAUDIT_DEPARTMNT, "").Contains("工艺"))
                       .OrderBy((a, b, c, d, e, f, g) => a.CDATETIME_CREATED, OrderByType.Desc)
                       .Select((a, b, c, d, e, f, g, p) => new TBL_EAM_REPAIR
                       {
                           CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                           CWC_NO = b.CWC_NO,
                           CWC_NAME = p.CWC_NAME + "--" + b.CWC_NAME,
                           CERROR_CODE = c.CERROR_CODE,
                           CERROR_NAME = c.CERROR_NAME,
                           CSTATUS_NAME = d.CDIC_NAME,
                           CAPPLY_MAN_NAME = e.CDISPLAY_NAME,
                           CASSIGNMENT_MAN_NAME = f.CDISPLAY_NAME,
                           CREPAIR_MAN_NAME = g.CDISPLAY_NAME
                       }).ToPageListAsync(pageIndex, pageSize, totalCount);

                    var repairIds = datas.Select(x => x.CID).ToList();
                    var images = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_IMG>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                    var materials = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MATERIAL>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                    //指派用户
                    var users = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MAN>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                    var childrenIds = datas.Select(x => x.CWC_CHILDREN).ToList();
                    var childrenList = await DBProvider.MainDB.Queryable<TBL_BD_WC_D>().Where(x => childrenIds.Contains(x.CID)).ToListAsync();

                    foreach (var item in datas)
                    {
                        var Imgs = images.Where(x => x.CREPAIR_ID == item.CID).ToList();
                        if (Imgs.Count > 0)
                        {
                            item.ImageList = Imgs;
                        }
                        var Materials = materials.Where(x => x.CREPAIR_ID == item.CID).ToList();
                        if (Materials.Count > 0)
                        {
                            item.MaterialList = Materials;
                        }
                        //指派用户
                        var repairusers = users.Where(x => x.CREPAIR_ID == item.CID).ToList();
                        if (repairusers.Count > 0)
                        {
                            item.CREPAIR_MAN_PRE_LIST = repairusers.Select(x => new TBL_EAM_REPAIR.REPAIR_USER { CODE = x.CREPAIR_MAN_CODE_PRE, NAME = x.CREPAIR_MAN_NAME_PRE }).ToList();
                        }
                        var childrenModel = childrenList.Where(x => x.CID == item.CWC_CHILDREN).FirstOrDefault();
                        if (childrenModel != null)
                        {
                            item.CWC_Children = childrenModel;
                        }
                    }

                    rst.Datas = datas;
                    rst.Success = true;
                    rst.TotalRows = totalCount;
                }
                else if (SCcount == 0 && PZcount > 0)
                {
                    var datas = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR, TBL_BD_WC_D, TBL_EAM_ERROR_CODE, TBL_SYS_DICTIONARY, TBL_SYS_USER, TBL_SYS_USER, TBL_SYS_USER, TBL_BD_WC_D>((a, b, c, d, e, f, g, p) => new object[] { JoinType.Inner, a.CWC_ID == b.CID, JoinType.Left, a.CERROR_ID == c.CID,
                    JoinType.Left, a.CSTATUS == d.CDIC_CODE, JoinType.Left, a.CAPPLY_MAN == e.CUSER_NAME, JoinType.Left, a.CASSIGNMENT_MAN == f.CUSER_NAME,JoinType.Left,a.CREPAIR_MAN==g.CUSER_NAME, JoinType.Left, b.CPARENT == p.CID })
                          .Where((a, b, c, d, e, f, g) => (SqlFunc.IsNull(b.CWC_NO, "") + SqlFunc.IsNull(b.CWC_NAME, "") + SqlFunc.IsNull(c.CERROR_NAME, "")).Contains(condition) && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED < endTime && (a.CSTATUS == "EAM_REPAIR_STATUS_COMPLETE")
                          && SqlFunc.IsNull(a.CAUDIT_DEPARTMNT, "").Contains("品质"))
                          .OrderBy((a, b, c, d, e, f, g) => a.CDATETIME_CREATED, OrderByType.Desc)
                          .Select((a, b, c, d, e, f, g, p) => new TBL_EAM_REPAIR
                          {
                              CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                              CWC_NO = b.CWC_NO,
                              CWC_NAME = p.CWC_NAME + "--" + b.CWC_NAME,
                              CERROR_CODE = c.CERROR_CODE,
                              CERROR_NAME = c.CERROR_NAME,
                              CSTATUS_NAME = d.CDIC_NAME,
                              CAPPLY_MAN_NAME = e.CDISPLAY_NAME,
                              CASSIGNMENT_MAN_NAME = f.CDISPLAY_NAME,
                              CREPAIR_MAN_NAME = g.CDISPLAY_NAME
                          }).ToPageListAsync(pageIndex, pageSize, totalCount);

                    var repairIds = datas.Select(x => x.CID).ToList();
                    var images = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_IMG>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                    var materials = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MATERIAL>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                    //指派用户
                    var users = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MAN>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                    var childrenIds = datas.Select(x => x.CWC_CHILDREN).ToList();
                    var childrenList = await DBProvider.MainDB.Queryable<TBL_BD_WC_D>().Where(x => childrenIds.Contains(x.CID)).ToListAsync();

                    foreach (var item in datas)
                    {
                        var Imgs = images.Where(x => x.CREPAIR_ID == item.CID).ToList();
                        if (Imgs.Count > 0)
                        {
                            item.ImageList = Imgs;
                        }
                        var Materials = materials.Where(x => x.CREPAIR_ID == item.CID).ToList();
                        if (Materials.Count > 0)
                        {
                            item.MaterialList = Materials;
                        }
                        //指派用户
                        var repairusers = users.Where(x => x.CREPAIR_ID == item.CID).ToList();
                        if (repairusers.Count > 0)
                        {
                            item.CREPAIR_MAN_PRE_LIST = repairusers.Select(x => new TBL_EAM_REPAIR.REPAIR_USER { CODE = x.CREPAIR_MAN_CODE_PRE, NAME = x.CREPAIR_MAN_NAME_PRE }).ToList();
                        }
                        var childrenModel = childrenList.Where(x => x.CID == item.CWC_CHILDREN).FirstOrDefault();
                        if (childrenModel != null)
                        {
                            item.CWC_Children = childrenModel;
                        }
                    }

                    rst.Datas = datas;
                    rst.Success = true;
                    rst.TotalRows = totalCount;
                }



            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        //提交故障关闭数据<App审核>
        [HttpPost]
        public async Task<FunctionResult> UpdateRepairClose(TBL_EAM_REPAIR model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var repair = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR>().Where(x => x.CID == model.CID).FirstAsync();
                if (repair == null)
                {
                    rst.Success = false;
                    rst.Content = "找不到提交的报修单数据！";
                    return rst;
                }

                if (model.CCONFIRM_RESULT == 1)
                {
                    repair.CSTATUS = "EAM_REPAIR_STATUS_CLOSE";
                    repair.CSCORE = model.CSCORE;                    
                    repair.CAUDIT_STATUS = "已审核";
                }
                else
                {
                    // 重新设置为维修状态
                    repair.CSTATUS = "EAM_REPAIR_STATUS_REPAIR"; 
                }

                repair.CCLOSE_DATE = DateTime.Now;
                repair.CCLOSE_MAN = model.CCLOSE_MAN;
                repair.CREMARK_CLOSE = string.IsNullOrEmpty(model.CREMARK_CLOSE) ? "" : model.CREMARK_CLOSE;
                repair.CCONFIRM_RESULT = model.CCONFIRM_RESULT;


                var result = await DBProvider.MainDB.Updateable<TBL_EAM_REPAIR>(repair).ExecuteCommandAsync();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新数据失败！";
                    return rst;
                }

                rst.Success = true;
                rst.Content = "更新数据成功！";
                //推送消息给到设备报修人员
                var para = await DBProvider.MainDB.Queryable<TBL_SYS_PARAM>().FirstAsync(x => x.CPARAM_CODE == "REPAIR_MAN_PUSH");
                if (para != null && para.CPARAM_VALUE == "Y")
                {
                    //推送消息给到设备维修人员
                    //var users = await DBProvider.MainDB.Queryable<TBL_SYS_USER, TBL_MSG_USER>((a, b) => new object[] { JoinType.Inner, a.CID == b.CUSER_ID })
                    //.Where((a, b) => a.CUSER_NAME == repair.CREPAIR_MAN && a.CUSER_NAME == repair.CASSIGNMENT_MAN)
                    //.Select((a, b) => new TBL_MSG_USER { CID = SqlFunc.GetSelfAndAutoFill(b.CID) }).ToListAsync();
                    //if (users.Count > 0)
                    //{
                    //    Push_Message pm = new Push_Message();
                    //    pm.users = new List<TBL_MSG_USER>();
                    //    pm.users.AddRange(users);
                    //    pm.title = "维修关闭消息推送";
                    //    pm.content = "维修单" + repair.CREPAIR_CODE + "已关闭！" + $"\n设备：({repair.CWC_NO}){repair.CWC_NAME}\n异常：{repair.CERROR_NAME}\n评分：{model.CSCORE}分\n评价：{model.CREMARK}";
                    //    var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/msg/MsgEvent/PushMessage", pm).ConfigureAwait(false);
                    //}

                    var users = await DBProvider.MainDB.Queryable<TBL_SYS_USER, TBL_MSG_USER>((a, b) => new object[] { JoinType.Inner, a.CDISPLAY_NAME == b.CUSER_NAME })
                       .Where((a, b) => a.CUSER_NAME == repair.CAPPLY_MAN)
                       .Select((a, b) => new TBL_MSG_USER { CID = SqlFunc.GetSelfAndAutoFill(b.CID) }).ToListAsync();

                    //获取要推送的群组用户
                    var usersModel = DBProvider.MainDB.Queryable<TBL_MSG_GROUP_USER, TBL_MSG_USER>((a, b) => new object[] {
                    JoinType.Inner, a.CUSER_ID==b.CID })
                            .Where((a, b) => a.CGROUP_ID == 207053137567815)
                            .Select((a, b) => new TBL_MSG_USER
                            {
                                CACCOUNT = b.CACCOUNT
                            }).ToList();

                    List<TBL_MSG_USER> Listmsg = new List<TBL_MSG_USER>();

                    foreach (var item in usersModel)
                    {
                        TBL_MSG_USER msgModel = new TBL_MSG_USER();
                        msgModel.CACCOUNT = item.CACCOUNT;
                        Listmsg.Add(msgModel);
                    }
                    users = Listmsg;

                    if (users.Count > 0)
                    {
                        Push_Message pm = new Push_Message();
                        pm.users = new List<TBL_MSG_USER>();
                        pm.users.AddRange(users);
                        pm.title = "维修关闭消息推送 维修单号：(" + repair.CREPAIR_CODE_JOIN + ")";
                        pm.content = "维修单" + repair.CREPAIR_CODE + "已关闭！" + $"\n设备：({repair.CWC_NO}){repair.CWC_NAME}\n异常：{repair.CERROR_NAME}\n评分：{model.CSCORE}分\n评价：{model.CREMARK}";


                        var rst1 = await PostApiDataAsync<FunctionResult>($@"http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair", pm);//调用推送接口
                        if (rst1 != null && rst1.Success == false)
                        {
                            rst.Success = false;
                            rst.Content = "推送指派消息失败！";
                            return rst;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        //提交故障关闭数据<Web审核通过>
        [HttpPost]
        public async Task<FunctionResult> UpdateRepairClose_Web(List<TBL_EAM_REPAIR> Listmodel)
        {
            FunctionResult rst = new FunctionResult();

            List<TBL_EAM_REPAIR> ListRepair = new List<TBL_EAM_REPAIR>();
            try
            {

                foreach (var item in Listmodel)
                {
                    TBL_EAM_REPAIR model = new TBL_EAM_REPAIR();

                    var repair = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR>().Where(x => x.CID == item.CID).FirstAsync();
                    if (repair == null)
                    {
                        rst.Success = false;
                        rst.Content = "找不到提交的报修单数据！";
                        return rst;
                    }
                    repair.CSTATUS = "EAM_REPAIR_STATUS_CLOSE";
                    repair.CSCORE = model.CSCORE;
                    repair.CREMARK = model.CREMARK;
                    repair.CREPAIR_DESC = model.CREPAIR_DESC;
                    repair.CCAUSE = model.CCAUSE;
                    repair.CCLOSE_DATE = DateTime.Now;
                    repair.CCLOSE_MAN = CurrentUserName;
                    repair.CAUDIT_USERNAME = CurrentUserName;
                    repair.CAUDIT_STATUS = "已审核";

                    ListRepair.Add(repair);


                }

                var result = await DBProvider.MainDB.Updateable<TBL_EAM_REPAIR>(ListRepair).ExecuteCommandAsync();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "审核成功！";
                    return rst;
                }

                rst.Success = true;
                rst.Content = "更新数据成功！";
                //推送消息给到设备报修人员
                var para = await DBProvider.MainDB.Queryable<TBL_SYS_PARAM>().FirstAsync(x => x.CPARAM_CODE == "REPAIR_MAN_PUSH");
                if (para != null && para.CPARAM_VALUE == "Y")
                {

                    foreach (var item in ListRepair)
                    {
                        //推送消息给到设备维修人员
                        //var users = await DBProvider.MainDB.Queryable<TBL_SYS_USER, TBL_MSG_USER>((a, b) => new object[] { JoinType.Inner, a.CID == b.CUSER_ID })
                        //.Where((a, b) => a.CUSER_NAME == item.CREPAIR_MAN && a.CUSER_NAME == item.CASSIGNMENT_MAN)
                        //.Select((a, b) => new TBL_MSG_USER { CID = SqlFunc.GetSelfAndAutoFill(b.CID) }).ToListAsync();
                        //if (users.Count > 0)
                        //{
                        //    Push_Message pm = new Push_Message();
                        //    pm.users = new List<TBL_MSG_USER>();
                        //    pm.users.AddRange(users);
                        //    pm.title = "维修关闭消息推送";
                        //    pm.content = "维修单" + item.CREPAIR_CODE + "已关闭！" + $"\n设备：({item.CWC_NO}){item.CWC_NAME}\n异常：{item.CERROR_NAME}\n评分：{item.CSCORE}分\n评价：{item.CREMARK}";
                        //    var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/msg/MsgEvent/PushMessage", pm).ConfigureAwait(false);
                        //}

                        //获取要推送的群组用户
                        var usersModel = DBProvider.MainDB.Queryable<TBL_MSG_GROUP_USER, TBL_MSG_USER>((a, b) => new object[] {
                    JoinType.Inner, a.CUSER_ID==b.CID })
                                .Where((a, b) => a.CGROUP_ID == 207053137567815)
                                .Select((a, b) => new TBL_MSG_USER
                                {
                                    CACCOUNT = b.CACCOUNT
                                }).ToList();

                        List<TBL_MSG_USER> Listmsg = new List<TBL_MSG_USER>();

                        foreach (var item2 in usersModel)
                        {
                            TBL_MSG_USER msgModel = new TBL_MSG_USER();
                            msgModel.CACCOUNT = item2.CACCOUNT;
                            Listmsg.Add(msgModel);
                        }
                        var users = Listmsg;

                        if (users.Count > 0)
                        {
                            Push_Message pm = new Push_Message();
                            pm.users = new List<TBL_MSG_USER>();
                            pm.users.AddRange(users);
                            pm.title = "维修关闭消息推送(" + item.CREPAIR_CODE_JOIN + ")";
                            pm.content = "维修单" + item.CREPAIR_CODE + "已关闭！" + $"\n设备：({item.CWC_NO}){item.CWC_NAME}\n异常：{item.CERROR_NAME}\n评分：{item.CSCORE}分\n评价：{item.CREMARK}";

                            var rst1 = await PostApiDataAsync<FunctionResult>($@"http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair", pm);//调用推送接口
                            if (rst1 != null && rst1.Success == false)
                            {
                                rst.Success = false;
                                rst.Content = "推送指派消息失败！";
                                return rst;
                            }
                        }

                    }

                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }


        //提交故障关闭数据<Web驳回>
        [HttpPost]
        public async Task<FunctionResult> UpdateRepairReject_Web(List<TBL_EAM_REPAIR> Listmodel)
        {
            FunctionResult rst = new FunctionResult();

            List<TBL_EAM_REPAIR> ListRepair = new List<TBL_EAM_REPAIR>();
            try
            {
                foreach (var item in Listmodel)
                {
                    TBL_EAM_REPAIR model = new TBL_EAM_REPAIR();

                    var repair = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR>().Where(x => x.CID == item.CID).FirstAsync();
                    if (repair == null)
                    {
                        rst.Success = false;
                        rst.Content = "找不到提交的报修单数据！";
                        return rst;
                    }
                    repair.CSTATUS = "EAM_REPAIR_STATUS_ASSIGNMENT";
                    repair.CSCORE = model.CSCORE;
                    repair.CREMARK = model.CREMARK;
                    repair.CREPAIR_DESC = model.CREPAIR_DESC;
                    repair.CCAUSE = model.CCAUSE;
                    repair.CCLOSE_DATE = DateTime.Now;
                    repair.CCLOSE_MAN = CurrentUserName;
                    repair.CAUDIT_USERNAME = item.CAUDIT_USERNAME;
                    repair.CAUDIT_STATUS = "驳回";

                    ListRepair.Add(repair);


                }

                var result = await DBProvider.MainDB.Updateable<TBL_EAM_REPAIR>(ListRepair).ExecuteCommandAsync();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "审核成功！";
                    return rst;
                }

                rst.Success = true;
                rst.Content = "更新数据成功！";
                //推送消息给到设备报修人员
                var para = await DBProvider.MainDB.Queryable<TBL_SYS_PARAM>().FirstAsync(x => x.CPARAM_CODE == "REPAIR_MAN_PUSH");
                if (para != null && para.CPARAM_VALUE == "Y")
                {

                    foreach (var item in ListRepair)
                    {
                        //推送消息给到设备维修人员
                        //var users = await DBProvider.MainDB.Queryable<TBL_SYS_USER, TBL_MSG_USER>((a, b) => new object[] { JoinType.Inner, a.CID == b.CUSER_ID })
                        //.Where((a, b) => a.CUSER_NAME == item.CREPAIR_MAN && a.CUSER_NAME == item.CASSIGNMENT_MAN)
                        //.Select((a, b) => new TBL_MSG_USER { CID = SqlFunc.GetSelfAndAutoFill(b.CID) }).ToListAsync();
                        //if (users.Count > 0)
                        //{
                        //    Push_Message pm = new Push_Message();
                        //    pm.users = new List<TBL_MSG_USER>();
                        //    pm.users.AddRange(users);
                        //    pm.title = "维修关闭消息推送";
                        //    pm.content = "维修单" + item.CREPAIR_CODE + "已关闭！" + $"\n设备：({item.CWC_NO}){item.CWC_NAME}\n异常：{item.CERROR_NAME}\n评分：{item.CSCORE}分\n评价：{item.CREMARK}";
                        //    var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/msg/MsgEvent/PushMessage", pm).ConfigureAwait(false);
                        //}

                        //获取要推送的群组用户
                        var usersModel = DBProvider.MainDB.Queryable<TBL_MSG_GROUP_USER, TBL_MSG_USER>((a, b) => new object[] {
                    JoinType.Inner, a.CUSER_ID==b.CID })
                                .Where((a, b) => a.CGROUP_ID == 207053137567815)
                                .Select((a, b) => new TBL_MSG_USER
                                {
                                    CACCOUNT = b.CACCOUNT
                                }).ToList();

                        List<TBL_MSG_USER> Listmsg = new List<TBL_MSG_USER>();

                        foreach (var item2 in usersModel)
                        {
                            TBL_MSG_USER msgModel = new TBL_MSG_USER();
                            msgModel.CACCOUNT = item2.CACCOUNT;
                            Listmsg.Add(msgModel);
                        }
                        var users = Listmsg;

                        if (users.Count > 0)
                        {
                            Push_Message pm = new Push_Message();
                            pm.users = new List<TBL_MSG_USER>();
                            pm.users.AddRange(users);
                            pm.title = "维修驳回(" + item.CREPAIR_CODE_JOIN + ")";
                            pm.content = "维修单" + item.CREPAIR_CODE + "已被驳回！" + $"\n设备：({item.CWC_NO}){item.CWC_NAME}\n异常：{item.CERROR_NAME}" + $"驳回原因：{item.CREMARK}";


                            var rst1 = await PostApiDataAsync<FunctionResult>($@"http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair", pm);//调用推送接口
                            if (rst1 != null && rst1.Success == false)
                            {
                                rst.Success = false;
                                rst.Content = "推送指派消息失败！";
                                return rst;
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }





        /// <summary>
        /// 查询所有车间
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> Get_WC_Info()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.
                    GetDataTableAsync($@"  SELECT a.CID CSTATION_ID,a.CWC_NO CSTATION_NO,a.CWC_NAME CSTATION_NAME FROM dbo.TBL_BD_WC a INNER JOIN dbo.TBL_SYS_DICTIONARY b ON a.CWC_TYPE=b.CID
                                           WHERE b.CDIC_CODE='WORKSHOP' OR b.CDIC_CODE='GGQY' OR a.CWC_NAME LIKE '%实验室%'   ORDER BY a.CID");
                rst.Success = true;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }




        /// <summary>
        /// 维修统计总数报表
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<FunctionResult> GetRepairCount(string startTime,string endTime)
        {
            FunctionResult rst = new FunctionResult();
            try
            {


                var p1 = new SugarParameter("@startTime", startTime);
                var p2 = new SugarParameter("@endTime", endTime);

                var datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_GetRepairCount", p1, p2);
                rst.Datas = datas;
                rst.Success = true;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 维修按日统计报表
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="CSTATION_NAME"></param>
        /// <returns></returns>
        public async Task<FunctionResult> GetRepairDetails_Day(string startTime, string endTime,string CSTATION_NAME)
        {
            FunctionResult rst = new FunctionResult();
            try
            {


                var p1 = new SugarParameter("@startTime", startTime);
                var p2 = new SugarParameter("@endTime", endTime);
                var p3 = new SugarParameter("@CSTATION_NAME", CSTATION_NAME);

                var datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_GetRepairDetails_Day", p1, p2,p3);
                rst.Datas = datas;
                rst.Success = true;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 维修按月统计报表
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="CSTATION_NAME"></param>
        /// <returns></returns>
        public async Task<FunctionResult> GetRepairDetails_Month(string startTime, string endTime,string CSTATION_NAME)
        {
            FunctionResult rst = new FunctionResult();
            try
            {


                var p1 = new SugarParameter("@startTime", startTime);
                var p2 = new SugarParameter("@endTime", endTime);
                var p3 = new SugarParameter("@CSTATION_NAME", CSTATION_NAME);

                var datas = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_GetRepairDetails_Month", p1, p2,p3);
                rst.Datas = datas;
                rst.Success = true;

            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 根据CID获取故障率详情
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> GetRepairDetailsByIds(long[] ids)
        {
            FunctionResult rst = new FunctionResult();
            try
            {               
                if (ids.Count()<=0)
                {
                    rst.Success = true;
                    return rst;
                }
                var datas = await DBProvider.MainDB.Queryable<
                    TBL_EAM_REPAIR, 
                    TBL_BD_WC_D, 
                    TBL_EAM_ERROR_CODE, 
                    TBL_SYS_DICTIONARY, 
                    TBL_SYS_USER, 
                    TBL_SYS_USER, 
                    TBL_SYS_USER, 
                    TBL_SYS_USER, 
                    TBL_BD_WC_D
                    >((a, b, c, d, e, f, g, h, p) => new object[] 
                    { 
                        JoinType.Left, a.CWC_ID == b.CID, 
                        JoinType.Left, a.CERROR_ID == c.CID,
                        JoinType.Left, a.CSTATUS == d.CDIC_CODE, 
                        JoinType.Left, a.CAPPLY_MAN == e.CUSER_NAME, 
                        JoinType.Left, a.CASSIGNMENT_MAN == f.CUSER_NAME, 
                        JoinType.Left, a.CREPAIR_MAN == g.CUSER_NAME, 
                        JoinType.Left, a.CCLOSE_MAN == h.CUSER_NAME, 
                        JoinType.Left, b.CPARENT == p.CID 
                    })
                   .Where((a, b, c, d, e, f, g, h) => ids.Contains(a.CID))              
                   .OrderBy((a, b, c, d, e, f, g, h) => a.CAPPLY_DATE, OrderByType.Desc)
                   .Select((a, b, c, d, e, f, g, h, p) => new TBL_EAM_REPAIR
                   {
                       CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                       CAPPLY_MAN_NAME = SqlFunc.IsNull(e.CDISPLAY_NAME, a.CAPPLY_MAN),
                       CSTATUS_NAME = SqlFunc.IIF((a.CSTATUS == "EAM_REPAIR_STATUS_NEW" || a.CSTATUS == "EAM_REPAIR_STATUS_ASSIGNMENT") && a.CWAIT_MATERIAL_DATE != null, "待料中", d.CDIC_NAME),
                       CASSIGNMENT_MAN_NAME = SqlFunc.IsNull(f.CDISPLAY_NAME, a.CASSIGNMENT_MAN),
                       CREPAIR_MAN_NAME = SqlFunc.IsNull(g.CDISPLAY_NAME, a.CREPAIR_MAN),
                       CCLOSE_MAN_NAME = SqlFunc.IsNull(h.CDISPLAY_NAME, a.CCLOSE_MAN),
                       CWC_NAME = b.CWC_NAME,
                       CWC_NO = b.CWC_NO,
                       CERROR_CODE = c.CERROR_CODE,
                       CERROR_NAME = c.CERROR_NAME,
                       //CSTATION_NAME = a.CSTATION_NAME
                   }).ToListAsync();

                var repairIds = datas.Select(x => x.CID).ToList();
                var images = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_IMG>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();  //&& x.CTYPE == 1
                var materials = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MATERIAL>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                //指派用户
                var users = await DBProvider.MainDB.Queryable<TBL_EAM_REPAIR_MAN>().Where(x => repairIds.Contains(x.CREPAIR_ID)).ToListAsync();
                var childrenIds = datas.Select(x => x.CWC_CHILDREN).ToList();
                var childrenList = await DBProvider.MainDB.Queryable<TBL_BD_WC_D>().Where(x => childrenIds.Contains(x.CID)).ToListAsync();

                foreach (var item in datas)
                {
                    var Imgs = images.Where(x => x.CREPAIR_ID == item.CID).ToList();
                    if (Imgs.Count > 0)
                    {
                        item.ImageList = Imgs;
                    }
                    var Materials = materials.Where(x => x.CREPAIR_ID == item.CID).ToList();
                    if (Materials.Count > 0)
                    {
                        item.MaterialList = Materials;
                    }
                    //指派用户
                    var repairusers = users.Where(x => x.CREPAIR_ID == item.CID).ToList();
                    if (repairusers.Count > 0)
                    {
                        item.CREPAIR_MAN_PRE_LIST = repairusers.Select(x => new TBL_EAM_REPAIR.REPAIR_USER { CODE = x.CREPAIR_MAN_CODE_PRE, NAME = x.CREPAIR_MAN_NAME_PRE }).ToList();
                    }
                    var childrenModel = childrenList.Where(x => x.CID == item.CWC_CHILDREN).FirstOrDefault();
                    if (childrenModel != null)
                    {
                        item.CWC_Children = childrenModel;
                    }
                }
                rst.Datas = datas;
                rst.TotalRows = datas.Count();
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }


        /// <summary>
        /// 自动生成药水化验失败异常数据
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AutoGenAssayFailedAbnormalData()
        {
            var rst = new FunctionResult();
            var today = DateTime.Now.Date;

            var lstNewFailedData = await DBProvider.MainDB.Queryable<VW_QM_ASSAY_ITEM>()
                        .Where(p =>
                            SqlFunc.Subqueryable<TBL_ABNORMAL_DATA>()
                                .Where(sub => sub.CASSAY_ITEM_ID == p.CID)
                                .NotAny()
                            && p.CRESULT == 0
                            && p.CASSAY_TIME >= today
                        )
                        .ToListAsync();

            var lstAbnormalData = lstNewFailedData
                .Select(p => new TBL_ABNORMAL_DATA
                {
                    CID = YitIdHelper.NextId(),
                    CABNORMAL_TYPE = 1,
                    CABNORMAL_DESC = $"化验缸:{p.CMEDICINE_TANK_NAME},化验项： {p.CTEMPLATE_ITEM_NAME},化验值： {p.CINPUT_VALUE},工艺范围：{p.CSTANDARD_MIN_VALUE}-{p.CSTANDARD_MAX_VALUE},化验结果异常",
                    CASSAY_ITEM_ID = p.CID,
                    CHANDLE_STATE = 0,
                }).ToList();

            if (lstAbnormalData.Any())
            {
                await DBProvider.MainDB.Insertable(lstAbnormalData).ExecuteCommandAsync();
            }

            return rst;            
        }


        public class Push_Message
        {
            public List<TBL_MSG_USER> users { get; set; }
            public string content { get; set; }
            public string title { get; set; }
        }


        public class TBL_MSG_GROUP_USER
        {
            /// <summary>
            /// 用户ID
            /// </summary>
            public long CUSER_ID { get; set; }
            /// <summary>
            /// 群组ID
            /// </summary>
            public long CGROUP_ID { get; set; }
        }


    }
}
