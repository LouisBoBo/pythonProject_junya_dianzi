using CI.Server.Infrastructure.DB;
using Nest;
using Npgsql.Logging;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SharpYaml;
using SixLabors.ImageSharp.PixelFormats;
using SQLitePCL;
using SqlSugar;
using Swashbuckle.AspNetCore.SwaggerGen;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.PCB.DefectiveProd.Bll
{
    /// <summary>
    /// 不合格品处理单
    /// </summary>
    public class DefectiveDealBill
    {

        private SqlSugarClient _db;
        private ILogger _logger;

        public DefectiveDealBill(SqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 我发起的不合格处理单
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<List<TBL_QC_DEFECTIVE_APPLY_DATA>> DefectiveBillIsMyLauch(DefectiveBillSearchDto dto)
        {
            RefAsync<int> totalNumber = 0;

            var list = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>()
                .Where(p => p.CUSER_CREATED.Equals(dto.LoginUserName))
                .WhereIF(dto.SDate != null, p => p.CAPPLICANT_TIME >= dto.SDate)
                .WhereIF(dto.EDate != null, p => p.CAPPLICANT_TIME < ((DateTime)dto.EDate).AddDays(1))                
                .WhereIF(dto.FinishStatus !=2, p => p.CIS_FINISH.Equals(dto.FinishStatus))
                .WhereIF(!string.IsNullOrEmpty(dto.LotNo), p => p.CLOT_NO.Contains(dto.LotNo))
                 .WhereIF(!string.IsNullOrEmpty(dto.ItemNo), p => p.CLOT.Contains(dto.ItemNo))
                .OrderByDescending(p => p.CID)
                .ToOffsetPageAsync(dto.PageIndex, dto.PageSize, totalNumber);

            dto.TotalRowCount = totalNumber;
            return list;
        }


        /// <summary>
        /// 我待审批的不合格品处理
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<List<TBL_QC_DEFECTIVE_APPLY_DATA>> WatingForExaminDefectiveBillForMe(DefectiveBillSearchDto dto)
        {
            RefAsync<int> totalNumber = 0;

            var list = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA, TBL_QC_DEAL_NODE>((a, b) => a.CID == b.CMAIN_ID && a.CCURR_NODE == b.CNAME)
                .Where((a, b) => b.CDEAL_USER_NAME.Equals(dto.LoginUserName) && b.CIS_DEAL == 0 && a.CCURR_STATUS < 3)
                .WhereIF(dto.SDate.HasValue, (a, b) => a.CAPPLICANT_TIME >= dto.SDate)
                .WhereIF(dto.EDate.HasValue, (a, b) => a.CAPPLICANT_TIME < dto.EDate!.Value.AddDays(1))
                .WhereIF(!string.IsNullOrEmpty(dto.ProcessName), (a, b) => a.CPROCESS_NAME.Equals(dto.ProcessName))
                .WhereIF(!string.IsNullOrEmpty(dto.LotNo), (a, b) => a.CLOT_NO.Contains(dto.LotNo))
                .WhereIF(!string.IsNullOrEmpty(dto.ItemNo), (a, b) => a.CLOT.Contains(dto.ItemNo))
                .Distinct()
                .OrderBy((a, b) => a.CAPPLICANT_TIME, OrderByType.Desc)
                .Select((a, b) => new TBL_QC_DEFECTIVE_APPLY_DATA
                {
                    CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                    ExamineNode = b
                })
                .ToListAsync();

            dto.TotalRowCount = totalNumber;
            return list;
        }

        public async Task<List<TBL_QC_DEFECTIVE_APPLY_DATA>> Search(DefectiveBillSearchDto dto)
        {
            RefAsync<int> totalNumber = 0;

            var list = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>()
                .WhereIF(dto.IsShowcase, a => a.CSHOWCASE == true)
                .WhereIF(dto.SDate.HasValue, (a) => a.CAPPLICANT_TIME >= dto.SDate)
                .WhereIF(dto.EDate.HasValue, (a) => a.CAPPLICANT_TIME < dto.EDate!.Value.AddDays(1))
                .WhereIF(!string.IsNullOrEmpty(dto.AbnormalType), (a) => a.CABNORMAL_TYPE.Equals(dto.AbnormalType))
                .WhereIF(!string.IsNullOrEmpty(dto.ApplyName), (a) => a.CAPPLICANT_MAN.Contains(dto.ApplyName))
                .WhereIF(!string.IsNullOrEmpty(dto.SeverityLevel), (a) => a.CQC_LEVEL.Equals(dto.SeverityLevel))
                .WhereIF(!string.IsNullOrEmpty(dto.DefectType), (a) => a.CNG_TYPE.Equals(dto.DefectType))
                .WhereIF(!string.IsNullOrEmpty(dto.HandSuggest), (a) => a.CHAND_SUGGEST_ITEM.Equals(dto.HandSuggest))
                .WhereIF(!string.IsNullOrEmpty(dto.ItemNo), (a) => a.CLOT.Equals(dto.ItemNo))
                .WhereIF(!string.IsNullOrEmpty(dto.LotNo), (a) => a.CLOT_NO.Equals(dto.LotNo))
                .WhereIF(!string.IsNullOrEmpty(dto.ProcessName), (a) => a.CPROCESS_NAME.Equals(dto.ProcessName))
                .WhereIF(!string.IsNullOrEmpty(dto.QaulityJudge), (a) => a.CQC_RULE.Equals(dto.QaulityJudge))
                .WhereIF(!string.IsNullOrEmpty(dto.ResBelong), (a) => a.CQC_CRES_BELONG.Equals(dto.ResBelong))
                .WhereIF(!string.IsNullOrEmpty(dto.CurrNodeName), (a) => a.CCURR_NODE.Contains(dto.CurrNodeName))
                .WhereIF(dto.CurrStatus > 0, (a) => a.CCURR_STATUS.Equals(dto.CurrStatus))
                .WhereIF(dto.FinishStatus != 2, (a) => a.CIS_FINISH.Equals(dto.FinishStatus))
                .OrderBy(p => p.CAPPLICANT_TIME, OrderByType.Desc)
                .ToOffsetPageAsync(dto.PageIndex, dto.PageSize, totalNumber);

            dto.TotalRowCount = totalNumber;
            return list;
        }

        /// <summary>
        /// 只更新客户展示
        /// </summary>
        /// <param name="cid"></param>
        /// <param name="showcase"></param>
        /// <returns></returns>
        public async Task<bool> UpdateShowcase(long cid, bool? showcase)
        {
            int rows = await _db.Updateable<TBL_QC_DEFECTIVE_APPLY_DATA>()
                .SetColumns(p => p.CSHOWCASE == showcase)
                .Where(p => p.CID == cid)
                .ExecuteCommandAsync();

            return rows > 0;
        }

        public async Task<bool> SaveDealBill(TBL_QC_DEFECTIVE_APPLY_DATA model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = null;

            bool isAdd = model.CID == 0?true:false;
            if (isAdd)
            {
                model.CID = YitIdHelper.NextId();
            }

            //if (model.CHECK_NUMBER > 0)
            //{
            //    model.CNG_RATE = (decimal) Math.Round(model.CNG_NUMBER * 100.0 / model.CHECK_NUMBER, 2);
            //}

            // 获取申请所属的部门

            VM_ROLE_EMP emp = await _db.Queryable<VM_ROLE_EMP>().Where(p => p.cuser_name.Equals(model.CUSER_CREATED)).FirstAsync();

            if (emp == null)
            {
                throw new Exception("申请人不存在");
            }

            model.CAPPLICANT_DEPT_NO = emp.corg_no;
            model.CAPPLICANT_DEPARTMENT = emp.corg_name;
            model.CAPPLICANT_TIME = model.CDATETIME_CREATED;
           

            if (model.Mode == 2)
            {

                // 提交
                nodeList = await CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, "申请审批", 2, model.CAPPLICANT_DEPT_NO, emp.corg_name, "PZZG-WB");
                model.CCURR_NODE = "申请审批";
                model.CCURR_NODE_ID = nodeList[0].CID;
                model.CCURR_STATUS = 1;
            }
            else
            {
                model.CCURR_NODE = "未提交";
                model.CCURR_NODE_ID = 0;
                model.CCURR_STATUS = 0;
            }


            foreach (var item in model.AttachList)
            {
                if (item.CBID == 0)
                { 
                    item.CBID =model.CID;
                    item.CMAIN_ID = model.CID;
                    item.CTAB_NAME = "TBL_QC_DEFECTIVE_APPLY_DATA";
                    item.CKIND = "01";
                }
            }

            string sql = $"delete from TBL_QC_ATTACHES where ctab_name='TBL_QC_DEFECTIVE_APPLY_DATA' and cbid={model.CID} and ckind='01'";

            try
            {
               

                await _db.BeginTranAsync();

                // 插入主表
                if (isAdd)
                {
                    model.CNG_NO = MakeNo();
                    await _db.Insertable<TBL_QC_DEFECTIVE_APPLY_DATA>(model).ExecuteCommandAsync();                    
                }
                else
                {
                    await _db.Updateable<TBL_QC_DEFECTIVE_APPLY_DATA>(model).ExecuteCommandAsync();
                    // 删除附件
                    await _db.Ado.ExecuteCommandAsync(sql);
                }

                await _db.Insertable<TBL_QC_ATTACHES>(model.AttachList).ExecuteCommandAsync();

                if (model.Mode == 2)
                {
                    // 提交
                    await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
                    // 更新节点状态
                    if (model.ExamineNode != null)
                    {
                        UpdateNode(model.ExamineNode.CID);
                    }
                }

                await _db.CommitTranAsync();


                // 发送消息
                if (model.Mode == 2)
                {
                    Common.PushMessage(model, nodeList[0].CDEAL_MAN, _db);
                }
                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                if (ex.Message.IndexOf("udx_defective_bill_03") >= 0)
                {
                    throw new Exception($"编号重复：{ex.Message}，请稍后重试");
                }
                else
                {
                    throw new Exception($"保存不合格品处理单异常：{ex.Message}");
                }
            }
        }

        private string MakeNo()
        {
            DateTime sDate = DateTime.Now;
            DateTime eDate = DateTime.Now;

            string dateStr = DateTime.Today.ToString("yyyyMMdd");

            if (DateTime.Now.Hour >= 8)
            {
                sDate = DateTime.Today.AddHours(8);
                eDate = DateTime.Today.AddDays(1).AddHours(8);
            }
            else
            {
                sDate = DateTime.Today.AddDays(-1).AddHours(8);
                eDate = DateTime.Today.AddHours(8);
                dateStr = sDate.ToString("yyyyMMdd");
            }
            string sql = $"select top 1 cng_no from TBL_QC_DEFECTIVE_APPLY_DATA where CAPPLICANT_TIME>='{sDate.ToString("yyyy-MM-dd HH:00")} ' and CAPPLICANT_TIME<'{eDate.ToString("yyyy-MM-dd HH:00")}' order by cng_no desc";

            DataTable  dt = _db.Ado.GetDataTable(sql);

            int count = 0;
            string no = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                no = dt.Rows[0][0].ToString();
                string[] tmpArr = no.Split('-');
                count = int.Parse(tmpArr[2]);
            }

            count++;

            string newNo = $"BH-{dateStr}-{count.ToString().PadLeft(4, '0')}";
            return newNo;

        }
        public async Task<bool> SavePzConfig(TBL_QC_DEFECTIVE_APPLY_DATA model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = null;

            model.AttachList = model.AttachList.Where(p => p.CKIND == "02").ToList();

            bool isAdd = model.CID == 0 ? true : false;
            if (isAdd)
            {
                model.CID = YitIdHelper.NextId();
            }

            if (model.Mode == 2)
            {
                // 提交品质部主管
                
                nodeList = await CreateDealNode(model.CID, model.CUSER_CREATED,model.CDATETIME_CREATED,"品质确认审批",2, "03","品质部", "PZZG-WB");

                model.CCURR_NODE = "品质确认审批";
                model.CCURR_NODE_ID = nodeList[0].CID;
            }


            foreach (var item in model.AttachList)
            {
                if (item.CBID == 0)
                {
                    item.CBID = model.CID;
                    item.CMAIN_ID = model.CID;
                    item.CTAB_NAME = "TBL_QC_DEFECTIVE_APPLY_DATA";
                    item.CKIND = "02";
                }
            }

            model.CIS_CONFIG_PZ = 1;

            model.CIS_CONFIG_TIME_PZ = DateTime.Now;

            string sql = $"delete from TBL_QC_ATTACHES where ctab_name='TBL_QC_DEFECTIVE_APPLY_DATA' and cbid={model.CID} and ckind='02'";

            try
            {
                await _db.BeginTranAsync();
                await _db.Updateable<TBL_QC_DEFECTIVE_APPLY_DATA>(model)
                    .UpdateColumns(p=>new { 
                        p.CQC_RULE,
                        p.CQC_LEVEL,
                        p.CQC_CRES_BELONG,
                        p.COTHER,
                        p.CHAND_SUGGEST_ITEM,
                        p.CHAND_SUGGEST,
                        p.CIS_CONFIG_MAN_PZ,
                        p.CIS_CONFIG_TIME_PZ,
                        p.CCURR_NODE,
                        p.CPROC_ID,
                        p.CPROC_NAME,
                        p.CCURR_NODE_ID,
                        p.CUSER_MODIFIED,
                        p.CIS_DO_PRECAUTION
                    })
                    .ExecuteCommandAsync();
                // 删除附件
                await _db.Ado.ExecuteCommandAsync(sql);
                await _db.Insertable<TBL_QC_ATTACHES>(model.AttachList).ExecuteCommandAsync();

                if (model.Mode == 2)
                {
                    // 提交
                    await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
                    // 更新节点状态
                    UpdateNode(model.ExamineNode.CID);
                }

                await _db.CommitTranAsync();

                // 发送消息
                if (model.Mode == 2)
                {
                    Common.PushMessage(model, nodeList[0].CDEAL_MAN, _db);
                }

                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"保存品质部确认异常：{ex.Message}");
            }
        }

        public async Task<bool> SavePzConfigNew(TBL_QC_DEFECTIVE_APPLY_DATA model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = null;

            model.AttachList = model.AttachList.Where(p => p.CKIND == "02").ToList();

            bool isAdd = model.CID == 0 ? true : false;
            if (isAdd)
            {
                model.CID = YitIdHelper.NextId();
            }

            if (model.Mode == 2)
            {
                //如果发起单位是“PCB-IQC”
                //提交品质部经理
                var CAPPLICANT_DEPARTMENT = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>()
                    .Where(p => p.CID == model.CID)
                    .Select(p => p.CAPPLICANT_DEPARTMENT)
                    .FirstAsync();
                if (CAPPLICANT_DEPARTMENT=="PCB-IQC")
                {
                    //提交品质部经理
                    nodeList = await CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, "品质确认审批", 1, "03", "品质部", "PZZG-WB");
                }
                else
                {
                    //提交品质部主管
                    nodeList = await CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, "品质确认审批", 2, "03", "品质部", "PZZG-WB");
                }
                    

                model.CCURR_NODE = "品质确认审批";
                model.CCURR_NODE_ID = nodeList[0].CID;
            }


            foreach (var item in model.AttachList)
            {
                if (item.CBID == 0)
                {
                    item.CBID = model.CID;
                    item.CMAIN_ID = model.CID;
                    item.CTAB_NAME = "TBL_QC_DEFECTIVE_APPLY_DATA";
                    item.CKIND = "02";
                }
            }

            model.CIS_CONFIG_PZ = 1;

            model.CIS_CONFIG_TIME_PZ = DateTime.Now;

            string sql = $"delete from TBL_QC_ATTACHES where ctab_name='TBL_QC_DEFECTIVE_APPLY_DATA' and cbid={model.CID} and ckind='02'";

            try
            {
                await _db.BeginTranAsync();
                await _db.Updateable<TBL_QC_DEFECTIVE_APPLY_DATA>(model)
                    .UpdateColumns(p => new {
                        p.CQC_RULE,
                        p.CQC_LEVEL,
                        p.CQC_CRES_BELONG,
                        p.COTHER,
                        p.CHAND_SUGGEST_ITEM,
                        p.CHAND_SUGGEST,
                        p.CIS_CONFIG_MAN_PZ,
                        p.CIS_CONFIG_TIME_PZ,
                        p.CCURR_NODE,
                        p.CPROC_ID,
                        p.CPROC_NAME,
                        p.CCURR_NODE_ID,
                        p.CUSER_MODIFIED,
                        p.CIS_DO_PRECAUTION
                    })
                    .ExecuteCommandAsync();
                // 删除附件
                await _db.Ado.ExecuteCommandAsync(sql);
                await _db.Insertable<TBL_QC_ATTACHES>(model.AttachList).ExecuteCommandAsync();

                if (model.Mode == 2)
                {
                    // 提交
                    await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
                    // 更新节点状态
                    UpdateNode(model.ExamineNode.CID);
                }

                await _db.CommitTranAsync();

                // 发送消息
                if (model.Mode == 2)
                {
                    Common.PushMessage(model, nodeList[0].CDEAL_MAN, _db);
                }

                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"保存品质部确认异常：{ex.Message}");
            }
        }

        public async Task<bool> SaveGYFollowUp(TBL_QC_DEFECTIVE_APPLY_DATA model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = null;

            if (model.GyFollowUpList.Count == 0)
            {
                throw new Exception("工艺部跟进信息不能为空");
            }

            TBL_QC_DEFECTIVE_GY_FOLLOW_UP info = model.GyFollowUpList[0];
            bool isAdd = info.CID == 0 ? true : false;
            if (isAdd)
            {
                info.CID = YitIdHelper.NextId();
            }
            info.CMAIN_ID = model.CID;
            info.CUSER_CREATED = model.CUSER_CREATED;
            info.CUSER_MODIFIED = model.CUSER_MODIFIED;

            if (model.Mode == 2)
            {
                // 提交
                 model.CCURR_NODE = "工艺部跟进审批";
                
                nodeList = await CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, 2, "11", "工艺部", "GYZG-WB");
                model.CCURR_NODE_ID = nodeList[0].CID;
            }

            if (info.AttachList == null)
            {
                info.AttachList = new List<TBL_QC_ATTACHES>();
            }

            foreach (var item in info.AttachList)
            {
                if (item.CBID == 0)
                {
                    item.CBID = info.CID;
                    item.CMAIN_ID = model.CID;
                    item.CTAB_NAME = "TBL_QC_DEFECTIVE_GY_FOLLOW_UP";
                    item.CKIND = "01";
                }
            }

            string sql = $"delete from TBL_QC_ATTACHES where ctab_name='TBL_QC_DEFECTIVE_GY_FOLLOW_UP' and cbid={info.CID} and ckind='01'";

            try
            {
                await _db.BeginTranAsync();
                if (model.Mode == 2)
                {
                    await _db.Updateable<TBL_QC_DEFECTIVE_APPLY_DATA>(model)
                        .UpdateColumns(p => new
                        {
                            p.CCURR_NODE,
                            p.CCURR_NODE_ID,
                        })
                        .ExecuteCommandAsync();

                    // 提交
                    await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();

                    // 更新节点状态
                    UpdateNode(model.ExamineNode.CID);
                }
                // 删除附件
                await _db.Ado.ExecuteCommandAsync(sql);
                await _db.Insertable<TBL_QC_ATTACHES>(info.AttachList).ExecuteCommandAsync();

                if (isAdd)
                {
                    await _db.Insertable<TBL_QC_DEFECTIVE_GY_FOLLOW_UP>(info).ExecuteCommandAsync();
                }
                else
                {
                    await _db.Updateable<TBL_QC_DEFECTIVE_GY_FOLLOW_UP>(info)
                        .UpdateColumns(p => new
                        {
                            p.CGY_REMARK,
                            p.CGY_CONFIRM_MAN,
                            p.CGY_CONFIRM_TIME
                        }).ExecuteCommandAsync();
                }
               
                await _db.CommitTranAsync();


                // 发送消息
                if (model.Mode == 2)
                {
                    Common.PushMessage(model, nodeList[0].CDEAL_MAN, _db);
                }

                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"保存工艺部跟进异常：{ex.Message}");
            }
        }

        public async Task<bool> SaveReasonAnaly(TBL_QC_DEFECTIVE_APPLY_DATA model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = null;

            if (model.ReasonAnalyList.Count == 0)
            {
                throw new Exception("责任部门原因分析不能为空");
            }


            TBL_QC_DEFECTIVE_REASON_ANALY info = model.ReasonAnalyList[0];
            bool isAdd = info.CID == 0 ? true : false;
            if (isAdd)
            {
                info.CID = YitIdHelper.NextId();
            }

            info.CMAIN_ID = model.CID;
            info.CUSER_CREATED = model.CUSER_CREATED;
            info.CUSER_MODIFIED = model.CUSER_MODIFIED;

            string deptCode = Common.GetRespDeptCode(model.CQC_CRES_BELONG);

            string shiftNo = Common.GetShiftNo(info.CDATETIME_MODIFIED);
            string roleNoInNight = "";



            if (model.Mode == 2)
            {
                // 提交到责任部主管审批
                if (model.CQC_CRES_BELONG.Equals("生产"))
                {
                    //总管审批
                    //string generalRole = GetGeneralByUserName(model.CUSER_CREATED);
                    string generalRole = "GENERAL-WB"; // 晚班总管
                    if (shiftNo == "A")
                    {
						generalRole = GetGeneralByProcId(model.CPROC_ID, model.CPROC_NAME);
					}

                    nodeList = await CreateDealNode(model.CID, info.CUSER_CREATED, info.CDATETIME_CREATED, "责任部门原因分析审批", generalRole);
                    // 设置为审批类型
                    nodeList.ForEach(p => p.CKIND = 2);
                }
                else
                {
					if (shiftNo == "B")
					{
						// 取夜班角色
						roleNoInNight = Common.GetRoleNoInNightByRespBelong(model.CQC_CRES_BELONG);
					}
					nodeList = await CreateDealNode(model.CID, info.CUSER_CREATED, info.CDATETIME_CREATED, "责任部门原因分析审批", 2, deptCode, model.CQC_CRES_BELONG,roleNoInNight);
                   
                }
                model.CCURR_NODE = "责任部门原因分析审批";
                model.CCURR_NODE_ID = nodeList[0].CID;
            }

            if (info.AttachList == null)
            {
                info.AttachList = new List<TBL_QC_ATTACHES>();
            }

            foreach (var item in info.AttachList)
            {
                if (item.CBID == 0)
                {
                    item.CBID = info.CID;
                    item.CMAIN_ID = model.CID;
                    item.CTAB_NAME = "TBL_QC_DEFECTIVE_REASON_ANALY";
                    item.CKIND = "01";
                }
            }

            string sql = $"delete from TBL_QC_ATTACHES where ctab_name='TBL_QC_DEFECTIVE_REASON_ANALY' and cbid={info.CID} and ckind='01'";

            try
            {
                await _db.BeginTranAsync();
                if (model.Mode == 2)
                {
                    await _db.Updateable<TBL_QC_DEFECTIVE_APPLY_DATA>(model)
                        .UpdateColumns(p => new
                        {
                            p.CCURR_NODE,
                            p.CCURR_NODE_ID,
                        })
                        .ExecuteCommandAsync();

                    // 提交
                    await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
                    // 更新节点状态
                    UpdateNode(model.ExamineNode.CID);
                }
                // 删除附件
                await _db.Ado.ExecuteCommandAsync(sql);
                await _db.Insertable<TBL_QC_ATTACHES>(info.AttachList).ExecuteCommandAsync();

                if (isAdd)
                {
                    await _db.Insertable<TBL_QC_DEFECTIVE_REASON_ANALY>(info).ExecuteCommandAsync();
                }
                else
                { 
                    await _db.Updateable<TBL_QC_DEFECTIVE_REASON_ANALY>(info)
                        .UpdateColumns(p=>new { 
                            p.CCONTENT,
                            p.CRES_CONFIRM_MAN,
                            p.CRES_CONFIRM_TIME
                        }).ExecuteCommandAsync();
                }

                await _db.CommitTranAsync();

                // 发送消息
                if (model.Mode == 2)
                {
                    Common.PushMessage(model, nodeList[0].CDEAL_MAN, _db);
                }

                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"保存责任部门原因分析异常：{ex.Message}");
            }
        }

        public async Task<bool> SavePrecaution(TBL_QC_DEFECTIVE_APPLY_DATA model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = null;

            if (model.PrecautionList.Count == 0)
            {
                throw new Exception("纠正和预防措施不能为空");
            }

            if (model.CCURR_NODE == "纠正和预防措施")
            {
                if (model.NextDealEmp == null) throw new Exception("必须指定工艺工程师");

                if (string.IsNullOrEmpty(model.NextDealEmp.cuser_name)
                    || string.IsNullOrEmpty(model.NextDealEmp.cdisplay_name)
                    || model.NextDealEmp.cid == 0
                    )
                {
                    throw new Exception("必须指定工艺工程师");
                }
            }

            TBL_QC_DEFECTIVE_PRECAUTION info = model.PrecautionList[0];
            bool isAdd = info.CID == 0 ? true : false;
            if (isAdd)
            {
                info.CID = YitIdHelper.NextId();
                info.CUSER_CREATED = model.CUSER_CREATED;
            }
            info.CMAIN_ID = model.CID;            
            info.CUSER_MODIFIED = model.CUSER_MODIFIED;
          

            if (model.Mode == 2)
            {
                // 提交
                if (model.CCURR_NODE == "纠正和预防措施") 
                {

                    // 流转到工艺部确认
                    model.CCURR_NODE = "纠正和预防措施工艺确认";
                    nodeList = Common.CreateDealNode(model.CID, model.NextDealEmp.cid, model.NextDealEmp.cuser_name, model.NextDealEmp.cdisplay_name, info.CDATETIME_CREATED, model.CCURR_NODE, 1,_db);
                   
                    model.CCURR_NODE_ID = nodeList[0].CID;
                }
                else
                {
                    //// 流转到责任单位经理审批 流程改为工艺部经理（2024.10-26）
                    ////string respDeptCode = Common.GetRespDeptCode(model.CQC_CRES_BELONG);
                    //string respDeptCode = "11";//工艺部
                    //model.CCURR_NODE = "纠正和预防措施经理审批"; // 流程改为工艺部经理

                    //nodeList = await CreateDealNode(model.CID, info.CUSER_CREATED, info.CDATETIME_CREATED, model.CCURR_NODE, 1, respDeptCode,"工艺部", "GYJL-WB");

                    //责任部门经理审批（2025-11-5）
                    // 流转到责任单位经理审批 流程改为工艺部经理（2024.10-26）
                    string respDeptCode = Common.GetRespDeptCode(model.CQC_CRES_BELONG);
                    model.CCURR_NODE = "责任部门经理审批";
                    switch (model.CQC_CRES_BELONG)
                    {
                        case "生产":
                        case "工艺":
                        case "工程":
                        case "设备":
                            var org = await _db.Queryable<TBL_SYS_ORGANIZATION>().Where(p => p.CORG_NO == respDeptCode).FirstAsync();
                            
                            nodeList = await CreateDealNode(model.CID, info.CUSER_CREATED, info.CDATETIME_CREATED, model.CCURR_NODE, 1, respDeptCode, org.CORG_NAME, "");
                            break;
                        case "供应商":
                            nodeList = await CreateDealNode(model.CID, info.CUSER_CREATED, info.CDATETIME_CREATED, model.CCURR_NODE, "UN_GYS");
                            break;
                        
                        case "其他":
                            nodeList = await CreateDealNode(model.CID, info.CUSER_CREATED, info.CDATETIME_CREATED, model.CCURR_NODE, "UN_OTHER");
                            break;
                    }

                    model.CCURR_NODE_ID = nodeList[0].CID;
                }
            }

            if (info.AttachList == null)
            {
                info.AttachList = new List<TBL_QC_ATTACHES>();
            }

            foreach (var item in info.AttachList)
            {
                if (item.CBID == 0)
                {
                    item.CBID = info.CID;
                    item.CMAIN_ID = model.CID;
                    item.CTAB_NAME = "TBL_QC_DEFECTIVE_PRECAUTION";
                    item.CKIND = "01";
                }
            }

            string sql = $"delete from TBL_QC_ATTACHES where ctab_name='TBL_QC_DEFECTIVE_PRECAUTION' and cbid={info.CID} and ckind='01'";

            try
            {
                await _db.BeginTranAsync();
                if (model.Mode == 2)
                {
                    await _db.Updateable<TBL_QC_DEFECTIVE_APPLY_DATA>(model)
                        .UpdateColumns(p => new
                        {
                            p.CCURR_NODE,
                            p.CCURR_NODE_ID,
                        })
                        .ExecuteCommandAsync();

                    // 提交
                    await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
                    // 更新节点状态
                    UpdateNode(model.ExamineNode.CID);
                }
                // 删除附件
                await _db.Ado.ExecuteCommandAsync(sql);
                await _db.Insertable<TBL_QC_ATTACHES>(info.AttachList).ExecuteCommandAsync();

                if (isAdd)
                {
                    await _db.Insertable<TBL_QC_DEFECTIVE_PRECAUTION>(info).ExecuteCommandAsync();
                }
                else
                {
                    await _db.Updateable<TBL_QC_DEFECTIVE_PRECAUTION>(info)
                        .UpdateColumns(p => new
                        {
                            p.CACTION_RULE,
                            p.CACTION_RULE_OTHER,
                            p.CUSER_MODIFIED,
                            p.CDATETIME_MODIFIED,
                            p.CACTION_CRES_SUPERVISE,
                            p.CACTION_CRES_SUPERVISE_TIME,
                            p.CACTION_GY_SUPERVISE,
                            p.CACTION_GY_SUPERVISE_TIME,
                            p.CACTION_TIME,
                            p.CCONTENT
                        }).ExecuteCommandAsync();   
                }

                await _db.CommitTranAsync();

                // 发送消息
                if (model.Mode == 2)
                {
                    Common.PushMessage(model, nodeList[0].CDEAL_MAN, _db);
                }

                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"保存纠正和预防措施异常：{ex.Message}");
            }
        }

        public async Task<bool> SaveVerify(TBL_QC_DEFECTIVE_APPLY_DATA model)
        {
            List<TBL_QC_DEAL_NODE> nodeList = null;

            if (model.PzFollowUpList.Count == 0)
            {
                throw new Exception("跟进验证不能为空");
            }

           


            TBL_QC_DEFECTIVE_PZ_FOLLOW_UP info = model.PzFollowUpList[0];
            bool isAdd = info.CID == 0 ? true : false;
            if (isAdd)
            {
                info.CID = YitIdHelper.NextId();
            }
            info.CMAIN_ID = model.CID;
            info.CUSER_CREATED = model.CUSER_CREATED;
            info.CUSER_MODIFIED = model.CUSER_MODIFIED;

            string carNo = "";

            if (info.CQC_FOLLOW_UP == "重新发出CAR")
            {
                if (string.IsNullOrEmpty(info.CQC_FOLLOW_UP_NO))
                {
                    throw new Exception("Car编号不能为空");
                }

                carNo = info.CQC_FOLLOW_UP_NO.Trim();
            }
            model.CCAR_NO = carNo;

            if (info.CQC_FOLLOW_UP == "继续跟进")
            {
                //  不允许提交
                model.Mode = 1;
            }

            if (model.Mode == 2)
            {
                // 提交IPQA主管审批
                
                model.CCURR_NODE = "品质部跟进验证审批";
                nodeList = await CreateDealNode(model.CID, model.CUSER_CREATED, model.CDATETIME_CREATED, model.CCURR_NODE, 2, "03", "品质部", "PZZG-WB");
               
                model.CCURR_NODE_ID = nodeList[0].CID;
            }

            if (info.AttachList == null)
            {
                info.AttachList = new List<TBL_QC_ATTACHES>();
            }

            foreach (var item in info.AttachList)
            {
                if (item.CBID == 0)
                {
                    item.CBID = info.CID;
                    item.CMAIN_ID = model.CID;
                    item.CTAB_NAME = "TBL_QC_DEFECTIVE_PZ_FOLLOW_UP";
                    item.CKIND = "01";
                }
            }

            string sql = $"delete from TBL_QC_ATTACHES where ctab_name='TBL_QC_DEFECTIVE_PZ_FOLLOW_UP' and cbid={info.CID} and ckind='01'";

            try
            {
                await _db.BeginTranAsync();
                if (model.Mode == 2)
                {
                    await _db.Updateable<TBL_QC_DEFECTIVE_APPLY_DATA>(model)
                        .UpdateColumns(p => new
                        {
                            p.CCURR_NODE,
                            p.CCURR_NODE_ID,
                            p.CCAR_NO
                        })
                        .ExecuteCommandAsync();

                    // 提交
                    await _db.Insertable<TBL_QC_DEAL_NODE>(nodeList).ExecuteCommandAsync();
                    // 更新节点状态
                    UpdateNode(model.ExamineNode.CID);
                }
                // 删除附件
                await _db.Ado.ExecuteCommandAsync(sql);
                await _db.Insertable<TBL_QC_ATTACHES>(info.AttachList).ExecuteCommandAsync();

                if (isAdd)
                {
                    await _db.Insertable<TBL_QC_DEFECTIVE_PZ_FOLLOW_UP>(info).ExecuteCommandAsync();
                }
                else
                {
                    await _db.Updateable<TBL_QC_DEFECTIVE_PZ_FOLLOW_UP>(info)
                        .UpdateColumns(p => new
                        {
                            p.CQC_FOLLOW_UP,
                            p.CQC_FOLLOW_UP_NO,
                            p.CQC_FOLLOW_UP_REMARK,
                            p.CQC_FOLLOW_UP_MAN,
                            p.CQC_FOLLOW_UP_MAN_TIME
                        }).ExecuteCommandAsync();
                }

                await _db.CommitTranAsync();

                // 发送消息
                if (model.Mode == 2)
                {
                    Common.PushMessage(model, nodeList[0].CDEAL_MAN, _db);
                }

                return true;
            }
            catch (Exception ex)
            {
                await _db.RollbackTranAsync();
                throw new Exception($"保存品质部跟进验证异常：{ex.Message}");
            }
        }

        public async Task<TBL_QC_DEFECTIVE_APPLY_DATA> GetBillDetail(long id)
        {
            TBL_QC_DEFECTIVE_APPLY_DATA model = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where((a) => a.CID == id).FirstAsync();

            if (model == null)
            {
                throw new Exception("不合格品处理单不存在");
            }

            string currNode = model.CCURR_NODE.ToString();

            // 部门经理审批意见
            model.ExamineList = await _db.Queryable<TBL_QC_DEFECTIVE_EXAMINE>()
                .Where(p => p.CMAIN_ID == id && p.CDEAL_RESULT > 0)//&& p.CSTATE=="A"
                .WhereIF(currNode.Equals("部门经理审批"), p => p.CSTATE == "A")
                .OrderByDescending(p => p.CID).ToListAsync();

            // 获取附件
            model.AttachList = await _db.Queryable<TBL_QC_ATTACHES>().Where(p => p.CMAIN_ID == id).ToListAsync();

            // 品质确认审批意见：历史数据可能未写入主表，从已处理节点回补
            if (string.IsNullOrEmpty(model.CCONFIG_RESULT_PZ))
            {
                var pzApproveNode = await _db.Queryable<TBL_QC_DEAL_NODE>()
                    .Where(p => p.CMAIN_ID == id && p.CNAME == "品质确认审批" && p.CIS_DEAL == 1)
                    .OrderByDescending(p => p.CID)
                    .FirstAsync();
                if (pzApproveNode != null && !string.IsNullOrEmpty(pzApproveNode.CDEAL_CONTETNT))
                {
                    model.CCONFIG_RESULT_PZ = pzApproveNode.CDEAL_CONTETNT;
                }
            }

            //if (model.CQC_RULE == "返工")
            //{
                // 工艺部跟进
                model.GyFollowUpList = await _db.Queryable<TBL_QC_DEFECTIVE_GY_FOLLOW_UP>().Where(p => p.CMAIN_ID == id).OrderByDescending(p => p.CID).ToListAsync();

                //新加
                if (string.IsNullOrEmpty(model.CCONFIG_RESULT_GY) && model.GyFollowUpList.Count > 0)
                {
                    model.CCONFIG_RESULT_GY = model.GyFollowUpList[0].CGY_REMARK ?? "";
                    model.CCONFIG_RESULT_MAN_GY = model.GyFollowUpList[0].CGY_CONFIRM_MAN ?? "";
                    model.CCONFIG_RESULT_TIME_GY = model.GyFollowUpList[0].CGY_CONFIRM_TIME;
                }
            //}

            //if (!model.CQC_LEVEL.Equals("轻微"))
            //{
                //原因分析
                model.ReasonAnalyList = await _db.Queryable<TBL_QC_DEFECTIVE_REASON_ANALY>().Where(p => p.CMAIN_ID == id)
                    .OrderByDescending(p => p.CID).ToListAsync();

                //新加
                if (string.IsNullOrEmpty(model.CCONFIG_RESULT_ZRZG) && model.ReasonAnalyList.Count > 0)
                {
                    model.CCONFIG_RESULT_ZRZG = model.ReasonAnalyList[0].CCONTENT ?? "";
                    model.CCONFIG_RESULT_MAN_ZRZG = model.ReasonAnalyList[0].CRES_CONFIRM_MAN ?? "";
                    model.CCONFIG_RESULT_TIME_ZRZG = model.ReasonAnalyList[0].CRES_CONFIRM_TIME;
                }

                //纠正和预防措施
                model.PrecautionList = await _db.Queryable<TBL_QC_DEFECTIVE_PRECAUTION>().Where(p => p.CMAIN_ID == id)
                    .OrderByDescending(p => p.CID).ToListAsync();

                //跟进验证
                model.PzFollowUpList = await _db.Queryable<TBL_QC_DEFECTIVE_PZ_FOLLOW_UP>().Where(p => p.CMAIN_ID == id)
                    .OrderByDescending(p => p.CID).ToListAsync();
            //}

            return model;
        }

        public async Task<Dictionary<string, object>> GetBillDetailNew(long id)
        {
            TBL_QC_DEFECTIVE_APPLY_DATA model = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>().Where((a) => a.CID == id).FirstAsync();

            if (model == null)
            {
                throw new Exception("不合格品处理单不存在");
            }

            string currNode = model.CCURR_NODE.ToString();

            // 部门经理审批意见
            model.ExamineList = await _db.Queryable<TBL_QC_DEFECTIVE_EXAMINE>()
                .Where(p => p.CMAIN_ID == id && p.CDEAL_RESULT > 0)//&& p.CSTATE=="A"
                .WhereIF(currNode.Equals("部门经理审批"), p => p.CSTATE == "A")
                .OrderByDescending(p => p.CID).ToListAsync();

            // 获取附件
            model.AttachList = await _db.Queryable<TBL_QC_ATTACHES>().Where(p => p.CMAIN_ID == id).ToListAsync();

            if (model.CQC_RULE == "返工")
            {
                // 工艺部跟进
                model.GyFollowUpList = await _db.Queryable<TBL_QC_DEFECTIVE_GY_FOLLOW_UP>().Where(p => p.CMAIN_ID == id).OrderByDescending(p => p.CID).ToListAsync();
            }

            if (!model.CQC_LEVEL.Equals("轻微"))
            {
                //原因分析
                model.ReasonAnalyList = await _db.Queryable<TBL_QC_DEFECTIVE_REASON_ANALY>().Where(p => p.CMAIN_ID == id)
                    .OrderByDescending(p => p.CID).ToListAsync();

                //纠正和预防措施
                model.PrecautionList = await _db.Queryable<TBL_QC_DEFECTIVE_PRECAUTION>().Where(p => p.CMAIN_ID == id)
                    .OrderByDescending(p => p.CID).ToListAsync();

                //跟进验证
                model.PzFollowUpList = await _db.Queryable<TBL_QC_DEFECTIVE_PZ_FOLLOW_UP>().Where(p => p.CMAIN_ID == id)
                    .OrderByDescending(p => p.CID).ToListAsync();
            }

            Dictionary<string, object> dictionary=new Dictionary<string, object>();
            SetBillDetailDictionary(model, dictionary, "");
            return dictionary;
        }


        public async Task<List<Dictionary<string, object>>> GetBillDetailNewList(List<long> idList)
        {
            List<Dictionary<string, object>> dicList = new List<Dictionary<string, object>>();

            List<long> entityIdList = await _db.Queryable<TBL_QC_DEFECTIVE_APPLY_DATA>()
                .Where((a) => idList.Contains(a.CID))
                .Select(a => a.CID)
                .ToListAsync();

            foreach (var entityId in entityIdList)
            {
                var dic = await GetBillDetailNew(entityId);
                dicList.Add(dic);
            }
            return dicList;
        }

        private void SetBillDetailDictionary(object obj, Dictionary<string, object> dictionary,string prefix)
        {
            if (obj == null) return ;

            var type = obj.GetType();

            // 检查是否是简单类型或字符串
            if (IsBillDetailSimpleType(type) || type == typeof(string))
            {
                //dictionary.Add("Value", obj);
                return ;
            }

            // 检查是否是集合类型（但不是字符串）
            if (typeof(IEnumerable).IsAssignableFrom(type) && type != typeof(string))
            {
                //var list = new List<object>();
                //foreach (var item in (IEnumerable)obj)
                //{
                //    list.Add(ConvertObjectToDictionary(item));
                //}
                //dictionary.Add("Items", list);
                return ;
            }

            // 处理对象属性
            foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (property.GetIndexParameters().Length > 0) // 跳过索引器
                    continue;

                var value = property.GetValue(obj);
                if (value == null)
                {
                    dictionary.Add(prefix + property.Name, null);
                }
                else if (IsBillDetailSimpleType(property.PropertyType) || property.PropertyType == typeof(string))
                {
                    dictionary.Add(prefix + property.Name, value);
                }
                else if (typeof(IEnumerable).IsAssignableFrom(property.PropertyType))
                {
                    SetBillDetailCollectionDictionary(value, dictionary, property.Name);
                }
                else
                {
                    //ConvertObjectToDictionary(value, dictionary, property.Name);
                }
            }
        }

        private void SetBillDetailCollectionDictionary(object collection, Dictionary<string, object> dictionary, string prefix)
        {
            
            if (collection == null) return ;
            
            var list = new List<object>();
            int i = 0;
            foreach (var item in (IEnumerable)collection)
            {
                SetBillDetailDictionary(item, dictionary, prefix + i);
                i++;   
            }
        }

        private bool IsBillDetailSimpleType(Type type)
        {
            return type.IsPrimitive ||
                   type.IsValueType ||
                   type == typeof(decimal) ||
                   type == typeof(DateTime) ||
                   type == typeof(TimeSpan) ||
                   type == typeof(Guid);
        }



        public async Task<List<VM_ROLE_EMP>> GetEmpListByRoleCode(string code,string detpNo="")
        {
            return await _db.Queryable<VM_ROLE_EMP>().Where(p => p.crole_code.Equals(code))
                .WhereIF(!string.IsNullOrEmpty(detpNo),p=>p.corg_no.Equals(detpNo))
                .ToListAsync();
        }

        private async Task<List<TBL_QC_DEAL_NODE>> CreateDealNode(long billId, string userName, DateTime date, string nodeName, int orgLevel,string deptCode,string deptName,string roleNoInNight)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
            List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();

            string position = orgLevel == 1? "经理":"主管";


            string shiftNo = Common.GetShiftNo(date);

            if (shiftNo == "B" && (!string.IsNullOrEmpty(roleNoInNight)))
            {
                // 取晚班的值班人员
                nodeList = await CreateDealNode(billId, userName, date, nodeName, roleNoInNight);
                return nodeList;
			}

			DataTable dt = await
			   _db.Ado.GetDataTableAsync($"exec SP_GET_DEPT_LEADER '','{deptCode}',{orgLevel}");
			if (dt == null || dt.Rows.Count == 0)
			{
				throw new Exception($"{deptName}未配置{position}，请联系管理员在“不合格品-{position}”配置");
			}



			foreach (DataRow dr in dt.Rows)
            {
                var node = new TBL_QC_DEAL_NODE
                {
                    CDATETIME_CREATED = date,
                    CDATETIME_MODIFIED = date,
                    CUSER_CREATED = userName,
                    CUSER_MODIFIED = userName,
                    CNAME = nodeName
                };

				delegateNodeList = Common.CreateDelegateNode(node, 2,_db);
                if (delegateNodeList.Count > 0)
                {
                    nodeList.AddRange(delegateNodeList);
                }
                else
                {
                    node.CMAIN_ID = billId;
                    node.CDEAL_MAN = dr["cdisplay_name"].ToString();
                    node.CDEAL_MAN_ID = long.Parse(dr["cid"].ToString());
                    node.CDEAL_TIME = date;
                    node.CIS_DEAL = 0;
                    node.CDEAL_USER_NAME = dr["cuser_name"].ToString();
                    node.CKIND = 2;
                    nodeList.Add(node);
                }
            }

            return nodeList;
        }

        private async Task<List<TBL_QC_DEAL_NODE>> CreateDealNode(long billId, string userName, DateTime date, string nodeName, string roleCode)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
            List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();

            string sql = $@"select c.cid,c.cuser_name,c.cdisplay_name,a.crole_code,a.crole_name from TBL_SYS_ROLE a join tbl_sys_user_role_map b on a.cid=b.crole_id
join tbl_sys_user c on b.cuser_id=c.cid 
where a.crole_code='{roleCode}'";
            DataTable dt = await
               _db.Ado.GetDataTableAsync(sql);

            if (dt == null || dt.Rows.Count == 0)
            {
                throw new Exception($"角色组：{roleCode}未配置人员");
            }

            foreach (DataRow dr in dt.Rows)
            {
                var node = new TBL_QC_DEAL_NODE
                {
                    CDATETIME_CREATED = date,
                    CDATETIME_MODIFIED = date,
                    CUSER_CREATED = userName,
                    CUSER_MODIFIED = userName,
                    CNAME = nodeName
                };

				delegateNodeList = Common.CreateDelegateNode(node, 2,_db);
                if (delegateNodeList.Count > 0)
                {
                    nodeList.AddRange(delegateNodeList);
                }
                else
                {

                    node.CMAIN_ID = billId;
                    node.CDEAL_MAN = dr["cdisplay_name"].ToString();
                    node.CDEAL_MAN_ID = long.Parse(dr["cid"].ToString());
                    node.CDEAL_TIME = date;
                    node.CIS_DEAL = 0;
                    node.CDEAL_USER_NAME = dr["cuser_name"].ToString();
                    node.CKIND = 2;
                    nodeList.Add(node);
                }
                
            }

            return nodeList;
        }

        private async Task<List<TBL_QC_DEAL_NODE>> CreateDealNode(long billId, string userName,DateTime date,string nodeName,int roleLevel,string roleCode)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

			List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();


			DataTable dt = await
               _db.Ado.GetDataTableAsync($"exec SP_GET_UPPER_LEADER '{userName}',{roleLevel},'{roleCode}'");

            if (dt == null || dt.Rows.Count == 0)
            {
                throw new Exception($"当前用户所属的部门，未配置主管");
            }

            foreach (DataRow dr in dt.Rows)
            {
                var node = new TBL_QC_DEAL_NODE
                {
                    CDATETIME_CREATED = date,
                    CDATETIME_MODIFIED = date,
                    CUSER_CREATED = userName,
                    CUSER_MODIFIED = userName,
                    CMAIN_ID = billId,
                    CNAME = nodeName
                };

                delegateNodeList = Common.CreateDelegateNode(node,2, _db);
                if (delegateNodeList.Count > 0)
                {
                    nodeList.AddRange(delegateNodeList);
                }
                else
                {
                    node.CDEAL_MAN = dr["cdisplay_name"].ToString();
                    node.CDEAL_MAN_ID = long.Parse(dr["cid"].ToString());
                    node.CDEAL_TIME = date;
                    node.CDEAL_USER_NAME = dr["cuser_name"].ToString();
                    node.CKIND = 2;//审批节点
                    nodeList.Add(node);
                }
            }

            

            return nodeList;
        }

        private void UpdateNode(long nodeId)
        {
            string sql = $"update TBL_QC_DEAL_NODE set CIS_DEAL=1,CDEAL_TIME=getdate(),CDEAL_RESULT=1,CDEAL_CONTETNT='同意' where cid={nodeId}";

            _db.Ado.ExecuteCommand(sql);
        }

        /// <summary>
        /// 根据人员
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        private string GetGeneralByUserName(string userName)
        {
            VM_USER_INFO userInfo = _db.Queryable<VM_USER_INFO>().Where(p => p.cuser_name.Equals(userName)).First();
            if (userInfo == null)
            {
                throw new Exception($"{userName}不存在！");
            }

            if (userInfo.corg_no.Equals("0301") //测试
                 || userInfo.corg_no.Equals("0206") //湿菲林
                || userInfo.corg_no.Equals("0207") //字符
                || userInfo.corg_no.Equals("0313") //中测
                || userInfo.corg_no.Equals("0302") //FQC
                || userInfo.corg_no.Equals("0208") //成型
                )
            {
                return "UN-GENERAL-2"; // 二楼总管
            }
            else
            { 
                return "UN-GENERAL-1"; // 一楼总管
            }
        }

        private string GetGeneralByProcId(long procId,string procName)
        {
            TBL_BD_FUNC_FOUR_CONF confInfo = _db.Queryable<TBL_BD_FUNC_FOUR_CONF>().Where(p => p.CID.Equals(procId)).First();
            if (confInfo == null)
            {
                throw new Exception($"责任工序：{procName}未配置四功能小组成员！");
            }

            if (confInfo.CFLOOR == "2")
            {
                return "UN-GENERAL-2"; // 二楼总管
            }
            else
            {
                return "UN-GENERAL-1"; // 一楼总管
            }
        }


    }
}
