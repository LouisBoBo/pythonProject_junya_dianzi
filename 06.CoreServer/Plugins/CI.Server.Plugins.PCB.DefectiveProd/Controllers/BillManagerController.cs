using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.DB;
using CI.Server.Infrastructure.Domain.IServices.Storage;
using CI.Server.Infrastructure.Domain.Services.Storage;
using CI.Server.Plugins.PCB.DefectiveProd.Bll;
using CI.Server.Plugins.PCB.DefectiveProd.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Nest;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.OpenXmlFormats;
using SqlSugar;
using System.Data;
using System.Net;
using System.Security.Cryptography;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.PCB.DefectiveProd
{
    /// <summary>
    /// 不合格品处理单管理服务
    /// </summary>
    [Route("api/Defective/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Defective")]
    public class BillManagerController : BaseRepository<TBL_QC_DEFECTIVE_APPLY_DATA>
    {
        private readonly IStorageService _storageService;

        public BillManagerController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory, IStorageService storageService) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
            _storageService = storageService;
        }

        /// <summary>
        /// 根据上级字典编号取字典列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public new async Task<FunctionResult> GetDictionaryByParentCode(string parentCode)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_SYS_DICTIONARY>()
                  .Where((a) => a.CPARENT.Equals(parentCode))
                  .OrderBy(a => a.CSEQ)
                  .ToListAsync();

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
        /// 根据上级字典编号取字典列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetUserIdByUserName(string userName)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_SYS_USER>().Where(p => p.CUSER_NAME == userName)
                  .FirstAsync();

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
        /// 取工序列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetProcessList()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_BD_FUNC_FOUR_CONF>()
                  .ToListAsync();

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
        /// 根据角色获取人员列表
        /// </summary>
        /// <param name="roleCode"></param>
        /// <param name="deptNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetEmpListByRoleCodeAndDept(string roleCode, string deptNo)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    DefectiveDealBill serv = new DefectiveDealBill(db);
                    rst.Datas = await serv.GetEmpListByRoleCode(roleCode, deptNo);
                }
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
        /// 取IPQA工程师
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetEgineerListForIPQA()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    DefectiveDealBill serv = new DefectiveDealBill(db);
                    rst.Datas = await serv.GetEmpListByRoleCode("UN-ENGINEER", "03");
                }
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
        /// 取工艺部工程师
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetEgineerListForGY()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    DefectiveDealBill serv = new DefectiveDealBill(db);
                    rst.Datas = await serv.GetEmpListByRoleCode("UN-ENGINEER", "11");
                }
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
        /// 取责任单位工程师
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetRespEngineerList(long id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    DefectiveDealBill serv = new DefectiveDealBill(db);
                    TBL_QC_DEFECTIVE_APPLY_DATA model = await db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(p => p.CID == id)
                        .FirstAsync();
                    if (model == null)
                    {
                        throw new Exception("$不合格品处理单不存在");
                    }
                    string respDeptCode = Bll.Common.GetRespDeptCode(model.CQC_CRES_BELONG);
                    if (model.CQC_CRES_BELONG.Equals("生产"))
                    {
                        // 生产部责任，取生产部的主管
                        rst.Datas = await serv.GetEmpListByRoleCode("UN-20", "");
                    }
                    else
                    {
                        rst.Datas = await serv.GetEmpListByRoleCode("UN-ENGINEER", respDeptCode);
                    }
                }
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
        /// 获取返回节点
        /// </summary>
        /// <param name="billId"></param>
        /// <returns></returns>

        [HttpGet]
        public async Task<FunctionResult> GetReturnNodeList(long billId)
        {
            string sql = $@"select CNAME from TBL_QC_DEAL_NODE where cmain_id={billId}
and CEXAMINE_KIND='00' and ckind=1 and CNAME<>'纠正和预防措施工艺确认'
group by CNAME";

            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    DataTable dt = await db.Ado.GetDataTableAsync(sql);
                    rst.Datas = dt;
                }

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
        /// 获取返回节点
        /// </summary>
        /// <param name="billId"></param>
        /// <returns></returns>

        [HttpGet]
        public async Task<FunctionResult> GetSpecialFormReturnNodeList(long billId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<string> sourceNodeNameList = new List<string>() {
                    "是否同意特采审批",
                    "品质审核",
                    "原因分析与改善措施",
                    "部门经理及分管领导会签",
                    "总经理审批",
                    "FQA确认"
                };
                using (var db = DBProvider.MainDB)
                {
                    List<GetSpecialFormReturnNodeDto> nodeList = new List<GetSpecialFormReturnNodeDto>();
                    var entity = await db.Queryable<TBL_QC_SPECIAL_FORM>()
                        .FirstAsync(p => p.CID == billId);
                    if (entity == null)
                    {
                        throw new Exception("数据不存在");
                    }
                    else
                    {
                        if (!string.IsNullOrWhiteSpace(entity.CCURR_NODE))
                        {
                            foreach (var sourceNodeName in sourceNodeNameList)
                            {
                                if (entity.CCURR_NODE != sourceNodeName)
                                {
                                    nodeList.Add(new GetSpecialFormReturnNodeDto()
                                    {
                                        CNAME = sourceNodeName
                                    });
                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                    }
                    rst.Datas = nodeList;
                }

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
        /// 获取纠正及预防措施返回节点
        /// </summary>
        /// <param name="billId"></param>
        /// <returns></returns>

        [HttpGet]
        public async Task<FunctionResult> GetEffectPreventiveReturnNodeList(long billId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<string> sourceNodeNameList = new List<string>() {
                    "部门主管确认",
                    "部门经理审批",
                    "原因分析及对策制定",
                    "纠正/预防措施效果确认",
                    "品质经理审批",
                    "FMEA/变更控制修改",
                    "管理者代表审批"
                };
                using (var db = DBProvider.MainDB)
                {
                    List<ReturnNodeDto> nodeList = new List<ReturnNodeDto>();
                    var entity = await db.Queryable<TBL_QC_EFFECT_PREVENTIVE>()
                        .FirstAsync(p => p.CID == billId);
                    if (entity == null)
                    {
                        throw new Exception("数据不存在");
                    }
                    else
                    {
                        if (!string.IsNullOrWhiteSpace(entity.CCURR_NODE))
                        {
                            foreach (var sourceNodeName in sourceNodeNameList)
                            {
                                if (entity.CCURR_NODE != sourceNodeName)
                                {
                                    nodeList.Add(new ReturnNodeDto()
                                    {
                                        CNAME = sourceNodeName
                                    });
                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                    }
                    rst.Datas = nodeList;
                }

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
        /// 获取已完成的所有节点列表
        /// </summary>
        /// <param name="billId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetHasFinishedNodeList(long billId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    rst.Datas = await db.Queryable<TBL_QC_DEAL_NODE>().Where(p => p.CMAIN_ID == billId) //&& p.CIS_DEAL == 1
                        .OrderBy(p => p.CID).ToListAsync();
                }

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
        /// 获取已完成的所有节点列表
        /// </summary>
        /// <param name="billId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetHasFinishedNodeListNew(long billId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    List<NodeDTO> nodes = new List<NodeDTO>();
                    //原始数据
                    var datas = await db.Queryable<TBL_QC_DEAL_NODE>().Where(p => p.CMAIN_ID == billId) //&& p.CIS_DEAL == 1
                        .OrderBy(p => p.CID).ToListAsync();
                    //根据原始数据进行分组
                    var groupData = datas.GroupBy(n => n.CNAME).ToList();

                    foreach (var items in groupData)
                    {
                        var dataList = datas.Where(n => n.CNAME == items.Key).ToList();
                        for (int j = 1; j <= dataList.Count; j++)
                        {
                            var item = dataList[j - 1];
                            //判断是否处理，没有处理，姓名、时间赋值为空
                            string name = "";
                            var time = "";
                            if (item.CDEAL_RESULT != 0)
                            {
                                name = item.CDEAL_MAN;
                                time = item.CDEAL_TIME.ToString("yyyy-MM-dd HH:mm:ss");
                            }
                            //人员
                            NodeDTO nodeP = new NodeDTO
                            {
                                CID = item.CID,
                                NODE_NAME = item.CNAME + j + "-人",
                                NODE_VALUE = name,
                            };

                            var dealResult = "";
                            switch (item.CDEAL_RESULT)
                            {
                                case 1:
                                    dealResult = "同意";
                                    break;

                                case 2:
                                    dealResult = "退回";
                                    break;

                                default:
                                    break;
                            }

                            //结果
                            NodeDTO nodeR = new NodeDTO
                            {
                                CID = item.CID,
                                NODE_NAME = item.CNAME + j + "-结果",
                                NODE_VALUE = dealResult,
                            };

                            //意见
                            NodeDTO nodeY = new NodeDTO
                            {
                                CID = item.CID,
                                NODE_NAME = item.CNAME + j + "-意见",
                                NODE_VALUE = item.CDEAL_CONTETNT,
                            };
                            //处理时间
                            NodeDTO nodeT = new NodeDTO
                            {
                                CID = item.CID,
                                NODE_NAME = item.CNAME + j + "-处理时间",
                                NODE_VALUE = time,
                            };
                            nodes.Add(nodeP);
                            nodes.Add(nodeR);
                            nodes.Add(nodeY);
                            nodes.Add(nodeT);
                        }
                    }
                    DataTable table = new DataTable();

                    // 1. 遍历 nodes，动态添加列（列名 = NODE_NAME）
                    foreach (var node in nodes)
                    {
                        // 如果列不存在，则添加
                        if (!table.Columns.Contains(node.NODE_NAME))
                        {
                            table.Columns.Add(node.NODE_NAME, typeof(string));
                        }
                    }

                    // 2. 创建一行数据，并填充 NODE_VALUE 到对应的列
                    DataRow row = table.NewRow();
                    foreach (var node in nodes)
                    {
                        row[node.NODE_NAME] = node.NODE_VALUE;
                    }
                    table.Rows.Add(row);

                    rst.Datas = table;
                }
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
        /// 我发起的不合格品处理单
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> DefectiveBillIsMyLauch(DefectiveBillSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                //dto.LoginUserName = CurrentUserName;
                using (var db = DBProvider.MainDB)
                {
                    DefectiveDealBill serv = new DefectiveDealBill(db);
                    rst.Datas = await serv.DefectiveBillIsMyLauch(dto);
                }
                rst.TotalRows = dto.TotalRowCount;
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
        /// 待我审批处理的单
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> WatingForExaminDefectiveBillForMe(DefectiveBillSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                // dto.LoginUserName = CurrentUserName;
                using (var db = DBProvider.MainDB)
                {
                    DefectiveDealBill serv = new DefectiveDealBill(db);
                    rst.Datas = await serv.WatingForExaminDefectiveBillForMe(dto);
                }
                rst.Success = true;
                rst.TotalRows = dto.TotalRowCount;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 不合格品处理单查询
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> Search(DefectiveBillSearchDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                dto.LoginUserName = CurrentUserName;
                using (var db = DBProvider.MainDB)
                {
                    DefectiveDealBill serv = new DefectiveDealBill(db);
                    rst.Datas = await serv.Search(dto);
                }
                rst.TotalRows = dto.TotalRowCount;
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
        /// 更新客户展示
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UpdateShowcase(TBL_QC_DEFECTIVE_APPLY_DATA model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    DefectiveDealBill serv = new DefectiveDealBill(db);
                    rst.Datas = await serv.UpdateShowcase(model.CID, model.CSHOWCASE);
                }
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
        /// 查看详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetBillDetail(long id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    DefectiveDealBill serv = new DefectiveDealBill(db);
                    rst.Datas = await serv.GetBillDetail(id);
                }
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
        /// 查看详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetBillDetailNew(long id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    DefectiveDealBill serv = new DefectiveDealBill(db);
                    rst.Datas = await serv.GetBillDetailNew(id);
                }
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
        /// 查看详情列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetBillDetailNewList(string ids)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<long> cidList = new List<long>();
                if (!string.IsNullOrWhiteSpace(ids))
                {
                    var idList = ids.Split(',').ToList();
                    foreach (var item in idList)
                    {
                        if (!string.IsNullOrWhiteSpace(item))
                        {
                            cidList.Add(Convert.ToInt64(item));
                        }
                    }
                }
                using (var db = DBProvider.MainDB)
                {
                    DefectiveDealBill serv = new DefectiveDealBill(db);
                    rst.Datas = await serv.GetBillDetailNewList(cidList);
                }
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
        /// 保存申请单
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveApplyBill(TBL_QC_DEFECTIVE_APPLY_DATA dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                VerifyApplyBill(dto);
                //dto.CUSER_CREATED = CurrentUserName;
                dto.CUSER_MODIFIED = dto.CUSER_CREATED;
                dto.CDATETIME_CREATED = DateTime.Now;
                dto.CDATETIME_MODIFIED = DateTime.Now;
                dto.CSHIFT_NO = Bll.Common.GetShiftNo(dto.CDATETIME_CREATED);

                if (string.IsNullOrEmpty(dto.CABNORMAL_OHTER))
                {
                    dto.CABNORMAL_OHTER = "";
                }

                if (string.IsNullOrEmpty(dto.CNG_NO))
                {
                    dto.CNG_NO = "";
                }

                using (var db = DBProvider.MainDB)
                {
                    DefectiveDealBill serv = new DefectiveDealBill(db);
                    rst.Datas = await serv.SaveDealBill(dto);
                }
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
        /// 保存品质确认(IPQA工程师确认)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveQualityConfirm(TBL_QC_DEFECTIVE_APPLY_DATA dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                dto.CUSER_CREATED = CurrentUserName;
                dto.CUSER_MODIFIED = CurrentUserName;
                dto.CDATETIME_CREATED = DateTime.Now;
                dto.CDATETIME_MODIFIED = DateTime.Now;
                dto.CIS_CONFIG_TIME_PZ = DateTime.Now;

                //if (!(dto.CQC_CRES_BELONG.Equals("生产") || dto.CQC_CRES_BELONG.Equals("工艺")))
                //{
                //    throw new Exception("责任归属暂时只能选“生产”或“工艺”");
                //}

                using (var db = DBProvider.MainDB)
                {
                    DefectiveDealBill serv = new DefectiveDealBill(db);
                    //rst.Datas = await serv.SavePzConfig(dto);
                    rst.Datas = await serv.SavePzConfigNew(dto);
                }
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
        /// 保存工艺跟踪
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveFollowUp(TBL_QC_DEFECTIVE_APPLY_DATA dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                dto.CUSER_CREATED = CurrentUserName;
                dto.CUSER_MODIFIED = CurrentUserName;
                dto.CDATETIME_CREATED = DateTime.Now;
                dto.CDATETIME_MODIFIED = DateTime.Now;
                using (var db = DBProvider.MainDB)
                {
                    DefectiveDealBill serv = new DefectiveDealBill(db);
                    rst.Datas = await serv.SaveGYFollowUp(dto);
                }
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
        /// 保存原因分析
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveReasonAnaly(TBL_QC_DEFECTIVE_APPLY_DATA dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                dto.CUSER_CREATED = CurrentUserName;
                dto.CUSER_MODIFIED = CurrentUserName;
                dto.CDATETIME_CREATED = DateTime.Now;
                dto.CDATETIME_MODIFIED = DateTime.Now;
                using (var db = DBProvider.MainDB)
                {
                    DefectiveDealBill serv = new DefectiveDealBill(db);
                    rst.Datas = await serv.SaveReasonAnaly(dto);
                }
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
        /// 保存纠正措施
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SavePrecaution(TBL_QC_DEFECTIVE_APPLY_DATA dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                dto.CUSER_CREATED = CurrentUserName;
                dto.CUSER_MODIFIED = CurrentUserName;
                dto.CDATETIME_CREATED = DateTime.Now;
                dto.CDATETIME_MODIFIED = DateTime.Now;
                using (var db = DBProvider.MainDB)
                {
                    DefectiveDealBill serv = new DefectiveDealBill(db);
                    rst.Datas = await serv.SavePrecaution(dto);
                }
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
        /// 保存跟进验证
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveVerify(TBL_QC_DEFECTIVE_APPLY_DATA dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                dto.CUSER_CREATED = CurrentUserName;
                dto.CUSER_MODIFIED = CurrentUserName;
                dto.CDATETIME_CREATED = DateTime.Now;
                dto.CDATETIME_MODIFIED = DateTime.Now;
                using (var db = DBProvider.MainDB)
                {
                    DefectiveDealBill serv = new DefectiveDealBill(db);
                    rst.Datas = await serv.SaveVerify(dto);
                }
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
        /// 不合格品处理单审批
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> Examine(ExamineDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    DefectiveDealBillReview serv = new DefectiveDealBillReview(db);
                    rst.Datas = await serv.Examine(dto);
                }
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
        /// 不合格品处理单审批
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> ExamineBill(ExamineBillDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    DefectiveDealBillReview serv = new DefectiveDealBillReview(db);
                    rst.Datas = await serv.ExamineBill(dto);
                }
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        private void VerifyApplyBill(TBL_QC_DEFECTIVE_APPLY_DATA model)
        {
            if (string.IsNullOrEmpty(model.CUSER_CREATED))
            {
                throw new Exception("申请人不能为空");
            }

            if (string.IsNullOrEmpty(model.CABNORMAL_TYPE))
            {
                throw new Exception("异常类型不能为空");
            }

            if (string.IsNullOrEmpty(model.CNG_TYPE))
            {
                throw new Exception("不良类型不能为空");
            }

            //if (string.IsNullOrEmpty(model.CLOT) && string.IsNullOrEmpty(model.CLOT_NO))
            //{
            //    throw new Exception("料号和lot卡号不能都为空");
            //}

            model.CLOT_NO = string.IsNullOrEmpty(model.CLOT_NO) ? "/" : model.CLOT_NO;
            model.CLOT = string.IsNullOrEmpty(model.CLOT) ? "/" : model.CLOT;

            if (string.IsNullOrEmpty(model.CPROCESS_NAME))
            {
                throw new Exception("发生工序不能为空");
            }

            if (string.IsNullOrEmpty(model.ERROR_MSG))
            {
                throw new Exception("问题点描述不能为空");
            }

            if (model.CNG_NUMBER == 0)
            {
                model.CNG_RATE = 0;
            }
            else
            {
                if (model.CNG_NUMBER != null && model.CHECK_NUMBER != null)
                {
                    model.CNG_RATE = (decimal)Math.Round((double)model.CNG_NUMBER / (double)model.CHECK_NUMBER * 100.0, 2);
                }
                else
                {
                    model.CUNIT = "";
                }
            }
        }

        [HttpPost]
        public async Task<FunctionResult> DeleteBill(List<long> ids)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (ids.Count < 0)
                {
                    rst.Success = false;
                    rst.Content = "未提交任何数据！";
                    return rst;
                }
                var datas = await DBProvider.MainDB.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where(x => ids.Contains(x.CID)).ToListAsync();
                if (datas.Count > 0)
                {
                    var result = await DBProvider.MainDB.Deleteable<TBL_QC_DEFECTIVE_APPLY_DATA>(datas).ExecuteCommandAsync();
                    if (result < 1)
                    {
                        rst.Success = false;
                        rst.Content = "删除失败！";
                        return rst;
                    }
                }
                rst.Success = true;
                rst.Content = "删除成功！";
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