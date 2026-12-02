using CI.Base.Core;
using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using CI.Server.Plugins.ProjectManager;
using CI.Server.Plugins.UD.JYDZ.Models;
using Jint.Parser;
using MathNet.Numerics.Distributions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NetTaste;
using Spire.Doc.Documents;
using SqlSugar;
using SqlSugar.DbConvert;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Yitter.IdGenerator;
using static CI.Server.Plugins.UD.JYDZ.Controllers.RepairController;


namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    /// <summary>
    /// 报表  时间：2024-8-8 10:22:38
    /// </summary>
    [Route("api/jydz/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class ReportController : BaseRepository<TBL_BD_FQCReport>
    {

        public ReportController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// FQC检板生产日报表查询
        /// </summary>
        /// <param name="condition">查询关键字</param>
        /// <param name="cmo_lot">LOT卡号</param>
        /// <param name="cequipment_model_name">产品型号</param>
        /// <param name="cdevice_no">设备编号</param>
        /// <param name="cshift_no">班次编号</param>
        /// <param name="user_no">班次编号</param>
        /// <param name="startTime">检板日期开始时间</param>
        /// <param name="endTime">检板日期结束时间</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllDatas(string condition, string cmo_lot, string cequipment_model_name, string cdevice_no, string cshift_no, int? user_no, DateTime? startTime, DateTime? endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;

                var datas = await DBProvider.MainDB.Queryable<TBL_BD_FQCReport>()
                    .Where(x => (SqlFunc.IsNull(x.CDEVICE_NO, "") + SqlFunc.IsNull(x.CDEVICE_NAME, "") + SqlFunc.IsNull(x.CMO_LOT, "") + SqlFunc.IsNull(x.CDEVICE_NO, "") + SqlFunc.IsNull(x.CEQUIPMENT_MODEL_NAME, "") + SqlFunc.IsNull(x.CSHIFT_NO, "")).Contains(condition))
                    .WhereIF(!string.IsNullOrWhiteSpace(cmo_lot), x => x.CMO_LOT == cmo_lot)
                    .WhereIF(!string.IsNullOrWhiteSpace(cequipment_model_name), x => x.CEQUIPMENT_MODEL_NAME == cequipment_model_name)
                    .WhereIF(!string.IsNullOrWhiteSpace(cdevice_no), x => x.CDEVICE_NO == cdevice_no)
                    .WhereIF(!string.IsNullOrWhiteSpace(cshift_no), x => x.CSHIFT_NO == cshift_no)
                    .WhereIF(user_no != null, x => x.USER_NO == user_no)
                    .WhereIF(startTime != null, x => x.FQC_TIME >= startTime)
                    .WhereIF(endTime != null, x => x.FQC_TIME <= endTime)
                    .OrderBy(x => x.FQC_TIME)
                    .OrderBy(x => x.CDATETIME_CREATED, OrderByType.Desc)
                    .ToOffsetPageAsync(pageIndex, pageSize, totalCount);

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
        /// 批量新增FQC检板生产日报表
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<dynamic> AddFQCReportItem(List<TBL_BD_FQCReport> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list.Count <= 0)
                {
                    rst.Content = "保存失败！未上传任何数据。";
                    rst.Success = false;
                    return rst;
                }

                var groupbyList = list
                   .GroupBy(x => new { x.CDEVICE_NO, x.CDEVICE_NAME, x.CSHIFT_NO, x.USER_NO, FQC_TIME = x.FQC_TIME.ToString("yyyy-MM-dd") })
                   .Select(x => new TBL_BD_FQCReport
                   {
                       CDEVICE_NO = x.Key.CDEVICE_NO,  //设备编号
                       CDEVICE_NAME = x.Key.CDEVICE_NAME, //设备名称
                       CSHIFT_NO = x.Key.CSHIFT_NO,  //班次编号
                       USER_NO = x.Key.USER_NO, //编号(用户提交编号)
                       FQC_TIME = Convert.ToDateTime(x.Key.FQC_TIME)
                   })
                   .ToList();

                foreach (var item in groupbyList.ToList())
                {
                    //同一天，同一设备，同一班次 不允许第二次提交
                    DateTime startTime = item.FQC_TIME.Date;
                    DateTime endTime = item.FQC_TIME.Date.AddDays(1);

                    var info = DBProvider.MainDB.Queryable<TBL_BD_FQCReport>().Where(x => x.CDEVICE_NO == item.CDEVICE_NO && x.CDEVICE_NAME == item.CDEVICE_NAME && x.CSHIFT_NO == item.CSHIFT_NO && x.USER_NO == item.USER_NO && (x.FQC_TIME >= startTime && x.FQC_TIME < endTime)).ToList();

                    if (info.Count > 0)
                    {
                        rst.Content = "保存失败！设备同一天同一班次不允许第二次提交。";
                        rst.Success = false;
                        return rst;
                    }
                }

                List<TBL_BD_FQCReport> datas = new List<TBL_BD_FQCReport>();

                foreach (var item in list)
                {
                    TBL_BD_FQCReport model = new TBL_BD_FQCReport();

                    model = item;
                    model.CID = YitIdHelper.NextId();
                    model.CUSER_CREATED = CurrentUserName;

                    datas.Add(model);
                }

                int fly = DBProvider.MainDB.Insertable<TBL_BD_FQCReport>(datas).ExecuteCommand();
                if (fly < 1)
                {
                    rst.Content = "保存失败！";
                    rst.Success = false;
                    return rst;
                }

                //同一批次 FQC SET 直通率<80 %，或同一缺陷不良率 > 10 % 时
                List<Push_Message> msgList = new List<Push_Message>();
                foreach (var item in datas)
                {
                    if (item.CTEMP_SUM.HasValue
                        && item.CTEMP_SUM.Value>0
                        )
                    {
                        var okRate = 100;
                        if (item.CKANBAN_OK.HasValue)
                        {
                            okRate = item.CKANBAN_OK.Value * 100 / item.CTEMP_SUM.Value;
                        }
                        var strList = new List<string>();

                        var sameNgRate = 10;
                        if (item.CPANELA_CLAYER.HasValue && (item.CPANELA_CLAYER.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("板材分层");
                        }
                        if (item.CPANELA_WHITE.HasValue && (item.CPANELA_WHITE.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("板材白点");
                        }
                        if (item.DRILL_NOCOPPERHOLE_HAVECOPPER.HasValue && (item.DRILL_NOCOPPERHOLE_HAVECOPPER.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("无铜孔有铜");
                        }
                        if (item.DRILL_COPPERSLAG.HasValue && (item.DRILL_COPPERSLAG.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("铜渣/塞孔");
                        }
                        if (item.DRILL_LEAK.HasValue && (item.DRILL_LEAK.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("漏钻孔");
                        }
                        if (item.LINE_GAP.HasValue && (item.LINE_GAP.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("线路缺口");
                        }
                        if (item.LINE_CCOPPER_SQ.HasValue && (item.LINE_CCOPPER_SQ.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("残铜");
                        }
                        if (item.LINE_YOUNG.HasValue && (item.LINE_YOUNG.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("线幼");
                        }
                        if (item.LINE_DRILL_DEV.HasValue && (item.LINE_DRILL_DEV.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("偏孔");
                        }
                        if (item.GOLD_SHOWCOPPER.HasValue && (item.GOLD_SHOWCOPPER.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("金面露铜");
                        }
                        if (item.GOLD_OXIDIZE.HasValue && (item.GOLD_OXIDIZE.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("金面氧化");
                        }
                        if (item.GOLD_BLANCH.HasValue && (item.GOLD_BLANCH.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("金面发白");
                        }
                        if (item.GOLD_ROUGH.HasValue && (item.GOLD_ROUGH.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("金面粗糙");
                        }
                        if (item.PI_BUBBLE.HasValue && (item.PI_BUBBLE.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("油墨起泡");
                        }
                        if (item.PI_BOTTOMOXIDIZE.HasValue && (item.PI_BOTTOMOXIDIZE.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("油墨底氧化");
                        }
                        if (item.PI_FALLINGBRIDGE.HasValue && (item.PI_FALLINGBRIDGE.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("油墨掉桥");
                        }
                        if (item.PI_PB_EXPOSEDCOPPER.HasValue && (item.PI_PB_EXPOSEDCOPPER.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("印板擦花露铜");
                        }
                        if (item.PI_DEV.HasValue && (item.PI_DEV.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("油墨偏位");
                        }
                        if (item.PI_DRILL_BLEEDING.HasValue && (item.PI_DRILL_BLEEDING.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("过孔冒油");
                        }
                        if (item.PI_ENTERDRILL.HasValue && (item.PI_ENTERDRILL.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("油墨入孔");
                        }
                        if (item.PI_FL_WIPEFLOWER.HasValue && (item.PI_FL_WIPEFLOWER.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("菲林擦花");
                        }
                        if (item.PI_SUNDRIES.HasValue && (item.PI_SUNDRIES.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("油墨杂物");
                        }
                        if (item.PI_QTY.HasValue && (item.PI_QTY.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("阻焊:下油不良");
                        }
                        if (item.PI_DEVELOP_NOTCLEAN.HasValue && (item.PI_DEVELOP_NOTCLEAN.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("显影不净");
                        }
                        if (item.PI_BGA_QTY.HasValue && (item.PI_BGA_QTY.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("BGA不良");
                        }
                        if (item.PI_EXPOSURE_QTY.HasValue && (item.PI_EXPOSURE_QTY.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("爆光不良");
                        }
                        if (item.CHAR_WIPEFLOWER.HasValue && (item.CHAR_WIPEFLOWER.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("字符擦花");
                        }
                        if (item.CHAR_DEV.HasValue && (item.CHAR_DEV.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("字符偏位");
                        }
                        if (item.CHAR_BLURRING.HasValue && (item.CHAR_BLURRING.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("字符不清");
                        }
                        if (item.CHAR_OVERPRINT.HasValue && (item.CHAR_OVERPRINT.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("漏印字符");
                        }
                        if (item.CHAR_PI_QTY.HasValue && (item.CHAR_PI_QTY.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("字符:下油不良");
                        }
                        if (item.CHAR_OIL_UP_PAD.HasValue && (item.CHAR_OIL_UP_PAD.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("字符:漏油上焊盘");
                        }
                        if (item.CSOLDER_WIPEFLOWER.HasValue && (item.CSOLDER_WIPEFLOWER.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("擦花上锡");
                        }
                        if (item.CSOLDER_UP_QTY.HasValue && (item.CSOLDER_UP_QTY.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("锡面:上锡不良");
                        }
                        if (item.CSOLDER_BLANCH.HasValue && (item.CSOLDER_BLANCH.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("锡面发白");
                        }
                        if (item.CSOLDER_CONSENT.HasValue && (item.CSOLDER_CONSENT.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("锡塞孔");
                        }
                        if (item.CSOLDER_HIGH.HasValue && (item.CSOLDER_HIGH.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("锡高");
                        }
                        if (item.CNC_FACE_CRUCH.HasValue && (item.CNC_FACE_CRUCH.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("板面压伤");
                        }
                        if (item.CNC_LEAK_V_CUT.HasValue && (item.CNC_LEAK_V_CUT.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("漏V刻");
                        }
                        if (item.CNC_LEAK_BEER.HasValue && (item.CNC_LEAK_BEER.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("漏啤漏锣");
                        }
                        if (item.CNC_V_DEV.HasValue && (item.CNC_V_DEV.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("V偏/露铜");
                        }
                        if (item.CNC_BEER_BURR.HasValue && (item.CNC_BEER_BURR.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("啤板毛刺");
                        }
                        if (item.CNC_BEERDRILL_DEV.HasValue && (item.CNC_BEERDRILL_DEV.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("啤孔偏差");
                        }
                        if (item.CNC_VCUT_NOTSWORD.HasValue && (item.CNC_VCUT_NOTSWORD.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("V刻不过刀");
                        }
                        if (item.CNC_POPPING.HasValue && (item.CNC_POPPING.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("爆孔");
                        }
                        if (item.OTHER_WIPEFLOWER.HasValue && (item.OTHER_WIPEFLOWER.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("其他:擦花油墨");
                        }
                        if (item.ROLL_COPPER.HasValue && (item.ROLL_COPPER.Value * 100 / item.CTEMP_SUM.Value) > sameNgRate)
                        {
                            strList.Add("阻焊：卷铜");
                        }


                        var msg = "";


                        if (okRate < 80)
                        {
                            msg += $"FQC SET 直通率<80%；";
                        }
                        if (strList.Count > 0)
                        {
                            msg += $"以下项同一缺陷不良率>10%：{string.Join('、', strList)}";
                        }
                        if (!string.IsNullOrWhiteSpace(msg))
                        {
                            Push_Message pm = new Push_Message();
                            pm.users = new List<TBL_MSG_USER>();
                            //pm.users.Add(user);
                            pm.title = $"FQC录入消息推送 lot卡号:{item.CMO_LOT},生产型号:{item.CEQUIPMENT_MODEL_NAME}";
                            pm.content = msg;
                            msgList.Add(pm);
                        }
                    }
                }

                //发消息
                if (msgList.Count > 0)
                {
                    var user = await DBProvider.MainDB.Queryable<TBL_MSG_USER>().Where(a => a.CACCOUNT == "cs").FirstAsync();//暂时使用测试账号
                    var userDisplayNameList = new List<string>();
                    string sql = $@"SELECT u.* FROM TBL_SYS_USER u 
				        inner join TBL_SYS_USER_ROLE_MAP ur on u.CID  =ur.CUSER_ID 
				        inner join TBL_SYS_ROLE r on ur.CROLE_ID =r.CID 
				        INNER join tbl_sys_user_org_map uo on u.CID =uo.CUSER_ID 
				        INNER join tbl_sys_organization o on uo.CORG_ID =o.CID 
				        WHERE 1=1 
				        and r.CROLE_CODE ='SCB-FQCZG' 
				        and uo.CIS_DEFAULT ='Y' 
				        and o.CORG_CODE ='0302' 
				        order by CID DESC ";

                    DataTable dt = await DBProvider.MainDB.Ado.GetDataTableAsync(sql);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            userDisplayNameList.Add(dr["cdisplay_name"].ToString());
                        }
                    }
                    else 
                    {
                        throw new Exception($"消息发送失败，未指定“生产部FQC主管”角色人员，请联系管理员添加角色人员信息");
                    }
                    var msgUserList = DBProvider.MainDB.Queryable<TBL_MSG_USER>().Where(a => userDisplayNameList.Contains(a.CUSER_NAME)).ToList();

                    var pushMsgErrorCount = 0;
                    foreach (var item in msgList)
                    {
                        //item.users.Add(user);
                        item.users = msgUserList.ToList();
                        item.users.Add(user);
                        var rst1 = await PostApiDataAsync<FunctionResult>($@"http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair", item);//调用推送接口
                        if (rst1 != null && rst1.Success == false)
                        {
                            pushMsgErrorCount++;
                        }
                    }
                    if (pushMsgErrorCount > 0)
                    {
                        throw new Exception($"消息发送失败");
                    }
                }
                rst.Content = "保存成功！";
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
        /// FQC检板生产日报表审核修改
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> EditItems(List<TBL_BD_FQCReport> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list.Count <= 0)
                {
                    rst.Content = "审核失败！未上传任何数据。";
                    rst.Success = false;
                    return rst;
                }

                foreach (var item in list)
                {
                    item.CUSER_MODIFIED = CurrentUserName;
                    item.CDATETIME_MODIFIED = DateTime.Now;

                }

                var db = DBProvider.MainDB;
                db.BeginTran();
                try
                {

                    var result1 = db.Updateable<TBL_BD_FQCReport>(list).ExecuteCommand();
                    if (result1 < 1)
                    {
                        db.RollbackTran();
                        rst.Success = false;
                        rst.Content = "更新FQC检板生产日报表数据失败！";
                        return rst;
                    }
                }
                catch (Exception ex)
                {
                    db.RollbackTran();
                    rst.Success = false;
                    rst.Content = ex.Message;
                    return rst;
                }
                db.CommitTran();

                rst.Success = true;
                rst.Content = "修改数据成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }


        /// <summary>
        /// FQC检板生产日报表审核对象
        /// </summary>
        public class FQCReportCheck
        {
            /// <summary>
            /// 设备编号
            /// </summary>
            public string CDEVICE_NO { get; set; }

            /// <summary>
            /// 设备名称
            /// </summary>
            public string CDEVICE_NAME { get; set; }

            /// <summary>
            /// 检板日期
            /// </summary>
            public DateTime FQC_TIME { get; set; }

            /// <summary>
            /// 班次编号
            /// </summary>
            public string CSHIFT_NO { get; set; }

            /// <summary>
            /// 编号(用户提交编号)
            /// </summary>
            public int? USER_NO { get; set; }

            /// <summary>
            /// 审核时间
            /// </summary>
            public DateTime CREVIEW_DATETIME { get; set; }

            /// <summary>
            /// 审核人
            /// </summary>
            public string CREVIEW_NAME { get; set; }

            /// <summary>
            /// 审核状态    待提交、待审核、已审核
            /// </summary>
            public string? CCHEK_STATUS { get; set; }
        }

        /// <summary>
        /// FQC检板生产日报表批量审核修改
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> EditCheckItems(List<FQCReportCheck> list)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (list.Count <= 0)
                {
                    rst.Content = "审核失败！未上传任何数据。";
                    rst.Success = false;
                    return rst;
                }

                var db = DBProvider.MainDB;
                db.BeginTran();
                try
                {

                    foreach (FQCReportCheck item in list)
                    {
                        DateTime startTime = item.FQC_TIME.Date;
                        DateTime endTime = item.FQC_TIME.Date.AddDays(1);

                        var datas = DBProvider.MainDB.Queryable<TBL_BD_FQCReport>()
                        .Where(x => x.CDEVICE_NO == item.CDEVICE_NO && x.FQC_TIME >= startTime && x.FQC_TIME < endTime)
                        .WhereIF(!string.IsNullOrWhiteSpace(item.CDEVICE_NAME), x => x.CDEVICE_NAME == item.CDEVICE_NAME)
                        .WhereIF(!string.IsNullOrWhiteSpace(item.CSHIFT_NO), x => x.CSHIFT_NO == item.CSHIFT_NO)
                        .WhereIF(item.USER_NO != null, x => x.USER_NO == item.USER_NO)
                        .OrderBy(x => x.FQC_TIME).ToList();

                        var ids = datas.Select(x => x.CID).ToList();

                        var result = db.Updateable<TBL_BD_FQCReport>()
                            .SetColumns(x => x.CREVIEW_NAME == item.CREVIEW_NAME)
                            .SetColumns(x => x.CCHEK_STATUS == item.CCHEK_STATUS)
                            .SetColumns(x => x.CREVIEW_DATETIME == item.CREVIEW_DATETIME)
                            .SetColumns(x => x.CUSER_MODIFIED == CurrentUserName)
                            .SetColumns(x => x.CDATETIME_MODIFIED == DateTime.Now)
                            .Where(x => ids.Contains(x.CID))
                            .ExecuteCommand();

                        if (result < 1)
                        {
                            db.RollbackTran();
                            rst.Success = false;
                            rst.Content = "审核FQC检板生产日报表数据失败！";
                            return rst;
                        }

                    }

                }
                catch (Exception ex)
                {
                    db.RollbackTran();
                    rst.Success = false;
                    rst.Content = ex.Message;
                    return rst;
                }
                db.CommitTran();

                rst.Success = true;
                rst.Content = "修改数据成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 删除FQC检板生产日报表数据
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> DeleteData(long cid)
        {
            FunctionResult rst = new FunctionResult();
            var data = await DBProvider.MainDB.Deleteable<TBL_BD_FQCReport>().Where(x => x.CID == cid).ExecuteCommandAsync();
            if (data < 1)
            {
                rst.Success = false;
                rst.Content = "删除失败";
                return rst;
            }
            rst.Content = "删除成功";
            return rst;
        }

        /// <summary>
        /// FQC检板生产日报主查询
        /// </summary>
        /// <param name="condition">查询关键字</param>
        /// <param name="cequipment_model_name">产品型号</param>
        /// <param name="cdevice_no">设备编号</param>
        /// <param name="cshift_no">班次编号</param>
        /// <param name="startTime">检板日期开始时间</param>
        /// <param name="endTime">检板日期结束时间</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllData(string condition, string cequipment_model_name, string cdevice_no, string cshift_no, DateTime? startTime, DateTime? endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;


                var datas = await DBProvider.MainDB.Queryable<TBL_BD_FQCReport>()
                    .Where(x => (SqlFunc.IsNull(x.CDEVICE_NO, "") + SqlFunc.IsNull(x.CDEVICE_NAME, "") + SqlFunc.IsNull(x.CMO_LOT, "") + SqlFunc.IsNull(x.CDEVICE_NO, "") + SqlFunc.IsNull(x.CEQUIPMENT_MODEL_NAME, "") + SqlFunc.IsNull(x.CSHIFT_NO, "")).Contains(condition))
                    .WhereIF(!string.IsNullOrWhiteSpace(cequipment_model_name), x => x.CEQUIPMENT_MODEL_NAME == cequipment_model_name)
                    .WhereIF(!string.IsNullOrWhiteSpace(cdevice_no), x => x.CDEVICE_NO == cdevice_no)
                    .WhereIF(!string.IsNullOrWhiteSpace(cshift_no), x => x.CSHIFT_NO == cshift_no)
                    .WhereIF(startTime != null, x => x.FQC_TIME >= startTime)
                    .WhereIF(endTime != null, x => x.FQC_TIME <= endTime)
                    .GroupBy(x => x.CDEVICE_NO)
                    .GroupBy(x => x.CDEVICE_NAME)
                    .GroupBy(x => x.USER_NO)
                    .GroupBy(x => x.FQC_TIME.ToString("yyyy-MM-dd"))
                    .GroupBy(x => x.CSHIFT_NO)
                    .Select(x => new
                    {
                        x.CDEVICE_NO,  //设备编号
                        x.CDEVICE_NAME, //设备名称
                        x.CSHIFT_NO,  //班次编号
                        x.USER_NO,    //编号(用户提交编号)
                        FQC_TIME = x.FQC_TIME.ToString("yyyy-MM-dd"),
                        CTEMP_SUM = SqlFunc.AggregateSum(x.CTEMP_SUM),  //检版总数汇总
                        CKANBAN_OK = SqlFunc.AggregateSum(x.CKANBAN_OK),//ok板
                        CNG_QTY = SqlFunc.AggregateSum(x.CNG_QTY), //不良汇总
                        OTHER_CAREA = SqlFunc.AggregateSum(x.OTHER_CAREA), //面积汇总
                        CSAMPLE = SqlFunc.AggregateMax(x.CSAMPLE), //样品
                        CCHEK_STATUS = SqlFunc.AggregateMin(x.CCHEK_STATUS) //审核状态
                    })
                    .ToOffsetPageAsync(pageIndex, pageSize, totalCount);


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
        /// 生产记录统计报表主表查询
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="CSHIFT"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetWSLogMain(string condition, string CSHIFT, DateTime startTime, DateTime endTime)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"SELECT T.CID,T.CPROCESSID,T.CWC_NAME,T.CPROCESS_NAME,CSHIFT,COUNT(1) SumCount FROM (
                    SELECT e.CID,b.CID CPROCESSID,ISNULL(e.CWC_NAME,d.CWC_NAME)CWC_NAME,b.CPROCESS_NO,b.CPROCESS_NAME,a.CSHIFT,
                     CONVERT(VARCHAR(10),a.CSTART_TIME,120) CSTART_TIME
                    FROM dbo.TBL_SFC_WS_LOG a LEFT JOIN dbo.TBL_BD_PROCESS b ON a.CPROCESS_ID=b.CID
                    LEFT JOIN dbo.TBL_NP_TEMPLATE c ON a.CTEMPLATE_ID=c.CID
                    LEFT JOIN dbo.TBL_BD_WC d ON a.CWC_ID=d.CID
                    LEFT JOIN dbo.TBL_BD_WC e ON d.CPARENT=e.CID 
					WHERE a.CSTART_TIME>='{startTime}' AND a.CSTART_TIME<='{endTime}'
                    )T
                    WHERE T.CWC_NAME IS NOT NULL 
                    AND (T.CWC_NAME + T.CPROCESS_NAME) like '%{condition}%' 
                    AND T.CSHIFT like '%{CSHIFT}%'  GROUP BY T.CID,T.CPROCESSID,T.CWC_NAME,T.CPROCESS_NAME,CSHIFT
                    ORDER BY T.CWC_NAME ");
                rst.Success = true;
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
        /// 生产记录统计报表明细
        /// </summary>
        /// <param name="CWC_ID"></param>
        /// <param name="CPROCESS_ID"></param>
        /// <param name="CSHIFT"></param>
        /// <param name="condition"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetWSLogDtl(long CWC_ID, long CPROCESS_ID, string CSHIFT, string condition, DateTime startTime, DateTime endTime, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var p1 = new SugarParameter("@CPROCESS_ID", CPROCESS_ID);
                var p2 = new SugarParameter("@CWC_ID", CWC_ID);
                var p3 = new SugarParameter("@CSHIFT", CSHIFT);
                var p3_1 = new SugarParameter("@condition", condition);
                var p4 = new SugarParameter("@startTime", startTime);
                var p5 = new SugarParameter("@endTime", endTime);
                var p6 = new SugarParameter("@pageIndex", pageIndex);
                var p7 = new SugarParameter("@pageSize", pageSize);
                var p8 = new SugarParameter("@TOTAL_ROWS", "0", true);
                var page = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_GetWSLogDtl_JYDZ", p1, p2, p3, p3_1, p4, p5, p6, p7, p8);

                rst.Datas = page;
                rst.TotalRows = Convert.ToInt32(p8.Value);
            }
            catch (Exception)
            {

                throw;
            }
            return rst;
        }

        /// <summary>
        /// 生产记录项目
        /// </summary>
        /// <param name="wsId"></param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetWsLogItem(long wsId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<TBL_SFC_WS_LOG_ITEM, TBL_NP_TEMPLATE_ITEM, TBL_BD_REGEX>((a, b, c) => new object[] {
                JoinType.Left, a.CTEMPLATE_ITEM_CODE==b.CTEMPLATE_ITEM_CODE ,JoinType.Left, b.CCHECK_CONTENT==c.CID})
                    .Where((a, b, c) => a.CWS_LOG_ID == wsId)
                    .Select((a, b, c) => new
                    {
                        a.CID,
                        a.CWS_LOG_ID,
                        a.CTEMPLATE_ITEM_CODE,
                        a.CTEMPLATE_ITEM_NAME,
                        a.CTEMPLATE_ITEM_DESC,
                        a.CSEQ,
                        a.CTEMPLATE_ITEM_TAG,
                        a.CSTANDARD_VALUE,
                        a.CUNIT,
                        a.CSTANDARD_MIN_VALUE,
                        a.CSTANDARD_MAX_VALUE,
                        a.CALARM_MIN_VALUE,
                        a.CALARM_MAX_VALUE,
                        a.CINPUT_VALUE,
                        a.CRESULT,
                        b.CINPUT_TYPE,
                        b.CSTANDARD_VALUE_TYPE,
                        b.CIS_SHOW_STANDARD,
                        b.CDEFAULT_VALUE_TYPE,
                        b.CDEFAULT_VALUE,
                        b.CLIST_SOURCE_TYPE,
                        b.CLIST_SOURCE,
                        b.CIS_MUST,
                        b.CIS_CHECK_RESULT,
                        b.CCHECK_WAY,
                        c.CREGEX_NAME,
                    })
                .OrderBy(a => a.CSEQ, SqlSugar.OrderByType.Asc).ToList();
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
        /// 不良品查询料号/批号
        /// </summary>
        /// <param name="condition">产品型号</param>
        /// <param name="number">查询条数</param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetCitemIdItems(string condition, int number)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"select top({number}) a.CITEM_ID,(b.CITEM_NO+b.CITEM_VERSION) as CITEM_NO,max(a.CPROCESS_ID) as CPROCESS_ID,max( c.CPROCESS_NO) as CPROCESS_NO from TBL_SFC_WS_LOG as a 
                    inner join TBL_BD_ITEM as b 
                    on a.CITEM_ID=b.CID 
                    left join TBL_BD_PROCESS as c
                    on a.CPROCESS_ID=c.CID
                    where b.CITEM_NO like '%{condition}%' group by a.CITEM_ID,b.CITEM_NO,b.CITEM_VERSION");
                rst.Success = true;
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
        /// 不良品查询工序
        /// </summary>
        /// <param name="condition">工序编号</param>
        /// <param name="number">查询条数</param>
        /// <param name="citem_no">产品型号</param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetCprocessNoItems(string condition, int number, string citem_no)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Ado.GetDataTable($@"select top({number}) a.CPROCESS_ID,b.CPROCESS_NO,MIN(b.CPROCESS_NAME) AS CPROCESS_NAME from TBL_SFC_WS_LOG as a 
                    inner join TBL_BD_PROCESS as b
                    on a.CPROCESS_ID=b.CID
					left join TBL_BD_ITEM as c 
					on a.CITEM_ID=c.CID 
                    where b.CPROCESS_NO like '%{condition}%' and c.CITEM_NO like '%{citem_no}%' 
                    group by a.CPROCESS_ID,b.CPROCESS_NO");
                rst.Success = true;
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
        /// Web检验记录查询
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetPageData(long typeId, string orderNo, string itemNo, string cmoLot, string cshift,
            long templateId, string startTime, string endTime, int pageIndex, int pageSize, long CRESULT, long processid = 0, int examinStatus = 0)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                DateTime dts = Convert.ToDateTime(startTime);
                DateTime dte = Convert.ToDateTime(endTime);
                var datas = await DBProvider.MainDB.Queryable<
                    TBL_QM_INSPECT_RECORD,
                    TBL_BD_PROCESS,
                    TBL_BD_ITEM,
                    VM_ALL_USER,
                    TBL_SYS_USER,
                    TBL_NP_TEMPLATE,
                    TBL_MO
                    >((a, b, c, d, e, f, g) => new object[] {
                        JoinType.Left, a.CPROCESS_ID == b.CID,
                        JoinType.Left, a.CITEM_ID == c.CID,
                        JoinType.Left, a.CINSPECT_USER_NAME == d.CUSER_NAME,
                        JoinType.Left, a.CCHECK_USER_NAME == e.CUSER_NAME,
                        JoinType.Left, a.CTEMPLATE_ID==f.CID,
                        JoinType.Left,a.CSCAN_BARCODE==g.CORDER_NO
                    })
                    .Where(a => a.CSTATE == "A" && SqlFunc.IsNull(a.CRECORD_ID, 0) == 0 && a.CINSPECT_TIME >= dts && a.CINSPECT_TIME <= dte)
                    .WhereIF(typeId != 0, a => a.CINSPECT_TYPE == typeId)
                    .WhereIF(processid != 0, a => a.CPROCESS_ID == processid)
                    .WhereIF(examinStatus > 0, a => a.CSTATUS == examinStatus)
                    .WhereIF(templateId != 0, (a, b, c, d, e, f) => f.CID == templateId && f.CTEMPLATE_TYPE_ID == 3)
                    .WhereIF(cshift != "", a => a.CSHIFT.Contains(cshift))
                    .WhereIF(orderNo != "", a => a.CSCAN_BARCODE.Contains(orderNo))
                    .WhereIF(itemNo != "", (a, b, c, d, e, f) => c.CITEM_NO.Contains(itemNo))
                    .WhereIF(cmoLot != "", (a, b, c, d, e, f) => (SqlFunc.IsNull(a.CMO_LOT, "")).Contains(cmoLot))
                    .WhereIF(CRESULT != 0, a => a.CRESULT == CRESULT)
                    .OrderBy((a, b, c, d, e, f) => a.CINSPECT_TIME, OrderByType.Desc)
                    .Select((a, b, c, d, e, f, g) => new
                    {
                        //CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        a.CID,
                        a.CINSPECT_TYPE,
                        a.CINSPECT_CODE,
                        a.CSCAN_BARCODE,
                        CUSTOMER_CODE = SqlFunc.IsNull(a.CUSTOMER_CODE, g.CUST_CODE),
                        a.CSHIFT,
                        a.CINSPECT_QTY,
                        a.CSUBMIT_QTY,
                        a.CINSPECT_TIME,
                        a.CRESULT,
                        a.CREMARK,
                        a.CCHECK_TIME,
                        a.CSTATUS,
                        CPROCESS_NAME = b.CPROCESS_NAME,
                        CITEM_NO = c.CITEM_NO,
                        CDISPLAY_NAME = d.CDISPLAY_NAME,
                        CCHECK_DISPLAY_NAME = e.CDISPLAY_NAME,
                        CTEMPLATE_NAME = f.CTEMPLATE_NAME,
                        CMO_LOT = SqlFunc.IsNull(a.CMO_LOT, a.CSCAN_BARCODE),
                        a.CRESULT_COUNT
                    }).ToPageListAsync(pageIndex, pageSize, totalCount);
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


    }
}
