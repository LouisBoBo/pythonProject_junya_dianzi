using CI.Server.Infrastructure;
using CI.Server.Plugins.TPM.PointInspection.Models;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.TPM.PointInspection
{
    [Route("api/tpm/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "TPM")]
    public class InspectionTaskController : BaseRepository<TBL_EAM_PM_INSPECTION_H>
    {
        public InspectionTaskController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        [HttpPost]
        public FunctionResult TaskGenerate()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {


                    }
                    catch (Exception ex)
                    {
                        rst.Success = false;
                        rst.Content = ex.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        //获取用户是否为管理员角色
        private bool IsAdminRole(string userId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                var datas = DBProvider.MainDB.Ado.GetDataTable(string.Format(@"     
                SELECT a.* FROM dbo.OLD_TBL_SYS_USER a INNER JOIN dbo.OLD_TBL_SYS_USER_ROLE_MAP b ON a.CID=b.CUSER_ID 
                WHERE a.CUSER_NAME='{0}' AND b.CROLE_ID IN ('51B80A64BCB741BD9B6ACFEF511CEB88','2019030716173372850016476')
                  ", userId));
                if (datas.Rows.Count > 0)
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        //获取旧系统历史数据
        //获取所有任务列表
        [HttpGet]
        public dynamic GetMaintainTaskList(string condition, DateTime startTime, DateTime endTime, int pageIndex, int pageSize, string status, ref int totalCount)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                string userId = CurrentUserName;
                if (IsAdminRole(userId))
                {
                    var datas = DBProvider.MainDB.Queryable<OLD_TBL_PMS_PD_MAINTAIN_TASK, OLD_TBL_SYS_DICTIONARY, OLD_TBL_SYS_DICTIONARY, OLD_TBL_SYS_DICTIONARY, OLD_TBL_SYS_DICTIONARY, OLD_TBL_BD_PROCESS, OLD_TBL_SYS_USER, OLD_TBL_SYS_ORGANIZATION>((a, b, c, d, e, f, g, h) => new object[] {
                         SqlSugar.JoinType.Left,a.CSTATUS==b.CDIC_CODE,
                         SqlSugar.JoinType.Left,a.CPLAN_TYPE==c.CDIC_CODE,
                         SqlSugar.JoinType.Left,a.CWARNING_UNIT==d.CDIC_CODE,
                         SqlSugar.JoinType.Left,a.CCYCLE_UNIT ==e.CDIC_CODE,
                         SqlSugar.JoinType.Left,a.CINSPECTION_PROCESS==f.CPROCESS_NO,
                         SqlSugar.JoinType.Left,a.CMAINTAIN_MAN==g.CUSER_NAME,
                         SqlSugar.JoinType.Left,a.CORG_CODE==h.CORG_CODE
                      }).With(SqlSugar.SqlWith.NoLock)
                  .Where((a, b, c, d, e, f, g, h) => ((a.CEQUIPMENT_NAME + a.CPLAN_NAME + a.CTEMPLATE_NAME + a.CTEMPLATE_CODE + a.CRESULT + h.CORG_NAME)
                  .Contains(condition)) && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED <= endTime && b.CDIC_NAME.Contains(status))
                   .Select((a, b, c, d, e, f, g, h) => new
                   {
                       a.CID,
                       a.CROWREMARK,
                       a.CIS_PLAN,
                       CSTATUS_NAME = b.CDIC_NAME,//任务状态
                       CPLAN_NAME = a.CPLAN_CODE + " " + a.CPLAN_NAME,
                       CPLAN_TYPE_NAME = c.CDIC_NAME,//保养类型
                       CFIRST_MAINTAIN = SqlSugar.SqlFunc.IsNull(a.CFIRST_MAINTAIN, a.CDATETIME_CREATED),//首保时间
                       CLOOP_TYPE_NAME = SqlSugar.SqlFunc.IIF(a.CLOOP_TYPE == 0, "按时间", "按次数"),
                       CCYCLE_STR = Convert.ToDecimal(a.CCYCLE).ToString() + " (" + e.CDIC_NAME + ")",//保养周期
                       CWARNING_UNIT = Convert.ToDecimal(a.CWARNING_TIME).ToString() + " (" + d.CDIC_NAME + ")",//预警周期
                       CMAINTAIN_MAN_NAME = SqlSugar.SqlFunc.IsNull(g.CDISPLAY_NAME, ""),
                       a.CEQUIPMENT_CODE,
                       a.CEQUIPMENT_NAME,
                       a.CTEMPLATE_CODE,
                       CINSPECTION_TEMPLATE_NAME = a.CTEMPLATE_NAME,
                       a.CSOP_CODE,
                       f.CPROCESS_NAME,
                       h.CORG_NAME,
                       a.CIS_GROUP,
                       a.CDATETIME_CREATED,
                       a.CDATETIME_MODIFIED,
                       a.CSTART_TIME,
                       a.CTARGET_TIME,
                       a.CIS_TASK_FINISHED,
                       a.CRESULT //结果
                   })
                   .OrderBy((a) => a.CDATETIME_CREATED, SqlSugar.OrderByType.Desc)
                   .ToPageList(pageIndex, pageSize, ref totalCount);//pageIndex, pageSize, ref totalCount 
                    rst.TotalRows = totalCount;
                    rst.Datas = datas;
                }
                else
                {
                    OLD_TBL_SYS_USER userEntity = DBProvider.MainDB.Queryable<OLD_TBL_SYS_USER>().Where(t => t.CUSER_NAME == userId).First();

                    var datas = DBProvider.MainDB.Queryable<OLD_TBL_SYS_USER_ORG_CONTROL_MAP, OLD_TBL_SYS_ORGANIZATION, OLD_TBL_PMS_PD_MAINTAIN_TASK, OLD_TBL_SYS_DICTIONARY, OLD_TBL_SYS_DICTIONARY, OLD_TBL_SYS_DICTIONARY, OLD_TBL_SYS_DICTIONARY, OLD_TBL_BD_PROCESS, OLD_TBL_SYS_USER, OLD_TBL_SYS_ORGANIZATION>
                        ((i, j, a, b, c, d, e, f, g, h) => new object[] {
                   SqlSugar.JoinType.Left,i.CUSER_ID==userEntity.CID&&i.CCONTROL_ORG_ID==j.CID,
                   SqlSugar.JoinType.Inner,j.CORG_CODE==a.CORG_CODE,
                   SqlSugar.JoinType.Left,a.CSTATUS==b.CDIC_CODE,
                   SqlSugar.JoinType.Left,a.CPLAN_TYPE==c.CDIC_CODE,
                   SqlSugar.JoinType.Left,a.CWARNING_UNIT==d.CDIC_CODE,
                   SqlSugar.JoinType.Left,a.CCYCLE_UNIT ==e.CDIC_CODE,
                   SqlSugar.JoinType.Left,a.CINSPECTION_PROCESS==f.CPROCESS_NO,
                   SqlSugar.JoinType.Left,a.CMAINTAIN_MAN==g.CUSER_NAME,
                   SqlSugar.JoinType.Left,a.CORG_CODE==h.CORG_CODE
                    }).With(SqlSugar.SqlWith.NoLock)
                  .Where((i, j, a, b, c, d, e, f, g, h) => ((a.CEQUIPMENT_NAME + a.CPLAN_NAME + a.CTEMPLATE_NAME + a.CTEMPLATE_CODE + a.CRESULT + h.CORG_NAME)
                  .Contains(condition)) && a.CDATETIME_CREATED >= startTime && a.CDATETIME_CREATED <= endTime && b.CDIC_NAME.Contains(status))
                   .Select((i, j, a, b, c, d, e, f, g, h) => new
                   {
                       a.CID,
                       a.CIS_PLAN,
                       CSTATUS_NAME = b.CDIC_NAME,//任务状态
                       CPLAN_NAME = a.CPLAN_CODE + " " + a.CPLAN_NAME,
                       CPLAN_TYPE_NAME = c.CDIC_NAME,//保养类型
                       CFIRST_MAINTAIN = SqlSugar.SqlFunc.IsNull(a.CFIRST_MAINTAIN, a.CDATETIME_CREATED),//首保时间
                       CLOOP_TYPE_NAME = SqlSugar.SqlFunc.IIF(a.CLOOP_TYPE == 0, "按时间", "按次数"),
                       CCYCLE_STR = Convert.ToDecimal(a.CCYCLE).ToString() + " (" + e.CDIC_NAME + ")",//保养周期
                       CWARNING_UNIT = Convert.ToDecimal(a.CWARNING_TIME).ToString() + " (" + d.CDIC_NAME + ")",//预警周期
                       CMAINTAIN_MAN_NAME = SqlSugar.SqlFunc.IsNull(g.CDISPLAY_NAME, ""),
                       a.CEQUIPMENT_CODE,
                       a.CEQUIPMENT_NAME,
                       a.CTEMPLATE_CODE,
                       CINSPECTION_TEMPLATE_NAME = a.CTEMPLATE_NAME,
                       a.CSOP_CODE,
                       f.CPROCESS_NAME,
                       h.CORG_NAME,
                       a.CIS_GROUP,
                       a.CDATETIME_CREATED,
                       a.CDATETIME_MODIFIED,
                       a.CSTART_TIME,
                       a.CTARGET_TIME,
                       a.CIS_TASK_FINISHED,
                       a.CRESULT //结果
                   })
                   .OrderBy((a) => a.CDATETIME_CREATED, SqlSugar.OrderByType.Desc)
                   .ToPageList(pageIndex, pageSize, ref totalCount);//pageIndex, pageSize, ref totalCount 
                    rst.TotalRows = totalCount;
                    rst.Datas = datas;
                }
            }
            catch (Exception ex)
            {
                rst.Content = ex.Message.ToString();
                rst.Success = true;
            }
            return rst;
        }

        [HttpGet]
        public dynamic GetMaintainTaskItemByTaskId(string taskId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = DBProvider.MainDB.Queryable<OLD_TBL_PMS_PD_MAINTAIN_TASK, OLD_TBL_PMS_PD_MAINTAIN_TASK_ITEM, OLD_TBL_SYS_DICTIONARY>(
                    (a, b, c) => new object[]{
                SqlSugar.JoinType.Inner, a.CID==b.CTASK_ID && a.CIS_GROUP==b.CIS_GROUP,
                SqlSugar.JoinType.Left, b.CVALUE_TYPE==c.CDIC_CODE
                }).With(SqlSugar.SqlWith.NoLock)
                .Where(a => a.CID == taskId)
                .OrderBy((a, b) => b.CGROUP_NO)
                .OrderBy((a, b) => b.CSEQ)
                .Select((a, b, c) => new
                {
                    CTASK_ID = taskId,
                    b.CID,
                    a.CIS_GROUP,
                    b.CGROUP_NO,
                    b.CGROUP_NAME,
                    b.CLINE_NAME,
                    b.CINSPECTION_ITEM_CODE,
                    b.CINSPECTION_ITEM_NAME,
                    b.CVALUE_TYPE,
                    CVALUE_TYPE_DESC = c.CDIC_NAME,
                    b.CINSPECTION_STANDARD,
                    b.CINSPECTION_STANDARD_UNIT,
                    b.CIS_MUST,
                    b.CLIMIT_UP,
                    b.CLIMIT_DOWN,
                    b.CITEM_VALUE,
                    b.CRESULT,
                    b.CSEQ,
                    b.CREMARK,
                    b.CIS_TAKE_PHOTO
                }).ToList();
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        public class CHANGE_TIME
        {
            public long CID { get; set; }
            public DateTime StartTime { get; set; }
            public DateTime EndTime { get; set; }
            public string CREMARK { get; set; }
        }
        //任务时间修改
        [HttpPost]
        public dynamic SubmitChangeTime(CHANGE_TIME model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var task = DBProvider.MainDB.Queryable<TBL_EAM_PM_INSPECTION_H>().Where(x => x.CID == model.CID).First();
                if (task == null)
                {
                    rst.Success = false;
                    rst.Content = "未找到要修改的任务！";
                    return rst;
                }

                var data = new TBL_EAM_PM_TASK_CHANGE_LOG();
                data.CTASK_ID = model.CID;
                data.COLD_TIME = task.CTASK_STAND_TIME_S.ToString() + "--" + task.CTASK_STAND_TIME_E.ToString();
                data.CNEW_TIME = model.StartTime.ToString() + "--" + model.EndTime.ToString();
                data.CREMARK = model.CREMARK;
                data.CUSER_CREATED = CurrentUserName;
                data.CUSER_MODIFIED = CurrentUserName;

                task.CTASK_STAND_TIME_S = model.StartTime;
                task.CTASK_STAND_TIME_E = model.EndTime;

                var result = DBProvider.MainDB.Updateable<TBL_EAM_PM_INSPECTION_H>(task).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新数据失败！";
                    return rst;
                }

                var result1 = DBProvider.MainDB.Insertable<TBL_EAM_PM_TASK_CHANGE_LOG>(data).ExecuteCommand();
                if (result1 < 1)
                {
                    rst.Success = false;
                    rst.Content = "插入日志数据数据失败！";
                    return rst;
                }

                rst.Success = true;
                rst.Content = "更新成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 根据任务ID获取更改时间日志
        /// </summary>
        /// <param name="taskId">任务ID</param>
        /// <returns></returns>
        [HttpGet]
        public dynamic GetChangeLog(long taskId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var data = DBProvider.MainDB.Queryable<TBL_EAM_PM_TASK_CHANGE_LOG, TBL_SYS_USER>((a, b) => new object[] { JoinType.Left, a.CUSER_CREATED == b.CUSER_NAME })
                    .Where((a, b) => a.CTASK_ID == taskId)
                    .OrderBy((a, b) => a.CDATETIME_CREATED, OrderByType.Asc)
                    .Select((a, b) => new TBL_EAM_PM_TASK_CHANGE_LOG
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CDISPLAY_NAME = b.CDISPLAY_NAME
                    }).ToList();
                rst.Success = true;
                rst.Datas = data;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;

        }
        /// <summary>
        /// 设备点检信息推送获取所有车间的主管账号
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetWorkUserList()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var data = await DBProvider.MainDB.Queryable<TBL_BD_FUNC_FOUR_CONF, TBL_MSG_USER>(
                    (a, b) => new object[] { 
                        JoinType.Inner, a.CDIRECTOR_NAME == b.CUSER_NAME 
                    })
                    .Select((a, b) => new
                    {
                        b.CACCOUNT,
                        a.WORKSHOP_NAME
                    }).ToListAsync();             
                rst.Success = true;
                rst.Datas = data;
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
