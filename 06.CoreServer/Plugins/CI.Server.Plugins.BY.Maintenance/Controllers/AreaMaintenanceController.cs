using CI.Base.Core;
using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Plugins.BY.Maintenance.DTO;
using CI.Server.Plugins.BY.Maintenance.Models;
using CI.Server.Plugins.TPM.PointInspection;
using CI.Server.Plugins.TPM.PointInspection.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.IdentityModel.Tokens;
using Nest;
using NetTaste;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using Spire.Doc.Documents;
using SqlSugar;
using SqlSugar.DbConvert;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WorkflowCore.Primitives;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.BY.Maintenance.Controllers
{
    [Route("api/by/Maintenance/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "BY")]
    public class AreaMaintenanceController : BaseRepository<TBL_EAM_AREA>
    {
        public AreaMaintenanceController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }
        /// <summary>
        /// 新增保养区域
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveAre(List<TBL_EAM_AREA> obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<TBL_EAM_AREA> addAreList = new List<TBL_EAM_AREA>();
                using (var db = DBProvider.MainDB)
                {
                    foreach (var item in obj)
                    {
                        if (item.CAREA_CODE.IsNullOrEmpty())
                        {
                            rst.Success = false;
                            rst.Content = "区域编号不能为空";
                            return rst;
                        }
                        if (item.CAREA_NAME.IsNullOrEmpty())
                        {
                            rst.Success = false;
                            rst.Content = "区域名称不能为空";
                            return rst;
                        }
                        var codeData = await db.Queryable<TBL_EAM_AREA>().Where(n => n.CAREA_CODE == item.CAREA_CODE).FirstAsync();
                        if (codeData != null)
                        {
                            rst.Success = false;
                            rst.Content = $"该区域编号{item.CAREA_CODE}已存在，请输入其他编号！";
                            return rst;
                        }
                        addAreList.Add(item);
                    }
                    var data = await db.Insertable(addAreList).ExecuteCommandAsync();
                    if (data <= 0)
                    {
                        rst.Success = false;
                        rst.Content = "添加失败";
                        return rst;
                    }
                    rst.Success = true;
                    rst.Content = "添加成功";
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
        /// 删除保养区域
        /// </summary>
        /// <param name="cid"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> DeleteAreById(long cid)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    if (cid == null && cid == 0)
                    {
                        rst.Success = false;
                        rst.Content = "删除的数据不能为空";
                        return rst;
                    }
                    var data = await db.Queryable<TBL_EAM_AREA>().Where(n => n.CID == cid).FirstAsync();
                    if (data == null)
                    {
                        rst.Success = false;
                        rst.Content = "要删除的区域不存在，请刷新页面重试";
                        return rst;
                    }

                    var deleteData = await db.Deleteable<TBL_EAM_AREA>(n => n.CID == data.CID).ExecuteCommandAsync();
                    if (deleteData <= 0)
                    {
                        rst.Success = false;
                        rst.Content = "删除失败";
                        return rst;
                    }
                    rst.Success = true;
                    rst.Content = "删除成功";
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
        /// 保养区域修改
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UpdateAre(TBL_EAM_AREA item)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    var updateData = await db.Queryable<TBL_EAM_AREA>().Where(n => n.CID == item.CID).FirstAsync();

                    if (updateData == null)
                    {
                        rst.Success = false;
                        rst.Content = "不存在该区域，请刷新重试！";
                        return rst;
                    }

                    if (item.CAREA_CODE.IsNullOrEmpty())
                    {
                        rst.Success = false;
                        rst.Content = "区域编号不能为空";
                        return rst;
                    }
                    if (item.CAREA_NAME.IsNullOrEmpty())
                    {
                        rst.Success = false;
                        rst.Content = "区域名称不能为空";
                        return rst;
                    }
                    var codeData = await db.Queryable<TBL_EAM_AREA>().Where(n => n.CAREA_CODE != updateData.CAREA_CODE && n.CAREA_CODE == item.CAREA_CODE).FirstAsync();
                    if (codeData != null)
                    {
                        rst.Success = false;
                        rst.Content = $"该区域编号{item.CAREA_CODE}已存在，请输入其他编号！";
                        return rst;
                    }
                    updateData.CAREA_CODE = item.CAREA_CODE;
                    updateData.CAREA_NAME = item.CAREA_NAME;
                    var data = await db.Updateable(updateData).ExecuteCommandAsync();
                    if (data <= 0)
                    {
                        rst.Success = false;
                        rst.Content = "修改失败";
                        return rst;
                    }
                    rst.Success = true;
                    rst.Content = "修改成功";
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
        /// 保养区域查询
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAreList(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    RefAsync<int> totalCount = 0;
                    var Data = await db.Queryable<TBL_EAM_AREA>()
                        .LeftJoin<TBL_EAM_AREA_DEVICE>((a, b) => a.CID == b.CAREA_CID)
                        .Where(a => (SqlFunc.IsNull(a.CAREA_CODE, "") + SqlFunc.IsNull(a.CAREA_NAME, "")).Contains(condition))
                        .GroupBy(a => new { a.CID, a.CAREA_NAME, a.CAREA_CODE })
                        .Select((a, b) => new TBL_EAM_AREA
                        {
                            CID = a.CID,
                            CAREA_NAME = a.CAREA_NAME,
                            CAREA_CODE = a.CAREA_CODE,
                            count = SqlFunc.Subqueryable<TBL_EAM_AREA_DEVICE>()
                                         .Where(x => x.CAREA_CID == a.CID)
                                         .Count()
                        })
                        .ToPageListAsync(pageIndex, pageSize, totalCount);
                    rst.Datas = Data;
                    rst.TotalRows = totalCount;
                    rst.Success = true;
                    rst.Content = "查询成功";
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
        /// 新增保养区域设备
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveAreDevice(List<TBL_EAM_AREA_DEVICE> obj)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<TBL_EAM_AREA_DEVICE> addAreDeviceList = new List<TBL_EAM_AREA_DEVICE>();
                using (var db = DBProvider.MainDB)
                {
                    foreach (var item in obj)
                    {
                        if (item.CDEVICE_CODE.IsNullOrEmpty())
                        {
                            rst.Success = false;
                            rst.Content = "设备编号不能为空";
                            return rst;
                        }
                        if (item.CDEVICE_NAME.IsNullOrEmpty())
                        {
                            rst.Success = false;
                            rst.Content = "设备名称不能为空";
                            return rst;
                        }
                        if (item.CMAINTENANCE_PERSON.IsNullOrEmpty())
                        {
                            rst.Success = false;
                            rst.Content = "设备人账号不能为空";
                            return rst;
                        }
                        if (item.CMAINTENANCE_TIME == null || item.CMAINTENANCE_TIME == 0)
                        {
                            rst.Success = false;
                            rst.Content = "设备时间不能为空";
                            return rst;
                        }
                        if (item.CMAINTENANCE_FREQUENCY.IsNullOrEmpty())
                        {
                            rst.Success = false;
                            rst.Content = "设备频率不能为空";
                            return rst;
                        }
                        if (item.CMAINTENANCE_START_TIME.IsNullOrEmpty())
                        {
                            rst.Success = false;
                            rst.Content = "设备开始时间不能为空";
                            return rst;
                        }
                        if (item.CMAINTENANCE_TYPE.IsNullOrEmpty())
                        {
                            rst.Success = false;
                            rst.Content = "设备类型不能为空";
                            return rst;
                        }
                        if (item.CAREA_CID == null || item.CAREA_CID == 0)
                        {
                            rst.Success = false;
                            rst.Content = "请选择设备区域";
                            return rst;
                        }
                        addAreDeviceList.Add(item);
                    }
                    var data = await db.Insertable(addAreDeviceList).ExecuteCommandAsync();
                    if (data <= 0)
                    {
                        rst.Success = false;
                        rst.Content = "添加失败";
                        return rst;
                    }
                    rst.Success = true;
                    rst.Content = "添加成功";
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
        /// 删除保养区域设备
        /// </summary>
        /// <param name="cid"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> DeleteAreDeviceById(long cid)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                using (var db = DBProvider.MainDB)
                {
                    if (cid == null && cid == 0)
                    {
                        rst.Success = false;
                        rst.Content = "删除的数据不能为空";
                        return rst;
                    }
                    var data = await db.Queryable<TBL_EAM_AREA_DEVICE>().Where(n => n.CID == cid).FirstAsync();
                    if (data == null)
                    {
                        rst.Success = false;
                        rst.Content = "要删除的设备不存在，请刷新页面重试";
                        return rst;
                    }

                    var deleteData = await db.Deleteable<TBL_EAM_AREA_DEVICE>(n => n.CID == data.CID).ExecuteCommandAsync();
                    if (deleteData <= 0)
                    {
                        rst.Success = false;
                        rst.Content = "删除失败";
                        return rst;
                    }
                    rst.Success = true;
                    rst.Content = "删除成功";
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
        /// 保养区域设备修改
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UpdateAreDevice(TBL_EAM_AREA_DEVICE item)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    var updateData = await db.Queryable<TBL_EAM_AREA_DEVICE>().Where(n => n.CID == item.CID).FirstAsync();
                    if (updateData == null)
                    {
                        rst.Success = false;
                        rst.Content = "不存在该设备，请刷新重试！";
                        return rst;
                    }
                    if (item.CDEVICE_CODE.IsNullOrEmpty())
                    {
                        rst.Success = false;
                        rst.Content = "设备编号不能为空";
                        return rst;
                    }
                    if (item.CDEVICE_NAME.IsNullOrEmpty())
                    {
                        rst.Success = false;
                        rst.Content = "设备名称不能为空";
                        return rst;
                    }
                    if (item.CMAINTENANCE_PERSON.IsNullOrEmpty())
                    {
                        rst.Success = false;
                        rst.Content = "设备人账号不能为空";
                        return rst;
                    }
                    if (item.CMAINTENANCE_TIME == null || item.CMAINTENANCE_TIME == 0)
                    {
                        rst.Success = false;
                        rst.Content = "设备时间不能为空";
                        return rst;
                    }
                    if (item.CMAINTENANCE_FREQUENCY.IsNullOrEmpty())
                    {
                        rst.Success = false;
                        rst.Content = "设备频率不能为空";
                        return rst;
                    }
                    if (item.CMAINTENANCE_START_TIME.IsNullOrEmpty())
                    {
                        rst.Success = false;
                        rst.Content = "设备开始时间不能为空";
                        return rst;
                    }
                    if (item.CMAINTENANCE_TYPE.IsNullOrEmpty())
                    {
                        rst.Success = false;
                        rst.Content = "设备类型不能为空";
                        return rst;
                    }
                    if (item.CAREA_CID == null || item.CAREA_CID == 0)
                    {
                        rst.Success = false;
                        rst.Content = "请选择设备区域";
                        return rst;
                    }
                    updateData.CDEVICE_CODE = item.CDEVICE_CODE;
                    updateData.CDEVICE_NAME = item.CDEVICE_NAME;
                    updateData.CMAINTENANCE_PERSON = item.CMAINTENANCE_PERSON;
                    updateData.CMAINTENANCE_TIME = item.CMAINTENANCE_TIME;
                    updateData.CMAINTENANCE_FREQUENCY = item.CMAINTENANCE_FREQUENCY;
                    updateData.CMAINTENANCE_START_TIME = item.CMAINTENANCE_START_TIME;
                    updateData.CMAINTENANCE_TYPE = item.CMAINTENANCE_TYPE;
                    updateData.CAREA_CID = item.CAREA_CID;
                    var data = await db.Updateable(updateData).ExecuteCommandAsync();
                    if (data <= 0)
                    {
                        rst.Success = false;
                        rst.Content = "修改失败";
                        return rst;
                    }
                    rst.Success = true;
                    rst.Content = "修改成功";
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
        /// 根据区域查询设备
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GeteviceListByAreaCID(long cid)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    List<TBL_EAM_AREA_DEVICE> devices = new List<TBL_EAM_AREA_DEVICE>();
                    //获取该区域所有的设备
                    var data = await db.Queryable<TBL_EAM_AREA_DEVICE>().Where((a) => a.CAREA_CID == cid).ToListAsync();
                    //计算本次制作计划的日期
                    var datetime = DateTime.Now.AddMonths(1).ToString("yyyy-MM");
                    for (int i = 0; i < data.Count; i++)
                    {
                        string[] p1 = datetime.Split('-');
                        string[] p2 = data[i].CMAINTENANCE_START_TIME.Split('-');
                        int y1 = int.Parse(p1[0]), m1 = int.Parse(p1[1]);
                        int y2 = int.Parse(p2[0]), m2 = int.Parse(p2[1]);
                        int absoluteDiff2 = Math.Abs((y1 - y2) * 12 + (m1 - m2));
                        if (absoluteDiff2 % int.Parse(data[i].CMAINTENANCE_FREQUENCY) == 0)
                        {
                            devices.Add(data[i]);
                        }
                    }
                    rst.Datas = devices;
                    rst.Success = true;
                    ////先获取该所有区域所有的计划设备信息
                    //var maxMonth = await db.Queryable<TBL_EAM_AREA_MAINTENANCE_DETAILS>().Where(n=>n.CPROJECT_AREA_CID==cid).Select(b => SqlFunc.AggregateMax(b.CMONTH)).FirstAsync();
                    //if (!maxMonth.IsNullOrEmpty())
                    //{
                    //    List<TBL_EAM_AREA_DEVICE> devices = new List<TBL_EAM_AREA_DEVICE>();
                    //    var pDatas = await db.Queryable<TBL_EAM_AREA_MAINTENANCE_PROJECT, TBL_EAM_AREA_MAINTENANCE_DETAILS>((a, b) => new object[]
                    //    {
                    //         JoinType.Left, a.CID == b.CPROJECT_CID
                    //    })
                    //        .Where((a, b) => b.CMONTH == maxMonth && b.CPROJECT_AREA_CID == cid) // 过滤出最大值月份
                    //        .Select((a, b) => b.CDEVICE_CID).ToListAsync();

                    //    if (pDatas.Count>0)
                    //    {
                    //        //格式化上次制作计划的日期
                    //        DateTime date = DateTime.ParseExact(maxMonth, "yyyy-MM", CultureInfo.InvariantCulture);
                    //        //计算本次制作计划的日期
                    //        var datetime = DateTime.Now.AddMonths(1).ToString("yyyy-MM");
                    //        //获取该区域的所有设备
                    //        var data = await db.Queryable<TBL_EAM_AREA_DEVICE>().Where((a) => a.CAREA_CID == cid).ToListAsync();
                    //        //过滤掉不应该在本次制作计划日期的设备
                    //        for (int i = 0; i < data.Count; i++)
                    //        {
                    //            if (pDatas.Contains(data[i].CID)&& !data[i].CMAINTENANCE_FREQUENCY.Equals("1"))
                    //            {
                    //                //上次保养日期+频率=该进行保养的日期
                    //                var month = date.AddMonths(int.Parse(data[i].CMAINTENANCE_FREQUENCY)).ToString("yyyy-MM");
                    //                int result = string.Compare(month, datetime);
                    //                if (result<=0)
                    //                {
                    //                    devices.Add(data[i]);
                    //                }
                    //            }
                    //            else
                    //            {
                    //                devices.Add(data[i]);
                    //            }
                    //        }
                    //        rst.Datas = devices;
                    //        rst.Success = true;

                    //    }
                    //    else
                    //    {
                    //        var data = await db.Queryable<TBL_EAM_AREA_DEVICE>().Where((a) => a.CAREA_CID == cid).ToListAsync();
                    //        rst.Datas = data;
                    //        rst.Success = true;
                    //    }
                    //}
                    //else
                    //{
                    //    var data = await db.Queryable<TBL_EAM_AREA_DEVICE>().Where((a) => a.CAREA_CID == cid).ToListAsync();
                    //    rst.Datas = data;
                    //    rst.Success = true;
                    //}                                   
                    rst.Content = "查询成功";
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
        /// 根据区域查询设备（新）
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GeteviceListByAreaCIDNew(long cid)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    //获取该区域所有的设备
                    var data = await db.Queryable<TBL_EAM_AREA_DEVICE>()
                        .Where((a) => a.CAREA_CID == cid)
                        .ToListAsync();
                    rst.Datas = data;
                    rst.TotalRows = data.Count;
                    rst.Success = true;
                    rst.Content = "查询成功";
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
        /// 保存保养计划
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveProject(ProjectDTO dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                await DBProvider.MainDB.BeginTranAsync();
                var ProjectData = await DBProvider.MainDB.Queryable<TBL_EAM_AREA_MAINTENANCE_PROJECT>()
                    .Where(n => n.CPROJECT_MONTH == dto.Project.CPROJECT_MONTH && n.CPROJECT_AREA_CID == dto.Project.CPROJECT_AREA_CID)
                    .FirstAsync();
                if (ProjectData != null)
                {
                    rst.Success = false;
                    rst.Content = $"{ProjectData.CPROJECT_NAME}已存在{ProjectData.CPROJECT_MONTH}计划";
                    return rst;
                }
                long id = YitIdHelper.NextId();
                List<TBL_EAM_AREA_MAINTENANCE_DETAILS> detailsList = new List<TBL_EAM_AREA_MAINTENANCE_DETAILS>();
                TBL_EAM_AREA_MAINTENANCE_PROJECT project = new TBL_EAM_AREA_MAINTENANCE_PROJECT()
                {
                    CID = id,
                    CPROJECT_NAME = dto.Project.CPROJECT_NAME,
                    CPROJECT_MONTH = dto.Project.CPROJECT_MONTH,
                    CPROJECT_PERSON = dto.Project.CPROJECT_PERSON,
                    CPROJECT_AREA_CID = dto.Project.CPROJECT_AREA_CID,
                    CASSET_MANAGER_STATUS = 0,
                    CTOTAL_CHECK = 0
                };

                List<TBL_EAM_AREA_DEVICE> deviceList = new List<TBL_EAM_AREA_DEVICE>();

                if (dto.ProjectDetails!=null && dto.ProjectDetails.Count>0)
                {
                    var deviceIdList = dto.ProjectDetails.Select(e => e.CDEVICE_CID)
                        .ToList();
                    deviceList = await DBProvider.MainDB.Queryable<TBL_EAM_AREA_DEVICE>()
                        .Where(e => deviceIdList.Contains(e.CID))
                        .ToListAsync();
                }

                foreach (var item in dto.ProjectDetails)
                {
                    TBL_EAM_AREA_MAINTENANCE_DETAILS details = new TBL_EAM_AREA_MAINTENANCE_DETAILS()
                    {
                        CDEVICE_CID = item.CDEVICE_CID,
                        CMAINTENANCE_TIME = item.CMAINTENANCE_TIME,
                        CPROJECT_AREA_CID = item.CPROJECT_AREA_CID,
                        CPROJECT_CID = id,
                        CDAY = item.CDAY,
                        CMONTH = dto.Project.CPROJECT_MONTH,
                        CREAMARK = item.CREAMARK
                    };
                    var device = deviceList.FirstOrDefault(e => e.CID == item.CDEVICE_CID);
                    if (device!=null)
                    {
                        details.CDEVICE_NO = device.CDEVICE_CODE;
                        details.CDEVICE_NAME = device.CDEVICE_NAME;
                    }
                    detailsList.Add(details);
                }
                var pData = await DBProvider.MainDB.Insertable(project).ExecuteCommandAsync();
                var dData = await DBProvider.MainDB.Insertable(detailsList).ExecuteCommandAsync();
                if (pData < 1)
                {
                    await DBProvider.MainDB.RollbackTranAsync();
                    rst.Success = false;
                    rst.Content = "新增失败";
                    return rst;
                }
                if (dData < 1)
                {
                    await DBProvider.MainDB.RollbackTranAsync();
                    rst.Success = false;
                    rst.Content = "新增失败";
                    return rst;
                }

                await DBProvider.MainDB.CommitTranAsync();
                rst.Success = true;
                rst.Content = "新增成功";
            }
            catch (Exception ex)
            {
                await DBProvider.MainDB.RollbackTranAsync();
                rst.Success = false;
                rst.Content = ex.Message;

            }
            return rst;
        }

        /// <summary>
        /// 查询保养计划
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetProjectListOld(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    RefAsync<int> totalCount = 0;
                    var data = await db.Queryable<TBL_EAM_AREA_MAINTENANCE_PROJECT, TBL_SYS_USER>((a, b) => new object[]
                    {
                        JoinType.Left,a.CPROJECT_PERSON==b.CUSER_NAME
                    })
                        .Where((a, b) => (SqlFunc.IsNull(a.CPROJECT_NAME, "") + SqlFunc.IsNull(a.CPROJECT_MONTH, "")).Contains(condition))
                        .Select((a, b) => new
                        {
                            a.CID,
                            a.CPROJECT_NAME,
                            CPROJECT_PERSON = b.CDISPLAY_NAME,
                            a.CPROJECT_MONTH,
                            a.CPROJECT_AREA_CID,
                            a.CASSET_MANAGER_NAME,
                            a.CASSET_MANAGER_STATUS,
                            a.CPRODUCT_DEPARTMENT,
                            a.CPRODUCT_DEPARTMENT_TIME,
                            a.CENGINEERING_DEPARTMENT,
                            a.CENGINEERING_DEPARTMENT_TIME,
                            a.CPLANNING_DEPARTMENT,
                            a.CPLANNING_DEPARTMENT_TIME,
                            a.CTOTAL_CHECK,
                            a.CMANAGER_NAME,
                            a.CMANAGER_CHECK_TIME,
                            a.CDATETIME_CREATED
                        })
                        .ToPageListAsync(pageIndex, pageSize, totalCount);
                    rst.Datas = data;
                    rst.TotalRows = totalCount;
                    rst.Success = true;
                    rst.Content = "查询成功";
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
        /// 查询保养计划
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetProjectList(string condition,DateTime? startDt,DateTime? endDt, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                startDt = startDt.HasValue ? new DateTime( startDt.Value.Year, startDt.Value.Month,1) : null;
                endDt = endDt.HasValue ? new DateTime(endDt.Value.Year, endDt.Value.Month, 1) : null;

                using (var db = DBProvider.MainDB)
                {
                    RefAsync<int> totalCount = 0;

                    var data = await db.Queryable<TBL_EAM_AREA_MAINTENANCE_PROJECT>()
                        .LeftJoin<TBL_SYS_USER>((a, b) => a.CPROJECT_PERSON == b.CUSER_NAME)
                        .LeftJoin<TBL_SYS_USER>((a, b, c) => a.CASSET_MANAGER_NAME == c.CUSER_NAME)
                        .LeftJoin<TBL_SYS_USER>((a, b, c, d) => a.CMANAGER_NAME == d.CUSER_NAME)
                        .Where((a, b) => (SqlFunc.IsNull(a.CPROJECT_NAME, "") + SqlFunc.IsNull(a.CPROJECT_MONTH, "")).Contains(condition))
                        .WhereIF(startDt.HasValue, (a, b, c, d) =>SqlFunc.ToDate( a.CPROJECT_MONTH+"-01")>= startDt.Value)
                        .WhereIF(startDt.HasValue, (a, b, c, d) => SqlFunc.ToDate(a.CPROJECT_MONTH + "-01") <= endDt.Value)
                        .OrderByDescending((a, b, c, d) =>a.CPROJECT_MONTH)
                        .OrderByDescending((a, b, c, d) => a.CID)
                        .Select((a, b, c, d) => new
                        {
                            a.CID,
                            a.CPROJECT_NAME,
                            CPROJECT_PERSON = b.CDISPLAY_NAME,
                            a.CPROJECT_MONTH,
                            a.CPROJECT_AREA_CID,
                            a.CASSET_MANAGER_NAME,
                            a.CASSET_MANAGER_STATUS,
                            a.CPRODUCT_DEPARTMENT,
                            a.CPRODUCT_DEPARTMENT_TIME,
                            a.CENGINEERING_DEPARTMENT,
                            a.CENGINEERING_DEPARTMENT_TIME,
                            a.CPLANNING_DEPARTMENT,
                            a.CPLANNING_DEPARTMENT_TIME,
                            a.CTOTAL_CHECK,
                            a.CMANAGER_NAME,
                            a.CMANAGER_CHECK_TIME,
                            a.CDATETIME_CREATED,
                            CASSET_MANAGER_PERSON = c.CDISPLAY_NAME,
                            CMANAGER_PERSON = d.CDISPLAY_NAME
                        })
                        .ToPageListAsync(pageIndex, pageSize, totalCount);
                    rst.Datas = data;
                    rst.TotalRows = totalCount;
                    rst.Success = true;
                    rst.Content = "查询成功";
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
        /// 查询保养计划详情
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetDetailsList(long cid)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var Data = await DBProvider.MainDB.Queryable<TBL_EAM_AREA_MAINTENANCE_DETAILS, TBL_EAM_AREA_DEVICE>((a, b) => new object[]
                {
                    JoinType.Left,a.CDEVICE_CID==b.CID
                })
                    .Select((a, b) => new TBL_EAM_AREA_MAINTENANCE_DETAILS
                    {
                        CID = a.CID,
                        CDEVICE_CID = a.CDEVICE_CID,
                        CMAINTENANCE_TIME = a.CMAINTENANCE_TIME,
                        CPROJECT_AREA_CID = a.CPROJECT_AREA_CID,
                        CPROJECT_CID = a.CPROJECT_CID,
                        CDAY = a.CDAY,
                        CMONTH = a.CMONTH,
                        CREAMARK = a.CREAMARK,
                        CDEVICE_NAME = SqlFunc.IsNullOrEmpty(b.CDEVICE_NAME)?a.CDEVICE_NAME:b.CDEVICE_NAME,
                         CDEVICE_NO= SqlFunc.IsNullOrEmpty(b.CDEVICE_CODE) ? a.CDEVICE_NO : b.CDEVICE_CODE
                    })
                    .Where(a => a.CPROJECT_CID == cid).ToListAsync();
                rst.Success = true;
                rst.Datas = Data;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 查询保养计划详情导出
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetDetailsListForExport(long cid)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var Data = await DBProvider.MainDB.Queryable<TBL_EAM_AREA_MAINTENANCE_DETAILS>()
                    .LeftJoin<TBL_EAM_AREA_DEVICE>((a, b) => a.CDEVICE_CID == b.CID)
                    .LeftJoin<TBL_BD_WC>((a, b, c) => a.CDEVICE_NO == c.CWC_NO)
                    .LeftJoin<TBL_BD_WC>((a, b, c, d) => c.CPARENT_WC_ID == d.CID || c.CPARENT == d.CID)
                    .Select((a, b, c, d) => new TBL_EAM_AREA_MAINTENANCE_DETAILS
                    {
                        CID = a.CID,
                        CDEVICE_CID = a.CDEVICE_CID,
                        CMAINTENANCE_TIME = a.CMAINTENANCE_TIME,
                        CPROJECT_AREA_CID = a.CPROJECT_AREA_CID,
                        CPROJECT_CID = a.CPROJECT_CID,
                        CDAY = a.CDAY,
                        CMONTH = a.CMONTH,
                        CREAMARK = a.CREAMARK,
                        CDEVICE_NAME = a.CDEVICE_NAME,
                        ParentDeviceName = d.CWC_NAME
                    })
                    .Where(a => a.CPROJECT_CID == cid).ToListAsync();

                List<Dictionary<string, object>> dicList = new List<Dictionary<string, object>>();

                var project = await DBProvider.MainDB.Queryable<TBL_EAM_AREA_MAINTENANCE_PROJECT>()
                            .LeftJoin<TBL_SYS_USER>((a, b) => a.CPROJECT_PERSON == b.CUSER_NAME)
                            .LeftJoin<TBL_SYS_USER>((a, b, c) => a.CASSET_MANAGER_NAME == c.CUSER_NAME)
                            .LeftJoin<TBL_SYS_USER>((a, b, c, d) => a.CMANAGER_NAME == d.CUSER_NAME)
                            .LeftJoin<TBL_SYS_USER>((a, b, c, d, e) => a.CPRODUCT_DEPARTMENT == e.CUSER_NAME)
                            .LeftJoin<TBL_SYS_USER>((a, b, c, d, e, f) => a.CENGINEERING_DEPARTMENT == f.CUSER_NAME)
                            .LeftJoin<TBL_SYS_USER>((a, b, c, d, e, f, g) => a.CPLANNING_DEPARTMENT == g.CUSER_NAME)
                            .Where((a, b) => a.CID == cid)
                            .Select((a, b, c, d, e, f, g) => new
                            {
                                //a.CID,
                                //a.CPROJECT_NAME,
                                CPROJECT_PERSON = b.CDISPLAY_NAME,
                                a.CDATETIME_CREATED,
                                //a.CPROJECT_MONTH,
                                //a.CPROJECT_AREA_CID,
                                a.CASSET_MANAGER_NAME,
                                CASSET_MANAGER_PERSON = c.CDISPLAY_NAME,
                                a.CASSET_MANAGER_TIME,
                                //a.CASSET_MANAGER_STATUS,
                                a.CPRODUCT_DEPARTMENT,
                                a.CPRODUCT_DEPARTMENT_TIME,
                                CPRODUCT_DEPARTMENT_PERSON = e.CDISPLAY_NAME,

                                a.CENGINEERING_DEPARTMENT,
                                a.CENGINEERING_DEPARTMENT_TIME,
                                CENGINEERING_DEPARTMENT_PERSON = f.CDISPLAY_NAME,

                                a.CPLANNING_DEPARTMENT,
                                a.CPLANNING_DEPARTMENT_TIME,
                                CPLANNING_DEPARTMENT_PERSON = g.CDISPLAY_NAME,
                                //a.CTOTAL_CHECK,
                                a.CMANAGER_NAME,
                                a.CMANAGER_CHECK_TIME,
                                CMANAGER_PERSON = d.CDISPLAY_NAME
                            }).FirstAsync();


                foreach (var item in Data)
                {
                    if (!string.IsNullOrWhiteSpace(item.ParentDeviceName))
                    {
                        item.ParentDeviceShortName = item.ParentDeviceName.Replace("车间", "");
                    }

                    if (item.CMAINTENANCE_TIME.HasValue)
                    {
                        item.CMAINTENANCE_TIME_STR = item.CMAINTENANCE_TIME.Value.ToString();
                        if (item.CMAINTENANCE_TIME_STR.Contains('.'))
                        {
                            if (item.CMAINTENANCE_TIME_STR.EndsWith('0'))
                            {
                                item.CMAINTENANCE_TIME_STR = item.CMAINTENANCE_TIME_STR.Substring(0, item.CMAINTENANCE_TIME_STR.Length - 1);
                            }
                            if (item.CMAINTENANCE_TIME_STR.EndsWith('0'))
                            {
                                item.CMAINTENANCE_TIME_STR = item.CMAINTENANCE_TIME_STR.Substring(0, item.CMAINTENANCE_TIME_STR.Length - 1);
                            }
                            if (item.CMAINTENANCE_TIME_STR.EndsWith('.'))
                            {
                                item.CMAINTENANCE_TIME_STR = item.CMAINTENANCE_TIME_STR.Substring(0, item.CMAINTENANCE_TIME_STR.Length - 1);
                            }
                        }
                        item.CMAINTENANCE_TIME_STR += "H";
                    }
                    else
                    {
                        item.CMAINTENANCE_TIME_STR = "";
                    }

                    Dictionary<string, object> dic = new Dictionary<string, object>();
                    dic.Add("CID", item.CID);
                    dic.Add("CDEVICE_CID", item.CDEVICE_CID);
                    dic.Add("CMAINTENANCE_TIME", item.CMAINTENANCE_TIME_STR);

                    dic.Add("CPROJECT_AREA_CID", item.CPROJECT_AREA_CID.HasValue ? item.CPROJECT_AREA_CID.Value.ToString() : "");
                    dic.Add("CPROJECT_CID", item.CPROJECT_CID.HasValue ? item.CPROJECT_CID.Value.ToString() : "");
                    dic.Add("CDAY", !string.IsNullOrWhiteSpace(item.CDAY) ? item.CDAY : "");

                    dic.Add("CMONTH", !string.IsNullOrWhiteSpace(item.CMONTH) ? item.CMONTH : "");
                    dic.Add("CREAMARK", !string.IsNullOrWhiteSpace(item.CREAMARK) ? item.CREAMARK.ToString() : "");
                    dic.Add("CDEVICE_NAME", !string.IsNullOrWhiteSpace(item.CDEVICE_NAME) ? item.CDEVICE_NAME.ToString() : "");
                    dic.Add("ParentDeviceShortName", !string.IsNullOrWhiteSpace(item.ParentDeviceShortName) ? item.ParentDeviceShortName : "");
                    dic.Add("ParentDeviceName", !string.IsNullOrWhiteSpace(item.ParentDeviceName) ? item.ParentDeviceName : "");

                    //dic.Add("CPROJECT_PERSON", !string.IsNullOrWhiteSpace(item.CPROJECT_PERSON) ? item.CPROJECT_PERSON : "");


                    if (project != null)
                    {
                        var CPROJECT_PERSON = "";
                        if (!string.IsNullOrWhiteSpace(project.CPROJECT_PERSON))
                        {
                            CPROJECT_PERSON = project.CPROJECT_PERSON;
                        }
                        dic.Add("CPROJECT_PERSON", CPROJECT_PERSON);
                        dic.Add("CPROJECT_CREATED", project.CDATETIME_CREATED.ToString("yyyy-MM-dd HH:mm:ss"));

                        var CASSET_MANAGER_PERSON = "";
                        if (!string.IsNullOrWhiteSpace(project.CASSET_MANAGER_PERSON))
                        {
                            CASSET_MANAGER_PERSON = project.CASSET_MANAGER_PERSON;
                        }
                        dic.Add("CASSET_MANAGER_PERSON", CASSET_MANAGER_PERSON);

                        var CASSET_MANAGER_TIME = "";
                        if (project.CASSET_MANAGER_TIME.HasValue)
                        {
                            CASSET_MANAGER_TIME = project.CASSET_MANAGER_TIME.Value.ToString("yyyy-MM-dd HH:mm:ss");
                        }
                        dic.Add("CASSET_MANAGER_TIME", CASSET_MANAGER_TIME);


                        //var CASSET_MANAGER_STATUS = "";
                        //if (!string.IsNullOrWhiteSpace(project.CASSET_MANAGER_STATUS))
                        //{
                        //    CASSET_MANAGER_STATUS = project.CASSET_MANAGER_STATUS;
                        //}
                        //dic.Add("CASSET_MANAGER_STATUS", CASSET_MANAGER_STATUS);

                        var CPRODUCT_DEPARTMENT_PERSON = "";
                        if (!string.IsNullOrWhiteSpace(project.CPRODUCT_DEPARTMENT_PERSON))
                        {
                            CPRODUCT_DEPARTMENT_PERSON = project.CPRODUCT_DEPARTMENT_PERSON;
                        }
                        dic.Add("CPRODUCT_DEPARTMENT_PERSON", CPRODUCT_DEPARTMENT_PERSON);


                        var CPRODUCT_DEPARTMENT_TIME = "";
                        if (project.CPRODUCT_DEPARTMENT_TIME.HasValue)
                        {
                            CPRODUCT_DEPARTMENT_TIME = project.CPRODUCT_DEPARTMENT_TIME.Value.ToString("yyyy-MM-dd HH:mm:ss");
                        }
                        dic.Add("CPRODUCT_DEPARTMENT_TIME", CPRODUCT_DEPARTMENT_TIME);

                        var CENGINEERING_DEPARTMENT_PERSON = "";
                        if (!string.IsNullOrWhiteSpace(project.CENGINEERING_DEPARTMENT_PERSON))
                        {
                            CENGINEERING_DEPARTMENT_PERSON = project.CENGINEERING_DEPARTMENT_PERSON;
                        }
                        dic.Add("CENGINEERING_DEPARTMENT_PERSON", CENGINEERING_DEPARTMENT_PERSON);

                        var CENGINEERING_DEPARTMENT_TIME = "";
                        if (project.CENGINEERING_DEPARTMENT_TIME.HasValue)
                        {
                            CENGINEERING_DEPARTMENT_TIME = project.CENGINEERING_DEPARTMENT_TIME.Value.ToString("yyyy-MM-dd HH:mm:ss");
                        }
                        dic.Add("CENGINEERING_DEPARTMENT_TIME", CENGINEERING_DEPARTMENT_TIME);


                        var CPLANNING_DEPARTMENT_PERSON = "";
                        if (!string.IsNullOrWhiteSpace(project.CPLANNING_DEPARTMENT_PERSON))
                        {
                            CPLANNING_DEPARTMENT_PERSON = project.CPLANNING_DEPARTMENT_PERSON;
                        }
                        dic.Add("CPLANNING_DEPARTMENT_PERSON", CPLANNING_DEPARTMENT_PERSON);

                        var CPLANNING_DEPARTMENT_TIME = "";
                        if (project.CPLANNING_DEPARTMENT_TIME.HasValue)
                        {
                            CPLANNING_DEPARTMENT_TIME = project.CPLANNING_DEPARTMENT_TIME.Value.ToString("yyyy-MM-dd HH:mm:ss");
                        }
                        dic.Add("CPLANNING_DEPARTMENT_TIME", CPLANNING_DEPARTMENT_TIME);

                        //var CTOTAL_CHECK = "";
                        //if (!string.IsNullOrWhiteSpace(project.CTOTAL_CHECK))
                        //{
                        //    CTOTAL_CHECK = project.CTOTAL_CHECK;
                        //}
                        //dic.Add("CTOTAL_CHECK", CTOTAL_CHECK);


                        var CMANAGER_PERSON = "";
                        if (!string.IsNullOrWhiteSpace(project.CMANAGER_PERSON))
                        {
                            CMANAGER_PERSON = project.CMANAGER_PERSON;
                        }
                        dic.Add("CMANAGER_PERSON", CMANAGER_PERSON);

                        var CMANAGER_CHECK_TIME = "";
                        if (project.CMANAGER_CHECK_TIME.HasValue)
                        {
                            CMANAGER_CHECK_TIME = project.CMANAGER_CHECK_TIME.Value.ToString("yyyy-MM-dd HH:mm:ss");
                        }
                        dic.Add("CMANAGER_CHECK_TIME", CMANAGER_CHECK_TIME);

                    }

                    DateTime dt = Convert.ToDateTime(item.CMONTH + "-01");
                    var days = DateTime.DaysInMonth(dt.Year, dt.Month);

                    for (int i = 1; i <= days; i++)
                    {
                        dic.Add($"CDAY_{i}", i + "" == item.CDAY ? "√" : "");
                    }
                    dicList.Add(dic);
                }

                rst.Success = true;
                rst.Datas = dicList;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 修改保养计划
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UpdateProject(ProjectDTO dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                await DBProvider.MainDB.BeginTranAsync();
                var ProjectData = await DBProvider.MainDB.Queryable<TBL_EAM_AREA_MAINTENANCE_PROJECT>().Where(n => n.CID == dto.Project.CID).FirstAsync();
                if (ProjectData == null)
                {
                    rst.Success = false;
                    rst.Content = "不存在该保养计划";
                    return rst;
                }
                if (ProjectData.CTOTAL_CHECK == 1)
                {
                    rst.Success = false;
                    rst.Content = "该保养计划已审核通过，不可修改！";
                    return rst;
                }
                ProjectData.CPROJECT_NAME = dto.Project.CPROJECT_NAME;
                ProjectData.CPROJECT_MONTH = dto.Project.CPROJECT_MONTH;
                ProjectData.CPROJECT_PERSON = dto.Project.CPROJECT_PERSON;
                ProjectData.CPROJECT_AREA_CID = dto.Project.CPROJECT_AREA_CID;

                List<TBL_EAM_AREA_MAINTENANCE_DETAILS> detailsList = new List<TBL_EAM_AREA_MAINTENANCE_DETAILS>();
                foreach (var item in dto.ProjectDetails)
                {
                    var details = await DBProvider.MainDB.Queryable<TBL_EAM_AREA_MAINTENANCE_DETAILS>().Where(n => n.CID == item.CID).FirstAsync();
                    details.CMAINTENANCE_TIME = item.CMAINTENANCE_TIME;
                    details.CPROJECT_AREA_CID = item.CPROJECT_AREA_CID;
                    details.CDAY = item.CDAY;
                    details.CMONTH = dto.Project.CPROJECT_MONTH;
                    details.CREAMARK = item.CREAMARK;

                    detailsList.Add(details);
                }
                var pData = await DBProvider.MainDB.Updateable(ProjectData).ExecuteCommandAsync();
                var dData = await DBProvider.MainDB.Updateable(detailsList).ExecuteCommandAsync();
                if (pData < 1)
                {
                    await DBProvider.MainDB.RollbackTranAsync();
                    rst.Success = false;
                    rst.Content = "修改失败";
                    return rst;
                }
                if (dData < 1)
                {
                    await DBProvider.MainDB.RollbackTranAsync();
                    rst.Success = false;
                    rst.Content = "修改失败";
                    return rst;
                }
                await DBProvider.MainDB.CommitTranAsync();
                rst.Success = true;
                rst.Content = "修改成功";
            }
            catch (Exception ex)
            {
                await DBProvider.MainDB.RollbackTranAsync();
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 删除维修计划的详情
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> DeleteProjectDetailsByCId(long cid)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var dData = await DBProvider.MainDB.Deleteable<TBL_EAM_AREA_MAINTENANCE_DETAILS>().Where(n => n.CID == cid).ExecuteCommandAsync();

                if (dData < 1)
                {
                    rst.Success = false;
                    rst.Content = "删除失败";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "删除成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;

            }
            return rst;
        }
        /// <summary>
        /// 删除维修计划
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> DeleteProjectByCId(long cid)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                await DBProvider.MainDB.BeginTranAsync();
                var pData = await DBProvider.MainDB.Deleteable<TBL_EAM_AREA_MAINTENANCE_PROJECT>().Where(n => n.CID == cid).ExecuteCommandAsync();
                if (pData < 1)
                {
                    await DBProvider.MainDB.RollbackTranAsync();
                    rst.Success = false;
                    rst.Content = "删除失败";
                    return rst;
                }

                var dData = await DBProvider.MainDB.Deleteable<TBL_EAM_AREA_MAINTENANCE_DETAILS>().Where(n => n.CPROJECT_CID == cid).ExecuteCommandAsync();
                if (dData < 1)
                {
                    await DBProvider.MainDB.RollbackTranAsync();
                    rst.Success = false;
                    rst.Content = "删除失败";
                    return rst;
                }
                await DBProvider.MainDB.CommitTranAsync();
                rst.Success = true;
                rst.Content = "删除成功";
            }
            catch (Exception ex)
            {
                await DBProvider.MainDB.RollbackTranAsync();
                rst.Success = false;
                rst.Content = ex.Message;

            }
            return rst;
        }
        /// <summary>
        /// 获取设备经理未审核数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GettAssetManagerProjectList(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    RefAsync<int> totalCount = 0;
                    var data = await db.Queryable<TBL_EAM_AREA_MAINTENANCE_PROJECT, TBL_SYS_USER>((a, b) => new object[]
                    {
                        JoinType.Left,a.CPROJECT_PERSON==b.CUSER_NAME
                    })
                        .Where((a, b) => (SqlFunc.IsNull(a.CPROJECT_NAME, "") + SqlFunc.IsNull(a.CPROJECT_MONTH, "")).Contains(condition))
                        .Where((a, b) => a.CASSET_MANAGER_STATUS == 0)
                        .Select((a, b) => new
                        {
                            a.CID,
                            a.CPROJECT_NAME,
                            CPROJECT_PERSON = b.CDISPLAY_NAME,
                            a.CPROJECT_MONTH,
                            a.CPROJECT_AREA_CID,
                            a.CASSET_MANAGER_NAME,
                            a.CASSET_MANAGER_STATUS,
                            a.CPRODUCT_DEPARTMENT,
                            a.CPRODUCT_DEPARTMENT_TIME,
                            a.CENGINEERING_DEPARTMENT,
                            a.CENGINEERING_DEPARTMENT_TIME,
                            a.CPLANNING_DEPARTMENT,
                            a.CPLANNING_DEPARTMENT_TIME,
                            a.CTOTAL_CHECK,
                            a.CMANAGER_NAME,
                            a.CMANAGER_CHECK_TIME
                        })
                        .ToPageListAsync(pageIndex, pageSize, totalCount);
                    rst.Datas = data;
                    rst.TotalRows = totalCount;
                    rst.Success = true;
                    rst.Content = "查询成功";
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
        /// 获取部门未会签的数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GettDepartmentalProjectList(string condition, int pageIndex, int pageSize, string departmental)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    RefAsync<int> totalCount = 0;
                    if (departmental == "生产部")
                    {
                        var data = await db.Queryable<TBL_EAM_AREA_MAINTENANCE_PROJECT, TBL_SYS_USER>((a, b) => new object[]
                        {
                             JoinType.Left,a.CPROJECT_PERSON==b.CUSER_NAME
                        })
                            .Where((a, b) => (SqlFunc.IsNull(a.CPROJECT_NAME, "") + SqlFunc.IsNull(a.CPROJECT_MONTH, "")).Contains(condition))
                            .Where((a, b) => a.CASSET_MANAGER_STATUS == 1)
                            .Where((a, b) => a.CPRODUCT_DEPARTMENT == null || a.CPRODUCT_DEPARTMENT == "")
                            .Select((a, b) => new
                            {
                                a.CID,
                                a.CPROJECT_NAME,
                                CPROJECT_PERSON = b.CDISPLAY_NAME,
                                a.CPROJECT_MONTH,
                                a.CPROJECT_AREA_CID,
                                a.CASSET_MANAGER_NAME,
                                a.CASSET_MANAGER_STATUS,
                                a.CPRODUCT_DEPARTMENT,
                                a.CPRODUCT_DEPARTMENT_TIME,
                                a.CENGINEERING_DEPARTMENT,
                                a.CENGINEERING_DEPARTMENT_TIME,
                                a.CPLANNING_DEPARTMENT,
                                a.CPLANNING_DEPARTMENT_TIME,
                                a.CTOTAL_CHECK,
                                a.CMANAGER_NAME,
                                a.CMANAGER_CHECK_TIME
                            })
                            .ToPageListAsync(pageIndex, pageSize, totalCount);
                        rst.Datas = data;
                        rst.TotalRows = totalCount;
                    }
                    if (departmental == "工艺部")
                    {
                        var data = await db.Queryable<TBL_EAM_AREA_MAINTENANCE_PROJECT, TBL_SYS_USER>((a, b) => new object[]
                        {
                             JoinType.Left,a.CPROJECT_PERSON==b.CUSER_NAME
                        })
                            .Where((a, b) => (SqlFunc.IsNull(a.CPROJECT_NAME, "") + SqlFunc.IsNull(a.CPROJECT_MONTH, "")).Contains(condition))
                            .Where((a, b) => a.CASSET_MANAGER_STATUS == 1)
                            .Where((a, b) => a.CENGINEERING_DEPARTMENT == null || a.CENGINEERING_DEPARTMENT == "")
                            .Select((a, b) => new
                            {
                                a.CID,
                                a.CPROJECT_NAME,
                                CPROJECT_PERSON = b.CDISPLAY_NAME,
                                a.CPROJECT_MONTH,
                                a.CPROJECT_AREA_CID,
                                a.CASSET_MANAGER_NAME,
                                a.CASSET_MANAGER_STATUS,
                                a.CPRODUCT_DEPARTMENT,
                                a.CPRODUCT_DEPARTMENT_TIME,
                                a.CENGINEERING_DEPARTMENT,
                                a.CENGINEERING_DEPARTMENT_TIME,
                                a.CPLANNING_DEPARTMENT,
                                a.CPLANNING_DEPARTMENT_TIME,
                                a.CTOTAL_CHECK,
                                a.CMANAGER_NAME,
                                a.CMANAGER_CHECK_TIME
                            })
                            .ToPageListAsync(pageIndex, pageSize, totalCount);
                        rst.Datas = data;
                        rst.TotalRows = totalCount;
                    }
                    if (departmental == "计划部")
                    {
                        var data = await db.Queryable<TBL_EAM_AREA_MAINTENANCE_PROJECT, TBL_SYS_USER>((a, b) => new object[]
                        {
                             JoinType.Left,a.CPROJECT_PERSON==b.CUSER_NAME
                        })
                            .Where((a, b) => (SqlFunc.IsNull(a.CPROJECT_NAME, "") + SqlFunc.IsNull(a.CPROJECT_MONTH, "")).Contains(condition))
                            .Where((a, b) => a.CASSET_MANAGER_STATUS == 1)
                            .Where((a, b) => a.CPLANNING_DEPARTMENT == null || a.CPLANNING_DEPARTMENT == "")
                            .Select((a, b) => new
                            {
                                a.CID,
                                a.CPROJECT_NAME,
                                CPROJECT_PERSON = b.CDISPLAY_NAME,
                                a.CPROJECT_MONTH,
                                a.CPROJECT_AREA_CID,
                                a.CASSET_MANAGER_NAME,
                                a.CASSET_MANAGER_STATUS,
                                a.CPRODUCT_DEPARTMENT,
                                a.CPRODUCT_DEPARTMENT_TIME,
                                a.CENGINEERING_DEPARTMENT,
                                a.CENGINEERING_DEPARTMENT_TIME,
                                a.CPLANNING_DEPARTMENT,
                                a.CPLANNING_DEPARTMENT_TIME,
                                a.CTOTAL_CHECK,
                                a.CMANAGER_NAME,
                                a.CMANAGER_CHECK_TIME
                            })
                            .ToPageListAsync(pageIndex, pageSize, totalCount);
                        rst.Datas = data;
                        rst.TotalRows = totalCount;
                    }

                    rst.Success = true;
                    rst.Content = "查询成功";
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
        /// 总经理获取未审核的数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GettCheckProjectList(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    RefAsync<int> totalCount = 0;

                    var data = await db.Queryable<TBL_EAM_AREA_MAINTENANCE_PROJECT, TBL_SYS_USER>((a, b) => new object[]
                    {
                         JoinType.Left,a.CPROJECT_PERSON==b.CUSER_NAME
                    })
                        .Where((a, b) => (SqlFunc.IsNull(a.CPROJECT_NAME, "") + SqlFunc.IsNull(a.CPROJECT_MONTH, "")).Contains(condition))
                        .Where((a, b) => a.CASSET_MANAGER_STATUS == 1 && a.CTOTAL_CHECK == 0)
                        .Where((a, b) => a.CPRODUCT_DEPARTMENT != null || a.CPRODUCT_DEPARTMENT != "")
                        .Where((a, b) => a.CPLANNING_DEPARTMENT != null || a.CPLANNING_DEPARTMENT != "")
                        .Where((a, b) => a.CENGINEERING_DEPARTMENT != null || a.CENGINEERING_DEPARTMENT != "")
                        .Select((a, b) => new
                        {
                            a.CID,
                            a.CPROJECT_NAME,
                            CPROJECT_PERSON = b.CDISPLAY_NAME,
                            a.CPROJECT_MONTH,
                            a.CPROJECT_AREA_CID,
                            a.CASSET_MANAGER_NAME,
                            a.CASSET_MANAGER_STATUS,
                            a.CPRODUCT_DEPARTMENT,
                            a.CPRODUCT_DEPARTMENT_TIME,
                            a.CENGINEERING_DEPARTMENT,
                            a.CENGINEERING_DEPARTMENT_TIME,
                            a.CPLANNING_DEPARTMENT,
                            a.CPLANNING_DEPARTMENT_TIME,
                            a.CTOTAL_CHECK,
                            a.CMANAGER_NAME,
                            a.CMANAGER_CHECK_TIME
                        })
                        .ToPageListAsync(pageIndex, pageSize, totalCount);
                    rst.Datas = data;
                    rst.TotalRows = totalCount;
                    rst.Success = true;
                    rst.Content = "查询成功";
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
        /// 设备经理审核
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AssetManagerCheck(CheckDTO info)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (info.Account.IsNullOrEmpty())
                {
                    rst.Success = false;
                    rst.Content = "账号不能为空";
                    return rst;
                }
                var pData = await DBProvider.MainDB.Queryable<TBL_EAM_AREA_MAINTENANCE_PROJECT>().Where(n => n.CID == info.CID).FirstAsync();
                if (pData == null)
                {
                    rst.Success = false;
                    rst.Content = "不存在该条记录，请刷新重试";
                    return rst;
                }
                pData.CASSET_MANAGER_STATUS = info.status;
                pData.CASSET_MANAGER_TIME = DateTime.Now;
                pData.CASSET_MANAGER_NAME = info.Account;
                pData.CASSET_MANAGER_REMARK = info.Remark;
                var Data = await DBProvider.MainDB.Updateable(pData).ExecuteCommandAsync();
                if (Data < 1)
                {
                    rst.Success = false;
                    rst.Content = "审核失败";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "提交成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 部门会签
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> DepartmentalCheck(CheckDTO info)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (info.Account.IsNullOrEmpty())
                {
                    rst.Success = false;
                    rst.Content = "账号不能为空";
                    return rst;
                }
                if (info.Department.IsNullOrEmpty())
                {
                    rst.Success = false;
                    rst.Content = "部门不能为空";
                    return rst;
                }
                var pData = await DBProvider.MainDB.Queryable<TBL_EAM_AREA_MAINTENANCE_PROJECT>().Where(n => n.CID == info.CID).FirstAsync();
                if (pData == null)
                {
                    rst.Success = false;
                    rst.Content = "不存在该条记录，请刷新重试";
                    return rst;
                }
                if (info.Department == "生产部")
                {
                    pData.CPRODUCT_DEPARTMENT = info.Account;
                    pData.CPRODUCT_DEPARTMENT_TIME = DateTime.Now;
                    pData.CPRODUCT_REMARK = info.Remark;
                }
                if (info.Department == "工艺部")
                {
                    pData.CENGINEERING_DEPARTMENT = info.Account;
                    pData.CENGINEERING_DEPARTMENT_TIME = DateTime.Now;
                    pData.CENGINEERING_DEPARTMENT_REMARK = info.Remark;
                }
                if (info.Department == "计划部")
                {
                    pData.CPLANNING_DEPARTMENT = info.Account;
                    pData.CPLANNING_DEPARTMENT_TIME = DateTime.Now;
                    pData.CPLANNING_DEPARTMENT_REMARK = info.Remark;
                }
                var Data = await DBProvider.MainDB.Updateable(pData).ExecuteCommandAsync();
                if (Data < 1)
                {
                    rst.Success = false;
                    rst.Content = "会签失败";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "会签成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;

            }
            return rst;
        }
        /// <summary>
        /// 最终审核
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> TotalCheck(CheckDTO info)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (info.Account.IsNullOrEmpty())
                {
                    rst.Success = false;
                    rst.Content = "账号不能为空";
                    return rst;
                }
                var pData = await DBProvider.MainDB.Queryable<TBL_EAM_AREA_MAINTENANCE_PROJECT>().Where(n => n.CID == info.CID).FirstAsync();
                if (pData == null)
                {
                    rst.Success = false;
                    rst.Content = "不存在该条记录，请刷新重试";
                    return rst;
                }

                await DBProvider.MainDB.BeginTranAsync();
                pData.CMANAGER_NAME = info.Account;
                pData.CMANAGER_CHECK_TIME = DateTime.Now;
                pData.CTOTAL_CHECK = info.status;
                var Data = await DBProvider.MainDB.Updateable(pData).ExecuteCommandAsync();
                if (Data < 1)
                {
                    rst.Success = false;
                    rst.Content = "审核失败";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "审核成功";
                ////生成任务
                //DBProvider.MainDB.Ado.UseStoredProcedure().ExecuteCommand("SP_EM_BY_GENERATE_TASK");

                #region 以代码的形式生成任务
                ////以代码的形式生产任务

                ////取出保养计划信息
                //var sql = $@"SELECT 
                //   [dbo].[FN_SYS_NEWID_BY_INDEX](ROW_NUMBER()over(order by newid() )) CHID, 
                //            b.CID CWC_ID, 
                //   f.CDEVICE_CODE CWC_NO, 
                //            b.CWC_NAME, 
                //            ISNULL(e.CPROCESS_NAME, '未配置') CPROCESS_NAME, 
                //            c.CID CTEMP_ID, 
                //            c.CTEMP_NO, 
                //            c.CTEMP_NAME, 
                //            c.CNEED_PZ_CONFIRM, 
                //            c.CREPORT_SHOW_KIND, 
                //            c.CTEMP_VERSION, 
                //   g.CMONTH, 
                //   g.CDAY, 
                //            CMAINTENANCE_START_TIME=f.CMAINTENANCE_START_TIME, 
                //   DATEDIFF(HOUR, 
                //       CONVERT(DATETIME, g.CMONTH + '-' + g.CDAY + ' 00:00:00'),
                //       CONVERT(DATETIME, g.CMONTH + '-' + g.CDAY + ' 23:59:59')
                //   ) AS FREQ_HOUR, 
                //   CONVERT(DATETIME, g.CMONTH + '-' + g.CDAY + ' 00:00:00')  ToTalStart, 
                //   CONVERT(DATETIME, g.CMONTH + '-' + g.CDAY + ' 23:59:59')  ToTalEnd, 
                //            DATEDIFF(HOUR, 
                //       CONVERT(DATETIME, g.CMONTH + '-' + g.CDAY + ' 00:00:00'),
                //       CONVERT(DATETIME, g.CMONTH + '-' + g.CDAY + ' 23:59:59')
                //   ) AS TotalHours 
                //      FROM TBL_EAM_EM_BY_TEMP_WC_LINK a 
                //            INNER JOIN TBL_BD_WC b ON a.CWC_ID = b.CID 
                //            INNER JOIN TBL_EAM_EM_TEMPLATE c ON a.CTEMP_ID = c.CID 
                //            LEFT JOIN TBL_BD_PROCESS e ON b.CPROCESS_ID = e.CID 
                //         INNER Join TBL_EAM_AREA_DEVICE f ON f.CDEVICE_CODE=b.CWC_NO 
                //      INner JOIN TBL_EAM_AREA_MAINTENANCE_DETAILS g ON g.CDEVICE_CID= f.CID 
                //      INNER JOIN TBL_EAM_AREA_MAINTENANCE_PROJECT h ON h.CID=g.CPROJECT_CID 
                //            WHERE b.CSTATE != 'D' and g.CDAY is not null and g.CDAY!='' and h.CID ={info.CID}";
                //var queryList = await DBProvider.MainDB.SqlQueryable<ByTask>(sql)
                //    .ToListAsync();

                //var tmpIdList = queryList.Select(e => e.CTEMP_ID)
                //    .Distinct()
                //    .ToList();

                //var wcIdList = queryList.Select(e => e.CWC_ID)
                //    .Distinct()
                //    .ToList();

                ////取出模版条目
                //List<TBL_EAM_EM_TEMPLATE_ITEMS> tmpItemList = DBProvider.MainDB.Queryable<TBL_EAM_EM_TEMPLATE_ITEMS>()
                //    .Where(e => tmpIdList.Contains(e.CTEMP_ID))
                //    .ToList();

                //var projectDate = Convert.ToDateTime(pData.CPROJECT_MONTH + "-01 00:00:00");

                ////取出同年同模版同设备信息
                //var existHeadList = DBProvider.MainDB.Queryable<TBL_EAM_EM_BY_INSPECTION_H>()
                //    .Where(e => e.CTASK_STAND_TIME_S.HasValue && e.CTASK_STAND_TIME_S.Value.Year == projectDate.Year)
                //    .Where(e => wcIdList.Contains(e.CWC_ID))
                //    .Where(e => tmpIdList.Contains(e.CTEMP_ID))
                //    .ToList();

                //List<TBL_EAM_EM_BY_INSPECTION_H> insertHeadList = new List<TBL_EAM_EM_BY_INSPECTION_H>();
                //List<TBL_EAM_EM_BY_INSPECTION_D> insertHeadDetailList = new List<TBL_EAM_EM_BY_INSPECTION_D>();
                //foreach (var item in queryList)
                //{
                //    var existHead = existHeadList.FirstOrDefault(e => e.CWC_NO == item.CWC_NO && e.CTEMP_ID == item.CTEMP_ID && e.CTASK_STAND_TIME_S.HasValue && e.CTASK_STAND_TIME_S.Value.Month == projectDate.Month);
                //    if (existHead != null)
                //    {
                //        continue;
                //    }

                //    var currentTmpItemList = tmpItemList.Where(e => e.CTEMP_ID == item.CTEMP_ID)
                //        .ToList();

                //    DateTime cmaintenanceStartDate = Convert.ToDateTime(item.CMAINTENANCE_START_TIME + " 01 00:00:00");

                //    int months = (projectDate.Year - cmaintenanceStartDate.Year) * 12 + projectDate.Month - cmaintenanceStartDate.Month;
                //    List<TBL_EAM_EM_TEMPLATE_ITEMS> tmpItemMatchList = new List<TBL_EAM_EM_TEMPLATE_ITEMS>();
                //    foreach (var currentTmpItem in currentTmpItemList)
                //    {
                //        var isMatch = false;
                //        switch (currentTmpItem.CITEM_FREQ)
                //        {
                //            case "1次/季":
                //                //1,2,3,4,5,6,7,8,9,10,11,12
                //                if (months >= 0 && months % 3 == 0)
                //                {
                //                    isMatch = true;
                //                }
                //                break;
                //            case "1次/年":
                //                if (months >= 0 && months % 12 == 0)
                //                {
                //                    isMatch = true;
                //                }
                //                break;
                //            case "2次/年":
                //                if (months >= 0 && months % 6 == 0)
                //                {
                //                    isMatch = true;
                //                }
                //                break;
                //            case "6次/年":
                //                if (months >= 0 && months % 2 == 0)
                //                {
                //                    isMatch = true;
                //                }
                //                break;
                //            case "1次/月":
                //            default:
                //                isMatch = true;
                //                break;
                //        }
                //        if (isMatch)
                //        {
                //            tmpItemMatchList.Add(currentTmpItem);
                //        }
                //    }
                //    //有待检明细
                //    if (tmpItemMatchList.Count > 0)
                //    {
                //        TBL_EAM_EM_BY_INSPECTION_H head = new TBL_EAM_EM_BY_INSPECTION_H()
                //        {
                //            CID = item.CHID,
                //            CTASK_NO = item.CHID.ToString(),
                //            CTASK_TYPE = "设备保养任务",
                //            CTASK_TAG = tmpItemMatchList[0].CITEM_FREQ + "->第1次",
                //            CTASK_STAND_TIME_S = item.ToTalStart,
                //            CTASK_STAND_TIME_E = item.ToTalEnd,
                //            CTASK_CREATED_TIME = DateTime.Now,
                //            CBASE_TASK_NO = item.CHID.ToString(),
                //            CTASK_STATUS = 0,
                //            CWC_ID = item.CWC_ID,
                //            CTEMP_ID = item.CTEMP_ID,
                //            CTEMP_NO = item.CTEMP_NO,
                //            CTEMP_NAME = item.CTEMP_NAME,
                //            CRESULT = "待检",
                //            CNEED_PZ_CONFIRM = item.CNEED_PZ_CONFIRM,
                //            CREPORT_SHOW_KIND = item.CREPORT_SHOW_KIND,
                //            CINSTANCE_ID = item.CTEMP_VERSION,
                //        };
                //        insertHeadList.Add(head);

                //        var detailList = (from m in tmpItemMatchList
                //                          select new TBL_EAM_EM_BY_INSPECTION_D
                //                          {
                //                              CID = YitIdHelper.NextId(),
                //                              CHID = head.CID,
                //                              CTEMP_ID = m.CTEMP_ID,
                //                              CITEM_ID = m.CID,
                //                              CITEM_NO = m.CITEM_NO,
                //                              CITEM_NAME = m.CITEM_NAME,
                //                              CITEM_DESC = m.CITEM_DESC,
                //                              CITEM_FREQ = m.CITEM_FREQ,
                //                              CSEQ = m.CSEQ,
                //                              CITEM_TAG = m.CITEM_TAG,
                //                              CDEFAULT_VALUE = m.CDEFAULT_VALUE,
                //                              CSTANDARD_VALUE = m.CSTANDARD_VALUE,
                //                              CALARM_MIN = m.CALARM_MIN,
                //                              CALARM_MAX = m.CALARM_MAX,
                //                              CWARM_MIN = m.CWARM_MIN,
                //                              CWARM_MAX = m.CWARM_MAX,
                //                              CLIST_SOURCE = m.CLIST_SOURCE,
                //                              CINPUT_TYPE = m.CINPUT_TYPE,
                //                              CUNIT = m.CUNIT,
                //                              CIS_SHOW_STANDARD = m.CIS_SHOW_STANDARD,
                //                              CIS_KEY_ITEM = m.CIS_KEY_ITEM,
                //                              CIS_MUST = m.CIS_MUST,
                //                              CIS_CHECK_RESULT = m.CIS_CHECK_RESULT,
                //                              CIS_REGULAR = m.CIS_REGULAR,
                //                              CREGULAR = m.CREGULAR,
                //                              CREGULAR_TIPS = m.CREGULAR_TIPS,
                //                              CIS_SERVICE_CHECK = m.CIS_SERVICE_CHECK,
                //                              CSERVICE = m.CSERVICE,
                //                              CIS_MUST_UPLOAD_IMG = m.CIS_MUST_UPLOAD_IMG,
                //                              CIS_SHOW_UPLOAD_IMG = m.CIS_SHOW_UPLOAD_IMG
                //                          }).ToList();

                //        insertHeadDetailList.AddRange(detailList);
                //    }
                //}
                //if (insertHeadDetailList.Count > 0)
                //{
                //    var insertHeadListCount = await DBProvider.MainDB.Insertable(insertHeadList).ExecuteCommandAsync();
                //    var insertHeadDetailListCount = await DBProvider.MainDB.Insertable(insertHeadDetailList).ExecuteCommandAsync();
                //    if (insertHeadListCount != insertHeadList.Count || insertHeadDetailListCount != insertHeadDetailList.Count)
                //    {
                //        await DBProvider.MainDB.RollbackTranAsync();
                //        rst.Success = false;
                //        rst.Content = "生成任务失败！";
                //        return rst;
                //    }
                //}
                var generateResult= await GenerateTaskByProjectId(pData.CID);
                if (generateResult.Success==false)
                {
                    throw new Exception(generateResult.Content);
                }
                #endregion
                await DBProvider.MainDB.CommitTranAsync();

            }
            catch (Exception ex)
            {
                await DBProvider.MainDB.RollbackTranAsync();
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 根据保养计划Id生成设备保养任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> GenerateTaskByProjectId(long projectId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var pData = await DBProvider.MainDB.Queryable<TBL_EAM_AREA_MAINTENANCE_PROJECT>().Where(n => n.CID == projectId).FirstAsync();
                if (pData == null)
                {
                    rst.Success = false;
                    rst.Content = "不存在该条记录，请刷新重试";
                    return rst;
                }

                if (pData.CTOTAL_CHECK!=1)
                {
                    rst.Success = false;
                    rst.Content = "计划尚未审核不能生成任务";
                    return rst;
                }

                await DBProvider.MainDB.BeginTranAsync();
                
                rst.Success = true;
                rst.Content = "生成成功";
                ////生成任务
                //DBProvider.MainDB.Ado.UseStoredProcedure().ExecuteCommand("SP_EM_BY_GENERATE_TASK");

                #region 以代码的形式生成任务
                //以代码的形式生产任务

                //取出保养计划信息
                var sql = $@"SELECT 
			                [dbo].[FN_SYS_NEWID_BY_INDEX](ROW_NUMBER()over(order by newid() )) CHID, 
                            b.CID CWC_ID, 
			                f.CDEVICE_CODE CWC_NO, 
                            b.CWC_NAME, 
                            ISNULL(e.CPROCESS_NAME, '未配置') CPROCESS_NAME, 
                            c.CID CTEMP_ID, 
                            c.CTEMP_NO, 
                            c.CTEMP_NAME, 
                            c.CNEED_PZ_CONFIRM, 
                            c.CREPORT_SHOW_KIND, 
                            c.CTEMP_VERSION, 
			                g.CMONTH, 
			                g.CDAY, 
                            CMAINTENANCE_START_TIME=f.CMAINTENANCE_START_TIME, 
			                DATEDIFF(HOUR, 
			                    CONVERT(DATETIME, g.CMONTH + '-' + g.CDAY + ' 00:00:00'),
			                    CONVERT(DATETIME, g.CMONTH + '-' + g.CDAY + ' 23:59:59')
			                ) AS FREQ_HOUR, 
			                CONVERT(DATETIME, g.CMONTH + '-' + g.CDAY + ' 00:00:00')  ToTalStart, 
			                CONVERT(DATETIME, g.CMONTH + '-' + g.CDAY + ' 23:59:59')  ToTalEnd, 
                            DATEDIFF(HOUR, 
			                    CONVERT(DATETIME, g.CMONTH + '-' + g.CDAY + ' 00:00:00'),
			                    CONVERT(DATETIME, g.CMONTH + '-' + g.CDAY + ' 23:59:59')
			                ) AS TotalHours 
		                    FROM TBL_EAM_EM_BY_TEMP_WC_LINK a 
                            INNER JOIN TBL_BD_WC b ON a.CWC_ID = b.CID 
                            INNER JOIN TBL_EAM_EM_TEMPLATE c ON a.CTEMP_ID = c.CID 
                            LEFT JOIN TBL_BD_PROCESS e ON b.CPROCESS_ID = e.CID 
	                        INNER Join TBL_EAM_AREA_DEVICE f ON f.CDEVICE_CODE=b.CWC_NO 
		                    INner JOIN TBL_EAM_AREA_MAINTENANCE_DETAILS g ON g.CDEVICE_CID= f.CID 
		                    INNER JOIN TBL_EAM_AREA_MAINTENANCE_PROJECT h ON h.CID=g.CPROJECT_CID 
                            WHERE b.CSTATE != 'D' and g.CDAY is not null and g.CDAY!='' and h.CID ={projectId}";
                var queryList = await DBProvider.MainDB.SqlQueryable<ByTask>(sql)
                    .ToListAsync();

                var tmpIdList = queryList.Select(e => e.CTEMP_ID)
                    .Distinct()
                    .ToList();

                var wcIdList = queryList.Select(e => e.CWC_ID)
                    .Distinct()
                    .ToList();

                //取出模版条目
                List<TBL_EAM_EM_TEMPLATE_ITEMS> tmpItemList = DBProvider.MainDB.Queryable<TBL_EAM_EM_TEMPLATE_ITEMS>()
                    .Where(e => tmpIdList.Contains(e.CTEMP_ID))
                    .ToList();

                var projectDate = Convert.ToDateTime(pData.CPROJECT_MONTH + "-01 00:00:00");

                //取出同年同模版同设备信息
                var existHeadList = DBProvider.MainDB.Queryable<TBL_EAM_EM_BY_INSPECTION_H>()
                    .Where(e => e.CTASK_STAND_TIME_S.HasValue && e.CTASK_STAND_TIME_S.Value.Year == projectDate.Year)
                    .Where(e => wcIdList.Contains(e.CWC_ID))
                    .Where(e => tmpIdList.Contains(e.CTEMP_ID))
                    .ToList();
                var existHeadIdList = existHeadList.Select(e => e.CID).ToList();
                var existDetaiList = DBProvider.MainDB.Queryable<TBL_EAM_EM_BY_INSPECTION_D>()
                    .Where(e => existHeadIdList.Contains(e.CHID))
                    .ToList();

                List<TBL_EAM_EM_BY_INSPECTION_H> insertHeadList = new List<TBL_EAM_EM_BY_INSPECTION_H>();
                List<TBL_EAM_EM_BY_INSPECTION_D> insertHeadDetailList = new List<TBL_EAM_EM_BY_INSPECTION_D>();
                foreach (var item in queryList)
                {
                    DateTime cmaintenanceStartDate = Convert.ToDateTime(item.CMAINTENANCE_START_TIME + " 01 00:00:00");

                    int months = (projectDate.Year - cmaintenanceStartDate.Year) * 12 + projectDate.Month - cmaintenanceStartDate.Month;
                    //List<TBL_EAM_EM_TEMPLATE_ITEMS> tmpItemMatchList = new List<TBL_EAM_EM_TEMPLATE_ITEMS>();

                    var currentTmpItemList = tmpItemList.Where(e => e.CTEMP_ID == item.CTEMP_ID)
                        .ToList();

                    var itemFreqGroup = currentTmpItemList.GroupBy(e => e.CITEM_FREQ)
                        .ToList();
                    foreach (var itemFreq in itemFreqGroup)
                    {
                        var head = existHeadList.FirstOrDefault(e => e.CWC_ID == item.CWC_ID && e.CTEMP_ID == item.CTEMP_ID && e.CTASK_STAND_TIME_S.HasValue && e.CTASK_STAND_TIME_S.Value.Month == projectDate.Month && e.CTASK_TAG.Contains(itemFreq.Key));

                        var hId = YitIdHelper.NextId();

                        if (head == null)
                        {
                            head = new TBL_EAM_EM_BY_INSPECTION_H()
                            {
                                CID = hId,
                                CTASK_NO = hId.ToString(),
                                CTASK_TYPE = "设备保养任务",
                                CTASK_TAG = itemFreq.Key + "->第1次",
                                CTASK_STAND_TIME_S = item.ToTalStart,
                                CTASK_STAND_TIME_E = item.ToTalEnd,
                                CTASK_CREATED_TIME = DateTime.Now,
                                CBASE_TASK_NO = hId.ToString(),
                                CTASK_STATUS = 0,
                                CWC_ID = item.CWC_ID,
                                CTEMP_ID = item.CTEMP_ID,
                                CTEMP_NO = item.CTEMP_NO,
                                CTEMP_NAME = item.CTEMP_NAME,
                                CRESULT = "待检",
                                CNEED_PZ_CONFIRM = item.CNEED_PZ_CONFIRM,
                                CREPORT_SHOW_KIND = item.CREPORT_SHOW_KIND,
                                CINSTANCE_ID = item.CTEMP_VERSION,
                            };
                        }

                        foreach (var tmpItem in itemFreq.ToList())
                        {
                            var existDetai = (from h in existHeadList
                                              join d in existDetaiList
                                              on h.CID equals d.CHID
                                              where h.CWC_ID == item.CWC_ID
                                              && h.CTEMP_ID == item.CTEMP_ID
                                              && h.CTASK_STAND_TIME_S.HasValue
                                              && h.CTASK_STAND_TIME_S.Value.Month == projectDate.Month
                                              && d.CITEM_ID == tmpItem.CID
                                              select d).FirstOrDefault();
                            //没有加入
                            if (existDetai == null)
                            {
                                var isMatch = false;
                                switch (itemFreq.Key)
                                {
                                    case "1次/季":
                                        //1,2,3,4,5,6,7,8,9,10,11,12
                                        if (months >= 0 && months % 3 == 0)
                                        {
                                            isMatch = true;
                                        }
                                        break;
                                    case "1次/年":
                                        if (months >= 0 && months % 12 == 0)
                                        {
                                            isMatch = true;
                                        }
                                        break;
                                    case "2次/年":
                                        if (months >= 0 && months % 6 == 0)
                                        {
                                            isMatch = true;
                                        }
                                        break;
                                    case "6次/年":
                                        if (months >= 0 && months % 2 == 0)
                                        {
                                            isMatch = true;
                                        }
                                        break;
                                    case "1次/月":
                                    default:
                                        isMatch = true;
                                        break;
                                }
                                if (isMatch)
                                {
                                    if (!insertHeadList.Any(e => e.CID == head.CID) && !existHeadList.Any(e => e.CID == head.CID))
                                    {
                                        insertHeadList.Add(head);
                                    }
                                    insertHeadDetailList.Add(new TBL_EAM_EM_BY_INSPECTION_D
                                    {
                                        CID = YitIdHelper.NextId(),
                                        CHID = head.CID,
                                        CTEMP_ID = tmpItem.CTEMP_ID,
                                        CITEM_ID = tmpItem.CID,
                                        CITEM_NO = tmpItem.CITEM_NO,
                                        CITEM_NAME = tmpItem.CITEM_NAME,
                                        CITEM_DESC = tmpItem.CITEM_DESC,
                                        CITEM_FREQ = tmpItem.CITEM_FREQ,
                                        CSEQ = tmpItem.CSEQ,
                                        CITEM_TAG = tmpItem.CITEM_TAG,
                                        CDEFAULT_VALUE = tmpItem.CDEFAULT_VALUE,
                                        CSTANDARD_VALUE = tmpItem.CSTANDARD_VALUE,
                                        CALARM_MIN = tmpItem.CALARM_MIN,
                                        CALARM_MAX = tmpItem.CALARM_MAX,
                                        CWARM_MIN = tmpItem.CWARM_MIN,
                                        CWARM_MAX = tmpItem.CWARM_MAX,
                                        CLIST_SOURCE = tmpItem.CLIST_SOURCE,
                                        CINPUT_TYPE = tmpItem.CINPUT_TYPE,
                                        CUNIT = tmpItem.CUNIT,
                                        CIS_SHOW_STANDARD = tmpItem.CIS_SHOW_STANDARD,
                                        CIS_KEY_ITEM = tmpItem.CIS_KEY_ITEM,
                                        CIS_MUST = tmpItem.CIS_MUST,
                                        CIS_CHECK_RESULT = tmpItem.CIS_CHECK_RESULT,
                                        CIS_REGULAR = tmpItem.CIS_REGULAR,
                                        CREGULAR = tmpItem.CREGULAR,
                                        CREGULAR_TIPS = tmpItem.CREGULAR_TIPS,
                                        CIS_SERVICE_CHECK = tmpItem.CIS_SERVICE_CHECK,
                                        CSERVICE = tmpItem.CSERVICE,
                                        CIS_MUST_UPLOAD_IMG = tmpItem.CIS_MUST_UPLOAD_IMG,
                                        CIS_SHOW_UPLOAD_IMG = tmpItem.CIS_SHOW_UPLOAD_IMG
                                    });
                                }
                            }
                        }

                    }

                }
                if (insertHeadDetailList.Count > 0)
                {
                    var insertHeadListCount = 0;
                    if (insertHeadList.Count > 0)
                    {
                        insertHeadListCount = await DBProvider.MainDB.Insertable(insertHeadList).ExecuteCommandAsync();
                    }

                    var insertHeadDetailListCount = await DBProvider.MainDB.Insertable(insertHeadDetailList).ExecuteCommandAsync();
                    if (insertHeadListCount != insertHeadList.Count || insertHeadDetailListCount != insertHeadDetailList.Count)
                    {
                        await DBProvider.MainDB.RollbackTranAsync();
                        rst.Success = false;
                        rst.Content = "生成任务失败！";
                        return rst;
                    }
                }
                #endregion
                await DBProvider.MainDB.CommitTranAsync();

            }
            catch (Exception ex)
            {
                await DBProvider.MainDB.RollbackTranAsync();
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
    }
}
