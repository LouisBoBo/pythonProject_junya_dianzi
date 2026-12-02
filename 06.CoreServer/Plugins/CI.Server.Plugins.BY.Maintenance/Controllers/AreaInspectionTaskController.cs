using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure;
using CI.Server.Plugins.BY.Maintenance.Models;
using Microsoft.AspNetCore.Mvc;
using CI.Server.Plugins.TPM.PointInspection;
using CI.Server.Plugins.BY.Maintenance.DTO;

namespace CI.Server.Plugins.BY.Maintenance.Controllers
{
    [Route("api/by/Maintenance/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "BY")]
    public class AreaInspectionTaskController : BaseRepository<TBL_EAM_EM_BY_INSPECTION_H>
    {
        public AreaInspectionTaskController(IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContext,
            IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 任务时间修改
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public dynamic SubmitChangeTime(ChangeItemDTO model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var task = DBProvider.MainDB.Queryable<TBL_EAM_EM_BY_INSPECTION_H>().Where(x => x.CID == model.CID).First();
                if (task == null)
                {
                    rst.Success = false;
                    rst.Content = "未找到要修改的任务！";
                    return rst;
                }

                var data = new TBL_EAM_EM_BY_TASK_CHANGE_LOG();
                data.CTASK_ID = model.CID;
                data.COLD_TIME = task.CTASK_STAND_TIME_S.ToString() + "--" + task.CTASK_STAND_TIME_E.ToString();
                data.CNEW_TIME = model.StartTime.ToString() + "--" + model.EndTime.ToString();
                data.CREMARK = model.CREMARK;
                data.CDISPATCH_REMARK = model.CDISPATCH_REMARK;
                data.CUSER_CREATED = CurrentUserName;
                data.CUSER_MODIFIED = CurrentUserName;

                task.CTASK_STAND_TIME_S = model.StartTime;
                task.CTASK_STAND_TIME_E = model.EndTime;
                task.CDISPATCH_REMARK = model.CDISPATCH_REMARK;

                var result = DBProvider.MainDB.Updateable<TBL_EAM_EM_BY_INSPECTION_H>(task).ExecuteCommand();
                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新数据失败！";
                    return rst;
                }

                var result1 = DBProvider.MainDB.Insertable<TBL_EAM_EM_BY_TASK_CHANGE_LOG>(data).ExecuteCommand();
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
    }
}
