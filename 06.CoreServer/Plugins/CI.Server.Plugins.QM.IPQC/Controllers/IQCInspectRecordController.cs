using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.Domain.IServices.Storage;
using CI.Server.Infrastructure.Domain.Services.Storage;
using CI.Server.Infrastructure.Dto;
using CI.Server.Plugins.QM.IPQC.DTO;
using CI.Server.Plugins.QM.IPQC.Models;
using CI.Server.Plugins.QM.IPQC.Utils;
using Elasticsearch.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Primitives;
using Microsoft.IdentityModel.Tokens;
using Nest;
using NetTaste;
using NPOI.SS.Formula.Functions;
using NPOI.Util;
using SharpYaml;
using SqlSugar;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.QM.IPQC
{
    [Route("api/qm/iqc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "IQC")]
    public class IQCInspectRecordController : BaseRepository<TBL_IQC_INSPECTION_RECORD>
    {
        private readonly IStorageService _storageService;
        //private readonly 
        public IQCInspectRecordController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory, IStorageService storageService) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
            _storageService = storageService;
        }


        /// <summary>
        /// 去掉字符串中的非数字
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private static string RemoveNotNumber(string key)
        {
            return System.Text.RegularExpressions.Regex.Replace(key, @"[^\d]*", "");
        }

        /// <summary>
        /// 新增IQC检验数据
        /// </summary>
        /// <param name="iQCInfoDTO"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveData(IQCInfoDTO iQCInfoDTO)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                #region 数据验证
                string user = iQCInfoDTO.InspectInfo.CINSPECT_USER_NAME.Trim();

                if (string.IsNullOrEmpty(user))
                {
                    rst.Success = false;
                    rst.Content = "员工姓名不能为空，保存失败";
                    return rst;
                }
                if (iQCInfoDTO.InspectInfo.CTEMPLATE_TYPE != "5")
                {
                    if (string.IsNullOrEmpty(iQCInfoDTO.InspectInfo.CMATERIAL))
                    {
                        rst.Success = false;
                        rst.Content = "物料不能为空，保存失败";
                        return rst;
                    }
                    if (string.IsNullOrEmpty(iQCInfoDTO.InspectInfo.CSUPPLIER))
                    {
                        rst.Success = false;
                        rst.Content = "供应商不能为空，保存失败";
                        return rst;
                    }
                    if (string.IsNullOrEmpty(iQCInfoDTO.InspectInfo.CSPEC))
                    {
                        rst.Success = false;
                        rst.Content = "规格不能为空，保存失败";
                        return rst;
                    }
                    if (string.IsNullOrEmpty(iQCInfoDTO.InspectInfo.CQUANTITY))
                    {
                        rst.Success = false;
                        rst.Content = "数量不能为空，保存失败";
                        return rst;
                    }
                    if (string.IsNullOrEmpty(iQCInfoDTO.InspectInfo.CBATCH_NO))
                    {
                        rst.Success = false;
                        rst.Content = "批次号不能为空，保存失败";
                        return rst;
                    }
                }
                #endregion
                List<TBL_IQC_INSPECTION_RECORD> inspectRecordList = new List<TBL_IQC_INSPECTION_RECORD>();
                List<TBL_IQC_INSPECTION_RECORD_ITEM> inspectRecordItemList = new List<TBL_IQC_INSPECTION_RECORD_ITEM>();

                DateTime dt = DateTime.Now;
                long id = YitIdHelper.NextId();
                TBL_IQC_INSPECTION_RECORD inspectRecord = new TBL_IQC_INSPECTION_RECORD
                {
                    CID = id,
                    CMATERIAL = iQCInfoDTO.InspectInfo.CMATERIAL,
                    CSPEC = iQCInfoDTO.InspectInfo.CSPEC,
                    CINCOMING_DATE = iQCInfoDTO.InspectInfo.CINCOMING_DATE,
                    CSUPPLIER = iQCInfoDTO.InspectInfo.CSUPPLIER,
                    CQUANTITY = iQCInfoDTO.InspectInfo.CQUANTITY,
                    CBATCH_NO = iQCInfoDTO.InspectInfo.CBATCH_NO,
                    CINSPECT_TIME = dt,
                    CINSPECT_USER_NAME = iQCInfoDTO.InspectInfo.CINSPECT_USER_NAME,
                    CSTATUS = 1,
                    CRESULT = iQCInfoDTO.InspectInfo.CRESULT,
                    CTEMPLATE_TYPE = iQCInfoDTO.InspectInfo.CTEMPLATE_TYPE,
                    CTEMPERATURE = iQCInfoDTO.InspectInfo.CTEMPERATURE,
                    CHUMIDITY = iQCInfoDTO.InspectInfo.CHUMIDITY,
                };
                inspectRecordList.Add(inspectRecord);

                foreach (var item in iQCInfoDTO.InspectItems)
                {
                    TBL_IQC_INSPECTION_RECORD_ITEM itemlist = new TBL_IQC_INSPECTION_RECORD_ITEM
                    {
                        CINSPECTION_ITEM = item.CINSPECTION_ITEM,
                        CSPECIFICATION = item.CSPECIFICATION,
                        CSAMPLE_SIZE = item.CSAMPLE_SIZE,//抽样数量
                        CRESULT = item.CRESULT,
                        CQUALIFIED = item.CQUALIFIED,
                        UNCQUALIFIED = item.UNCQUALIFIED,
                        CTEST_EQUIPMENT = item.CTEST_EQUIPMENT,
                        CUCONFORMITY_RATE = item.CUCONFORMITY_RATE,
                        CRECORD_CID = id,
                        CINSPECT_DATE = dt
                    };
                    inspectRecordItemList.Add(itemlist);
                }

                //保存附件
                List<TBL_IQC_ATTACHES> attaches = new List<TBL_IQC_ATTACHES>();
                if (iQCInfoDTO.InspectInfo.AttachList?.Count > 0)
                {
                    foreach (var item in iQCInfoDTO.InspectInfo.AttachList)
                    {
                        TBL_IQC_ATTACHES att = new TBL_IQC_ATTACHES()
                        {
                            CPATH = item.CPATH,
                            CBID = id,
                        };
                        attaches.Add(att);
                    }
                }
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        NDB.BeginTran();
                        var hadd = await NDB.Insertable<TBL_IQC_INSPECTION_RECORD>(inspectRecordList).ExecuteCommandAsync();
                        if (hadd < 0)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "IQC检验主表新增失败，已回滚！";
                            return rst;
                        }
                        var dadd = await NDB.Insertable<TBL_IQC_INSPECTION_RECORD_ITEM>(inspectRecordItemList).ExecuteCommandAsync();
                        if (dadd < 0)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "IQC检验项目表新增失败，已回滚！";
                            return rst;
                        }
                        if (attaches.Count() > 0)
                        {
                            var tadd = await NDB.Insertable<TBL_IQC_ATTACHES>(attaches).ExecuteCommandAsync();
                            if (tadd < 0)
                            {
                                NDB.RollbackTran();
                                rst.Success = false;
                                rst.Content = "IQC附件新增失败，已回滚！";
                                return rst;
                            }
                        }

                        rst.Success = true;
                        rst.Content = $"保存成功";
                        NDB.CommitTran();
                    }
                    catch (Exception ex)
                    {
                        NDB.RollbackTran();
                        rst.Success = false;
                        rst.Content = ex.Message;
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
        /// 查询主表
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="startDt"></param>
        /// <param name="endDt"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="status"></param>
        /// <param name="temType"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetIQCData(string condition, DateTime startDt, DateTime endDt, int pageIndex, int pageSize, int? status, string? temType, string result)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_IQC_INSPECTION_RECORD>()
                    .WhereIF(condition != "",
                    a => (SqlFunc.IsNull(a.CMATERIAL, "")
                     + SqlFunc.IsNull(a.CSPEC, "")
                    + SqlFunc.IsNull(a.CSUPPLIER, "")
                    + SqlFunc.IsNull(a.CBATCH_NO, "")
                    )
                    .Contains(condition))
                    .Where(a => a.CSTATE == "A" && a.CINSPECT_TIME >= startDt && a.CINSPECT_TIME <= endDt)
                    .WhereIF(status != null, a => a.CSTATUS == status)
                    .WhereIF(!temType.IsNullOrEmpty(), a => a.CTEMPLATE_TYPE == temType)
                    .WhereIF(!result.IsNullOrEmpty(), a => a.CRESULT == result)
                    .Select(a => new TBL_IQC_INSPECTION_RECORD
                    {
                        CID = a.CID,
                        CMATERIAL = a.CMATERIAL,
                        CSPEC = a.CSPEC,
                        CINCOMING_DATE = a.CINCOMING_DATE,
                        CSUPPLIER = a.CSUPPLIER,
                        CQUANTITY = a.CQUANTITY,
                        CBATCH_NO = a.CBATCH_NO,
                        CINSPECT_TIME = a.CINSPECT_TIME,
                        CINSPECT_USER_NAME = a.CINSPECT_USER_NAME,
                        STATUS = SqlFunc.IIF(a.CSTATUS == 0, "无需审核", SqlFunc.IIF(a.CSTATUS == 1, "待审核", "已审核")),
                        CAPPROVED_USER_NAME = a.CAPPROVED_USER_NAME,
                        CAPPROVED_TIME = a.CAPPROVED_TIME,
                        CRESULT = a.CRESULT,
                        CTEMPERATURE = a.CTEMPERATURE,
                        CHUMIDITY = a.CHUMIDITY,
                        TEMPLATE_NAME = SqlFunc.IF(a.CTEMPLATE_TYPE == "0")
                                                .Return("IQC检验报告")
                                                .ElseIF(a.CTEMPLATE_TYPE == "1")
                                                .Return("IQC PP 检验报告")
                                                .ElseIF(a.CTEMPLATE_TYPE == "2")
                                                .Return("IQC板材检验报告")
                                                .ElseIF(a.CTEMPLATE_TYPE == "3")
                                                .Return("IQC油墨检查报告")
                                                .ElseIF(a.CTEMPLATE_TYPE == "4")
                                                .Return("IQC钻咀/槽刀/锣刀检验报告")
                                                .ElseIF(a.CTEMPLATE_TYPE == "5")
                                                .Return("翻磨钻咀/锣刀检查报告")
                                                .ElseIF(a.CTEMPLATE_TYPE == "6")
                                                .Return("IQC 铜箔检验报告")
                                                .ElseIF(a.CTEMPLATE_TYPE == "7")
                                                .Return("IQC 垫板检验报告")
                                                .End("未命名的模板")
                    })
                    .OrderBy(a => a.CINSPECT_TIME, SqlSugar.OrderByType.Desc)
                    .ToPageListAsync(pageIndex, pageSize, totalCount);
                rst.Success = true;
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
        /// 根据主表CID查询IQC详情
        /// </summary>
        /// <param name="CID"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetIQCInfoList(long CID)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_IQC_INSPECTION_RECORD_ITEM>()
                    .Where(a => a.CRECORD_CID == CID)
                    .ToListAsync();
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
        /// 获取需要修改的数据
        /// </summary>
        /// <param name="CID"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetModificationData(long CID)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //主表
                var datas = await DBProvider.MainDB.Queryable<TBL_IQC_INSPECTION_RECORD>().Where(n => n.CID == CID)
                     .Select(a => new TBL_IQC_INSPECTION_RECORD
                     {
                         CID = a.CID,
                         CMATERIAL = a.CMATERIAL,
                         CSPEC = a.CSPEC,
                         CINCOMING_DATE = a.CINCOMING_DATE,
                         CSUPPLIER = a.CSUPPLIER,
                         CQUANTITY = a.CQUANTITY,
                         CBATCH_NO = a.CBATCH_NO,
                         CINSPECT_TIME = a.CINSPECT_TIME,
                         CINSPECT_USER_NAME = a.CINSPECT_USER_NAME,
                         STATUS = SqlFunc.IIF(a.CSTATUS == 0, "无需审核", SqlFunc.IIF(a.CSTATUS == 1, "待审核", "已审核")),
                         CAPPROVED_USER_NAME = a.CAPPROVED_USER_NAME,
                         CAPPROVED_TIME = a.CAPPROVED_TIME,
                         CRESULT = a.CRESULT,
                         CTEMPERATURE = a.CTEMPERATURE,
                         CHUMIDITY = a.CHUMIDITY,
                         TEMPLATE_NAME = SqlFunc.IF(a.CTEMPLATE_TYPE == "0")
                                                .Return("IQC检验报告")
                                                .ElseIF(a.CTEMPLATE_TYPE == "1")
                                                .Return("IQC PP 检验报告")
                                                .ElseIF(a.CTEMPLATE_TYPE == "2")
                                                .Return("IQC板材检验报告")
                                                .ElseIF(a.CTEMPLATE_TYPE == "3")
                                                .Return("IQC油墨检查报告")
                                                .ElseIF(a.CTEMPLATE_TYPE == "4")
                                                .Return("IQC钻咀/槽刀/锣刀检验报告")
                                                .ElseIF(a.CTEMPLATE_TYPE == "5")
                                                .Return("翻磨钻咀/锣刀检查报告")
                                                .ElseIF(a.CTEMPLATE_TYPE == "6")
                                                .Return("IQC 铜箔检验报告")
                                                .ElseIF(a.CTEMPLATE_TYPE == "7")
                                                .Return("IQC 垫板检验报告")
                                                .End("未知模板")
                     })
                    .FirstAsync();
                if (datas == null)
                {
                    rst.Success = false;
                    rst.Content = "不存在该条数据！请重试";
                    return rst;
                }
                //详情
                var datasItem = await DBProvider.MainDB.Queryable<TBL_IQC_INSPECTION_RECORD_ITEM>().Where(n => n.CRECORD_CID == CID).ToListAsync();
                //附件
                var att = await DBProvider.MainDB.Queryable<TBL_IQC_ATTACHES>().Where(n => n.CBID == CID).ToListAsync();
                datas.AttachList = att;
                IQCInfoDTO DTO = new IQCInfoDTO();
                DTO.InspectInfo = datas;
                DTO.InspectItems = datasItem;

                rst.Success = true;
                rst.Datas = DTO;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// IQC检验记录修改
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> UpdateIQCData(IQCInfoDTO iQCInfoDTO)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                #region 数据验证
                string user = iQCInfoDTO.InspectInfo.CINSPECT_USER_NAME.Trim();

                if (string.IsNullOrEmpty(user))
                {
                    rst.Success = false;
                    rst.Content = "员工姓名不能为空，保存失败";
                    return rst;
                }
                if (iQCInfoDTO.InspectInfo.CTEMPLATE_TYPE != "5")
                {
                    if (string.IsNullOrEmpty(iQCInfoDTO.InspectInfo.CMATERIAL))
                    {
                        rst.Success = false;
                        rst.Content = "物料不能为空，保存失败";
                        return rst;
                    }
                    if (string.IsNullOrEmpty(iQCInfoDTO.InspectInfo.CSUPPLIER))
                    {
                        rst.Success = false;
                        rst.Content = "供应商不能为空，保存失败";
                        return rst;
                    }
                    if (string.IsNullOrEmpty(iQCInfoDTO.InspectInfo.CSPEC))
                    {
                        rst.Success = false;
                        rst.Content = "规格不能为空，保存失败";
                        return rst;
                    }
                    if (string.IsNullOrEmpty(iQCInfoDTO.InspectInfo.CQUANTITY))
                    {
                        rst.Success = false;
                        rst.Content = "数量不能为空，保存失败";
                        return rst;
                    }
                    if (string.IsNullOrEmpty(iQCInfoDTO.InspectInfo.CBATCH_NO))
                    {
                        rst.Success = false;
                        rst.Content = "批次号不能为空，保存失败";
                        return rst;
                    }
                }

                #endregion
                List<TBL_IQC_INSPECTION_RECORD> inspectRecordList = new List<TBL_IQC_INSPECTION_RECORD>();
                List<TBL_IQC_INSPECTION_RECORD_ITEM> inspectRecordItemList = new List<TBL_IQC_INSPECTION_RECORD_ITEM>();
                List<TBL_IQC_ATTACHES> attaches = new List<TBL_IQC_ATTACHES>();
                TBL_IQC_INSPECTION_RECORD inspectRecord = await DBProvider.MainDB.Queryable<TBL_IQC_INSPECTION_RECORD>().Where(n => n.CID == iQCInfoDTO.InspectInfo.CID).FirstAsync();
                if (inspectRecord == null)
                {
                    rst.Success = false;
                    rst.Content = "修改的数据不存在！请刷新重试！";
                    return rst;
                }
                DateTime dt = DateTime.Now;
                inspectRecord.CID = iQCInfoDTO.InspectInfo.CID;
                inspectRecord.CMATERIAL = iQCInfoDTO.InspectInfo.CMATERIAL;
                inspectRecord.CSPEC = iQCInfoDTO.InspectInfo.CSPEC;
                inspectRecord.CINCOMING_DATE = iQCInfoDTO.InspectInfo.CINCOMING_DATE;
                inspectRecord.CSUPPLIER = iQCInfoDTO.InspectInfo.CSUPPLIER;
                inspectRecord.CQUANTITY = iQCInfoDTO.InspectInfo.CQUANTITY;
                inspectRecord.CBATCH_NO = iQCInfoDTO.InspectInfo.CBATCH_NO;
                inspectRecord.CDATETIME_MODIFIED = dt;
                inspectRecord.CINSPECT_TIME = dt;
                inspectRecord.CINSPECT_USER_NAME = iQCInfoDTO.InspectInfo.CINSPECT_USER_NAME;
                inspectRecord.CSTATUS = 1;
                inspectRecord.CRESULT = iQCInfoDTO.InspectInfo.CRESULT;
                // CTEMPLATE_TYPE = iQCInfoDTO.InspectInfo.CTEMPLATE_TYPE,
                inspectRecord.CTEMPERATURE = iQCInfoDTO.InspectInfo.CTEMPERATURE;
                inspectRecord.CHUMIDITY = iQCInfoDTO.InspectInfo.CHUMIDITY;

                inspectRecordList.Add(inspectRecord);

                foreach (var item in iQCInfoDTO.InspectItems)
                {
                    TBL_IQC_INSPECTION_RECORD_ITEM itemlist = new TBL_IQC_INSPECTION_RECORD_ITEM
                    {
                        CID = item.CID,
                        CINSPECTION_ITEM = item.CINSPECTION_ITEM,
                        CSPECIFICATION = item.CSPECIFICATION,
                        CSAMPLE_SIZE = item.CSAMPLE_SIZE,
                        CRESULT = item.CRESULT,
                        CQUALIFIED = item.CQUALIFIED,
                        UNCQUALIFIED = item.UNCQUALIFIED,
                        CTEST_EQUIPMENT = item.CTEST_EQUIPMENT,
                        CRECORD_CID = inspectRecord.CID,
                        CDATETIME_MODIFIED = dt,
                        CUCONFORMITY_RATE = item.CUCONFORMITY_RATE,
                        CINSPECT_DATE = dt
                    };
                    inspectRecordItemList.Add(itemlist);
                }
                //修改附件
                foreach (var item in iQCInfoDTO.InspectInfo.AttachList)
                {
                    TBL_IQC_ATTACHES att = new TBL_IQC_ATTACHES()
                    {
                        CPATH = item.CPATH,
                        CBID = inspectRecord.CID,
                    };
                    attaches.Add(att);
                }
                using (var NDB = DBProvider.MainDB)
                {
                    try
                    {
                        NDB.BeginTran();
                        var hadd = await NDB.Updateable<TBL_IQC_INSPECTION_RECORD>(inspectRecordList).ExecuteCommandAsync();
                        if (hadd < 0)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "IQC检验主表修改失败，已回滚！";
                            return rst;
                        }
                        //子表
                        await NDB.Deleteable<TBL_IQC_INSPECTION_RECORD_ITEM>().Where(x => x.CRECORD_CID == inspectRecord.CID).ExecuteCommandAsync();
                        var dadd = await NDB.Insertable<TBL_IQC_INSPECTION_RECORD_ITEM>(inspectRecordItemList).ExecuteCommandAsync();
                        if (dadd < 0)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "IQC检验项目表修改失败，已回滚！";
                            return rst;
                        }
                        //附件
                        await NDB.Deleteable<TBL_IQC_ATTACHES>().Where(x => x.CBID == inspectRecord.CID).ExecuteCommandAsync();
                        var tadd = await NDB.Insertable<TBL_IQC_ATTACHES>(attaches).ExecuteCommandAsync();
                        if (tadd < 0)
                        {
                            NDB.RollbackTran();
                            rst.Success = false;
                            rst.Content = "IQC附件修改失败，已回滚！";
                            return rst;
                        }
                        rst.Success = true;
                        rst.Content = $"修改成功";
                        NDB.CommitTran();
                    }
                    catch (Exception ex)
                    {
                        NDB.RollbackTran();
                        rst.Success = false;
                        rst.Content = ex.Message;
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
        /// 检验记录删除
        /// </summary>
        /// <param name="CID"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> DelInspectRecordById(long CID)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                TBL_IQC_INSPECTION_RECORD model = await DBProvider.MainDB.Queryable<TBL_IQC_INSPECTION_RECORD>().FirstAsync(x => x.CID == CID);
                if (model == null)
                {
                    rst.Success = false;
                    rst.Content = "删除失败，请刷新后重试！";
                    return rst;
                }
                if (model.CSTATUS == 2)
                {
                    rst.Success = false;
                    rst.Content = "检验记录已经审核，不能删除";
                    return rst;
                }
                model.CSTATE = "D";
                model.CDATETIME_MODIFIED = DateTime.Now;
                model.CUSER_MODIFIED = CurrentUserName;
                int delCount = await DBProvider.MainDB.Updateable<TBL_IQC_INSPECTION_RECORD>(model).ExecuteCommandAsync();
                if (delCount < 1)
                {
                    rst.Success = false;
                    rst.Content = "删除失败";
                    return rst;
                }
                //删除项目详情
                await DBProvider.MainDB.Updateable<TBL_IQC_INSPECTION_RECORD_ITEM>().SetColumns(x => new TBL_IQC_INSPECTION_RECORD_ITEM() { CSTATE = "D" })
                    .Where(x => x.CRECORD_CID == CID).ExecuteCommandAsync();
                rst.Content = "删除成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 审核
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AuditIQCRecord(List<TBL_IQC_INSPECTION_RECORD> list)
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


                foreach (var item in list)
                {
                    TBL_IQC_INSPECTION_RECORD model = await DBProvider.MainDB.Queryable<TBL_IQC_INSPECTION_RECORD>().FirstAsync(x => x.CID == item.CID);
                    if (model == null)
                    {
                        rst.Success = false;
                        rst.Content = "没有找到该条记录！";
                        return rst;
                    }
                    if (model.CSTATUS == 2)
                    {
                        rst.Success = false;
                        rst.Content = "该检验记录已审核！";
                        return rst;
                    }
                    if (model.CSTATUS == 0)
                    {
                        rst.Success = false;
                        rst.Content = "该检验记录无需审核！";
                        return rst;
                    }
                    model.CSTATUS = 2;//已审核
                    model.CAPPROVED_USER_NAME = item.CAPPROVED_USER_NAME;
                    model.CAPPROVED_TIME = DateTime.Now;

                    var rest = await DBProvider.MainDB.Updateable<TBL_IQC_INSPECTION_RECORD>(model).ExecuteCommandAsync();
                    if (rest != 1)
                    {
                        msg = $"审核失败";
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
        /// 上传Attaches文件
        /// </summary>
        /// <param name="formFile"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UploadAttaches(IFormFile formFile)
        {
            var path = await _storageService.SaveFile(formFile, "attaches", Infrastructure.Domain.Enums.StorageTypeEnum.MinIO);
            return new FunctionResult() { Datas = path };
        }


        /// <summary>
        /// 获取IQC检验统计
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetIqcInspectionStatistics(DateTime? startTime, DateTime? endTime)
        {
            FunctionResult rst = new FunctionResult();
            
            try
            {
                StringBuilder buider = new StringBuilder();
                var parameters = new List<SugarParameter>();
                buider.Append("SELECT ");
                buider.Append(" CASE CTEMPLATE_TYPE" +
                              " WHEN 0 THEN 'IQC检验报告'" +
                              " WHEN 1 THEN 'IQC PP 检验报告' "+
                              " WHEN 2 THEN 'IQC板材检验报告'" +
                              " WHEN 3 THEN 'IQC油墨检查报告'" +
                              " WHEN 4 THEN 'IQC钻咀/槽刀/锣刀检验报告'"+
                              " WHEN 5 THEN '翻磨钻咀/锣刀检查报告' " +
                              " WHEN 6 THEN 'IQC 铜箔检验报告' " +
                              " WHEN 7 THEN 'IQC 垫板检验报告' " +
                              " ELSE '其他报告'    " +
                              " END AS TemplateName,");
                buider.Append(" COUNT(*) AS TotalRecords,");
                buider.Append(" SUM(CASE WHEN CRESULT='ACC' THEN 1 ELSE 0 END) AS QualifiedQty,");
                buider.Append(" SUM(CASE WHEN CRESULT='REJ' THEN 1 ELSE 0 END) AS UnqualifiedQty,");
                buider.Append("  CONVERT(DECIMAL(10,2),100.0 * SUM(CASE  WHEN CRESULT='ACC' THEN 1.0 ELSE 0.0  END) / NULLIF(COUNT(*), 0)) AS QualifiedRate");
                buider.Append(" FROM [dbo].[TBL_IQC_INSPECTION_RECORD]");
                buider.Append(" WHERE CDATETIME_CREATED >= @startTime");
                parameters.Add(new SugarParameter("@startTime", startTime));
                buider.Append(" AND");
                buider.Append(" CDATETIME_CREATED <=@endTime  ");
                parameters.Add(new SugarParameter("@endTime", endTime));
                buider.Append(" AND");
                buider.Append(" CSTATE='A'");
                buider.Append(" GROUP BY CTEMPLATE_TYPE");
                buider.Append(" ORDER BY CTEMPLATE_TYPE");
                var data= await DBProvider.MainDB.Ado.SqlQueryAsync<IqcReportDto>(buider.ToString(), parameters);
                rst.Success = true;
                rst.Datas = data;
            }

            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

    }
    public class IqcReportDto
    {
        /// <summary>
        /// IQC报表模版
        /// </summary>
        public string TemplateName { get; set; }
        /// <summary>
        /// 总记录数
        /// </summary>
        public int TotalRecords { get; set; }
        /// <summary>
        /// 合格批数
        /// </summary>
        public int QualifiedQty { get; set; }
        /// <summary>
        /// 不合格批数
        /// </summary>
        public int UnqualifiedQty { get; set; }
        /// <summary>
        /// 检验合格率
        /// </summary>
        public decimal QualifiedRate { get; set; }
    }

}
