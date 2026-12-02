using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Domain.Enums;
using CI.Server.Infrastructure.Domain.IServices.Storage;
using CI.Server.Plugins.UD.JYDZ.DTO.TestFixture;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    /// <summary>
    /// 测试架管理接口
    /// </summary>
    [Route("api/jydz/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class TestFixtureManagerController : BaseRepository<TBL_TEST_FIXTURE_STOCK>
    {
        private readonly IStorageService _storageService;

        public TestFixtureManagerController(
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContext,
            IConfiguration configuration,
            ILoggerFactory loggerFactory,
            IStorageService storageService)
            : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            _storageService = storageService;
        }

        /// <summary>
        /// 分页查询可入库的申请单（流程已完成），并统计每个申请单已入库数量。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetStockInApplies(string? applyNo, string? applyUserName, string? prodNo,
            string? customerCode, string? fixtureType, string? startDate, string? endDate,
            int pageIndex = 1, int pageSize = 10)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                RefAsync<int> totalCount = 0;
                var rows = await BuildStockInApplyQuery(db, applyNo, applyUserName, prodNo, customerCode, fixtureType, startDate, endDate)
                    .Select(a => new
                    {
                        a.CID,
                        applyNo = a.CAPPLY_NO,
                        applyUserName = a.CAPPLICANT_NAME,
                        applyTime = a.CDATETIME_CREATED,
                        prodNo = a.CPRODUCTION_MODEL,
                        customerCode = a.CCUSTOMER_CODE,
                        boardThickness = a.CBOARD_THICKNESS,
                        provideItems = a.CJYDZ_PROVIDE,
                        testPoints = a.CTEST_POINTS,
                        unitCount = a.CUNIT_COUNT,
                        orderArea = a.CORDER_AREA,
                        existFixtureCount = a.CEXISTING_FIXTURE_COUNT,
                        applicationType = a.CAPPLICATION_TYPE,
                        deliveryDate = a.CDELIVERY_DATE,
                        fixtureType = a.CFIXTURE_TYPE,
                        stockedCount = SqlFunc.Subqueryable<TBL_TEST_FIXTURE_STOCK>()
                            .Where(s => s.CAPPLY_ID == a.CID && s.CSTATE == "A").Count()
                    })
                    .ToPageListAsync(pageIndex, pageSize, totalCount);

                result.TotalRows = totalCount;
                result.Success = true;
                result.Datas = rows;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 查询符合筛选条件的全部可入库申请单（不分页），供前端导出 Excel。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetStockInAppliesExport(string? applyNo, string? applyUserName, string? prodNo,
            string? customerCode, string? fixtureType, string? startDate, string? endDate)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var rows = await BuildStockInApplyQuery(db, applyNo, applyUserName, prodNo, customerCode, fixtureType, startDate, endDate)
                    .Select(a => new
                    {
                        a.CID,
                        applyNo = a.CAPPLY_NO,
                        applyUserName = a.CAPPLICANT_NAME,
                        applyTime = a.CDATETIME_CREATED,
                        prodNo = a.CPRODUCTION_MODEL,
                        customerCode = a.CCUSTOMER_CODE,
                        boardThickness = a.CBOARD_THICKNESS,
                        provideItems = a.CJYDZ_PROVIDE,
                        testPoints = a.CTEST_POINTS,
                        unitCount = a.CUNIT_COUNT,
                        orderArea = a.CORDER_AREA,
                        existFixtureCount = a.CEXISTING_FIXTURE_COUNT,
                        applicationType = a.CAPPLICATION_TYPE,
                        deliveryDate = a.CDELIVERY_DATE,
                        fixtureType = a.CFIXTURE_TYPE,
                        stockedCount = SqlFunc.Subqueryable<TBL_TEST_FIXTURE_STOCK>()
                            .Where(s => s.CAPPLY_ID == a.CID && s.CSTATE == "A").Count()
                    })
                    .ToListAsync();

                result.TotalRows = rows.Count;
                result.Success = true;
                result.Datas = rows;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 入库：新增一条测试架台账记录，申请单信息由后端回查，避免前端篡改。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> AddFixtureStock(TestFixtureStockRequestDto dto)
        {
            var result = new FunctionResult();
            try
            {
                if (dto == null)
                    throw new Exception("入库参数不能为空。");
                if (dto.applyId <= 0)
                    throw new Exception("申请单不能为空。");
                if (string.IsNullOrWhiteSpace(dto.location))
                    throw new Exception("库位不能为空。");
                if (string.IsNullOrWhiteSpace(dto.supplier))
                    throw new Exception("供应商不能为空。");
                if (dto.fixturePoints <= 0)
                    throw new Exception("测试架点数必须为正整数。");
                if (dto.lifeCount <= 0)
                    throw new Exception("使用寿命必须为正整数。");
                if (dto.alarmCount <= 0)
                    throw new Exception("报警次数必须为正整数。");

                var db = DBProvider.MainDB;
                var apply = await db.Queryable<TBL_TEST_FIXTURE_APPLY>()
                    .Where(x => x.CID == dto.applyId && x.CSTATE == "A")
                    .FirstAsync();
                if (apply == null)
                    throw new Exception("申请单不存在。");
                if (apply.CAPPLY_STATUS != "已完成")
                    throw new Exception("只有流程已完成的申请单才能入库。");

                var supplier = dto.supplier.Trim();
                var supplierExists = await db.Queryable<TBL_SYS_DICTIONARY>()
                    .AnyAsync(x => x.CSTATE == "A" && x.CPARENT == "TestFixtureSupplier" && x.CDIC_CODE == supplier);
                if (!supplierExists)
                    throw new Exception("供应商不存在，请从下拉选项中选择。");

                var location = dto.location.Trim();
                // 同一库位可存放多个测试架，库位+生产型号唯一；已报废的测试架不再占用库位
                var productionModel = apply.CPRODUCTION_MODEL?.Trim();
                var locationExists = await db.Queryable<TBL_TEST_FIXTURE_STOCK>()
                    .AnyAsync(x => x.CLOCATION == location && x.CSTATE == "A" && x.CFIXTURE_STATUS != "已报废"
                        && (string.IsNullOrEmpty(productionModel) || x.CPRODUCTION_MODEL == productionModel));
                if (locationExists)
                    throw new Exception(string.IsNullOrEmpty(productionModel)
                        ? $"库位[{location}]已被占用，请更换库位。"
                        : $"库位[{location}]已存在生产型号[{productionModel}]的测试架，请更换库位或生产型号。");

                var now = DateTime.Now;
                var stockDate = DateTime.TryParse(dto.stockDate, out var parsedDate)
                    ? parsedDate.Date
                    : now.Date;
                var account = GetCurrentAccount();
                var stock = new TBL_TEST_FIXTURE_STOCK
                {
                    CID = YitIdHelper.NextId(),
                    CAPPLY_ID = apply.CID,
                    CAPPLY_NO = apply.CAPPLY_NO,
                    CSTOCK_DATE = stockDate,
                    CLOCATION = location,
                    CPRODUCTION_MODEL = apply.CPRODUCTION_MODEL,
                    CCUSTOMER_CODE = apply.CCUSTOMER_CODE,
                    CSUPPLIER = supplier,
                    CFIXTURE_TYPE = apply.CFIXTURE_TYPE,
                    CFIXTURE_POINTS = dto.fixturePoints,
                    CLIFE_COUNT = dto.lifeCount,
                    CALARM_COUNT = dto.alarmCount,
                    CFIXTURE_STATUS = "正常",
                    CUSED_COUNT = 0,
                    CLAST_USED_TIME = null,
                    CLAST_MAINTAIN_TIME = null,
                    CSCRAP_TIME = null,
                    CSCRAP_ACCOUNT = null,
                    CSTATE = "A",
                    CUSER_CREATED = account,
                    CDATETIME_CREATED = now,
                    CUSER_MODIFIED = account,
                    CDATETIME_MODIFIED = now
                };

                var reports = (dto.acceReports ?? new List<TestFixtureAcceReportDto>())
                    .Where(x => !string.IsNullOrWhiteSpace(x.CFILE_PATH))
                    .Select(x => new TBL_TEST_FIXTURE_ACCE_REPORT
                    {
                        CID = YitIdHelper.NextId(),
                        CTEST_FIXTURE_STOCK_ID = stock.CID,
                        CFILE_PATH = x.CFILE_PATH!.Trim(),
                        CFILENAME = string.IsNullOrWhiteSpace(x.CFILENAME)
                            ? (Path.GetFileName(x.CFILE_PATH) ?? string.Empty)
                            : x.CFILENAME.Trim(),
                        CFILE_SIZE = x.CFILE_SIZE,
                        CFILE_EXTENSION = string.IsNullOrWhiteSpace(x.CFILE_EXTENSION)
                            ? (Path.GetExtension(x.CFILENAME ?? x.CFILE_PATH ?? string.Empty) ?? string.Empty)
                            : x.CFILE_EXTENSION.Trim(),
                        CSTATE = "A",
                        CUSER_CREATED = account,
                        CDATETIME_CREATED = now,
                        CUSER_MODIFIED = account,
                        CDATETIME_MODIFIED = now
                    }).ToList();

                await db.Ado.BeginTranAsync();
                try
                {
                    await db.Insertable(stock).ExecuteCommandAsync();
                    if (reports.Count > 0)
                        await db.Insertable(reports).ExecuteCommandAsync();

                    // 入库数量累加，原值为 null 时按 0 处理，确保首次入库变为 1
                    apply.CSTOCK_IN_QTY = (apply.CSTOCK_IN_QTY ?? 0) + 1;
                    apply.CUSER_MODIFIED = account;
                    apply.CDATETIME_MODIFIED = now;
                    await db.Updateable(apply).ExecuteCommandAsync();

                    await db.Ado.CommitTranAsync();
                }
                catch
                {
                    try { await db.Ado.RollbackTranAsync(); } catch { }
                    throw;
                }

                result.Success = true;
                result.Content = "入库成功！";
                result.Datas = new { stock.CID, stock.CLOCATION };
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 查询指定申请单已入库的测试架清单，供应商显示字典名称。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetFixtureStockList(long applyId)
        {
            var result = new FunctionResult();
            try
            {
                if (applyId <= 0)
                    throw new Exception("申请单不能为空。");

                var db = DBProvider.MainDB;
                var rows = await db.Queryable<TBL_TEST_FIXTURE_STOCK, TBL_SYS_DICTIONARY>(
                        (s, d) => new object[]
                        {
                            JoinType.Left,
                            s.CSUPPLIER == d.CDIC_CODE && d.CPARENT == "TestFixtureSupplier" && d.CSTATE == "A"
                        })
                    .Where((s, d) => s.CAPPLY_ID == applyId && s.CSTATE == "A")
                    .OrderBy((s, d) => s.CDATETIME_CREATED)
                    .Select((s, d) => new
                    {
                        s.CID,
                        stockDate = s.CSTOCK_DATE,
                        location = s.CLOCATION,
                        productionModel = s.CPRODUCTION_MODEL,
                        customerCode = s.CCUSTOMER_CODE,
                        supplier = SqlFunc.IsNull(d.CDIC_NAME, s.CSUPPLIER),
                        supplierCode = s.CSUPPLIER,
                        fixtureType = s.CFIXTURE_TYPE,
                        fixturePoints = s.CFIXTURE_POINTS,
                        lifeCount = s.CLIFE_COUNT,
                        alarmCount = s.CALARM_COUNT,
                        fixtureStatus = s.CFIXTURE_STATUS,
                        usedCount = s.CUSED_COUNT,
                        lastUsedTime = s.CLAST_USED_TIME,
                        lastMaintainTime = s.CLAST_MAINTAIN_TIME,
                        createdTime = s.CDATETIME_CREATED
                    })
                    .ToListAsync();

                result.Success = true;
                result.Datas = rows;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 供应商下拉选项，数据字典父编码TestFixtureSupplier。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetSupplierOptions()
        {
            return await GetDictionaryList("TestFixtureSupplier");
        }

        /// <summary>
        /// 入库页面需要的其他字典选项：测试架类型、申请类型、骏亚电子提供。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetDictionaryOptions(string parentCode)
        {
            var allowed = new[] { "TestFixtureType", "TestFixtureApplyType", "JYDZProvide" };
            if (!allowed.Contains(parentCode))
            {
                var result = new FunctionResult();
                result.Success = false;
                result.Content = "无效的数据字典编码。";
                return result;
            }
            return await GetDictionaryList(parentCode);
        }

        /// <summary>
        /// 按字典父编码查询有效选项，返回字典编码和名称。
        /// </summary>
        private async Task<FunctionResult> GetDictionaryList(string parentCode)
        {
            var result = new FunctionResult();
            try
            {
                result.Datas = await DBProvider.MainDB.Queryable<TBL_SYS_DICTIONARY>()
                    .Where(x => x.CSTATE == "A" && x.CPARENT == parentCode)
                    .OrderBy(x => x.CSEQ)
                    .Select(x => new { value = x.CDIC_CODE, label = x.CDIC_NAME, sequence = x.CSEQ })
                    .ToListAsync();
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 组装可入库申请单查询：流程已完成，支持单号、申请人、生产编号、客户代码、测试架类型和申请日期筛选。
        /// </summary>
        private ISugarQueryable<TBL_TEST_FIXTURE_APPLY> BuildStockInApplyQuery(ISqlSugarClient db,
            string? applyNo, string? applyUserName, string? prodNo, string? customerCode, string? fixtureType,
            string? startDate, string? endDate)
        {
            if (!DateTime.TryParse(startDate, out var from))
                from = DateTime.MinValue;
            if (!DateTime.TryParse(endDate, out var to))
                to = DateTime.MaxValue;
            else
                to = to.Date.AddDays(1).AddSeconds(-1);

            return db.Queryable<TBL_TEST_FIXTURE_APPLY>()
                .Where(a => a.CSTATE == "A" && a.CAPPLY_STATUS == "已完成"
                    && (a.CSTOCK_IN_QTY == null || a.CSTOCK_IN_QTY == 0))
                .WhereIF(!string.IsNullOrWhiteSpace(applyNo), a => a.CAPPLY_NO.Contains(applyNo))
                .WhereIF(!string.IsNullOrWhiteSpace(applyUserName), a => a.CAPPLICANT_NAME != null && a.CAPPLICANT_NAME.Contains(applyUserName))
                .WhereIF(!string.IsNullOrWhiteSpace(prodNo), a => a.CPRODUCTION_MODEL != null && a.CPRODUCTION_MODEL.Contains(prodNo))
                .WhereIF(!string.IsNullOrWhiteSpace(customerCode), a => a.CCUSTOMER_CODE != null && a.CCUSTOMER_CODE.Contains(customerCode))
                .WhereIF(!string.IsNullOrWhiteSpace(fixtureType), a => a.CFIXTURE_TYPE == fixtureType)
                .Where(a => a.CDATETIME_CREATED >= from && a.CDATETIME_CREATED <= to)
                .OrderByDescending(a => a.CDATETIME_CREATED);
        }

        /// <summary>
        /// 获取当前登录账号并统一转为小写；未取到有效账号时使用默认账号 00000001。
        /// </summary>
        private string GetCurrentAccount()
        {
            var account = CurrentUserName?.Trim().ToLower();
            return string.IsNullOrEmpty(account) || account == "unknown" || account == "undefined" ? "00000001" : account;
        }

        /// <summary>
        /// 测试架清单分页查询：支持申请单号、入库时间区间、库位、产品型号、测试架状态、客户代码、
        /// 测试架类型、供应商，以及最后使用时间、最后保养时间（取小于等于所选日期的数据）。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetFixtureList(string? applyNo, string? location, string? productionModel,
            string? fixtureStatus, string? customerCode, string? fixtureType, string? supplier,
            string? stockStartDate, string? stockEndDate, string? lastUsedTime, string? lastMaintainTime,
            int pageIndex = 1, int pageSize = 10)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                RefAsync<int> totalCount = 0;
                var rows = await BuildFixtureStockQuery(db, applyNo, location, productionModel, fixtureStatus,
                        customerCode, fixtureType, supplier, stockStartDate, stockEndDate, lastUsedTime, lastMaintainTime)
                    .Select((s, d) => new
                    {
                        s.CID,
                        applyNo = s.CAPPLY_NO,
                        stockDate = s.CSTOCK_DATE,
                        location = s.CLOCATION,
                        productionModel = s.CPRODUCTION_MODEL,
                        customerCode = s.CCUSTOMER_CODE,
                        supplierCode = s.CSUPPLIER,
                        supplier = SqlFunc.IsNull(d.CDIC_NAME, s.CSUPPLIER),
                        fixtureType = s.CFIXTURE_TYPE,
                        fixturePoints = s.CFIXTURE_POINTS,
                        lifeCount = s.CLIFE_COUNT,
                        alarmCount = s.CALARM_COUNT,
                        fixtureStatus = s.CFIXTURE_STATUS,
                        usedCount = s.CUSED_COUNT,
                        lastUsedTime = s.CLAST_USED_TIME,
                        lastMaintainTime = s.CLAST_MAINTAIN_TIME,
                        createdTime = s.CDATETIME_CREATED
                    })
                    .ToPageListAsync(pageIndex, pageSize, totalCount);

                result.TotalRows = totalCount;
                result.Success = true;
                result.Datas = rows;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 导出用：按查询条件返回全部测试架清单（不分页），供前端生成 Excel。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetFixtureListExport(string? applyNo, string? location, string? productionModel,
            string? fixtureStatus, string? customerCode, string? fixtureType, string? supplier,
            string? stockStartDate, string? stockEndDate, string? lastUsedTime, string? lastMaintainTime)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var rows = await BuildFixtureStockQuery(db, applyNo, location, productionModel, fixtureStatus,
                        customerCode, fixtureType, supplier, stockStartDate, stockEndDate, lastUsedTime, lastMaintainTime)
                    .Select((s, d) => new
                    {
                        s.CID,
                        applyNo = s.CAPPLY_NO,
                        stockDate = s.CSTOCK_DATE,
                        location = s.CLOCATION,
                        productionModel = s.CPRODUCTION_MODEL,
                        customerCode = s.CCUSTOMER_CODE,
                        supplierCode = s.CSUPPLIER,
                        supplier = SqlFunc.IsNull(d.CDIC_NAME, s.CSUPPLIER),
                        fixtureType = s.CFIXTURE_TYPE,
                        fixturePoints = s.CFIXTURE_POINTS,
                        lifeCount = s.CLIFE_COUNT,
                        alarmCount = s.CALARM_COUNT,
                        fixtureStatus = s.CFIXTURE_STATUS,
                        usedCount = s.CUSED_COUNT,
                        lastUsedTime = s.CLAST_USED_TIME,
                        lastMaintainTime = s.CLAST_MAINTAIN_TIME,
                        createdTime = s.CDATETIME_CREATED
                    })
                    .ToListAsync();

                result.TotalRows = rows.Count;
                result.Success = true;
                result.Datas = rows;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 报修：新增测试架报修记录，并把台账状态更新为已报修。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> RepairFixture(TestFixtureRepairRequestDto dto)
        {
            var result = new FunctionResult();
            try
            {
                if (dto == null)
                    throw new Exception("报修参数不能为空。");
                if (dto.fixtureId <= 0)
                    throw new Exception("测试架不能为空。");
                if (string.IsNullOrWhiteSpace(dto.abnormalDesc))
                    throw new Exception("异常描述不能为空。");

                var db = DBProvider.MainDB;
                var stock = await db.Queryable<TBL_TEST_FIXTURE_STOCK>()
                    .Where(x => x.CID == dto.fixtureId && x.CSTATE == "A")
                    .FirstAsync();
                if (stock == null)
                    throw new Exception("测试架不存在。");
                if (stock.CFIXTURE_STATUS == "已报废")
                    throw new Exception("已报废的测试架不能报修。");
                if (stock.CFIXTURE_STATUS == "已报修")
                    throw new Exception("该测试架已报修，请勿重复提交。");

                var now = DateTime.Now;
                var account = GetCurrentAccount();
                var abnormalTime = DateTime.TryParse(dto.abnormalTime, out var parsed) ? parsed : now;

                await db.Ado.BeginTranAsync();
                await db.Insertable(new TBL_TEST_FIXTURE_REPAIR
                {
                    CID = YitIdHelper.NextId(),
                    CFIXTURE_ID = stock.CID,
                    CLOCATION = stock.CLOCATION,
                    CPRODUCTION_MODEL = stock.CPRODUCTION_MODEL,
                    CABNORMAL_TIME = abnormalTime,
                    CABNORMAL_DESC = dto.abnormalDesc.Trim(),
                    CREPORT_ACCOUNT = account,
                    CREPORT_NAME = GetCurrentDisplayName(),
                    CREPORT_TIME = now,
                    CREPAIR_STATUS = "未维修",
                    CSTATE = "A",
                    CUSER_CREATED = account,
                    CDATETIME_CREATED = now,
                    CUSER_MODIFIED = account,
                    CDATETIME_MODIFIED = now
                }).ExecuteCommandAsync();

                await db.Updateable<TBL_TEST_FIXTURE_STOCK>()
                    .SetColumns(x => new TBL_TEST_FIXTURE_STOCK
                    {
                        CFIXTURE_STATUS = "已报修",
                        CUSER_MODIFIED = account,
                        CDATETIME_MODIFIED = now
                    })
                    .Where(x => x.CID == stock.CID)
                    .ExecuteCommandAsync();
                await db.Ado.CommitTranAsync();

                result.Success = true;
                result.Content = "报修成功！";
            }
            catch (Exception ex)
            {
                try { await DBProvider.MainDB.Ado.RollbackTranAsync(); } catch { }
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 报废：把台账状态更新为已报废，并记录报废时间和操作人。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> ScrapFixture(TestFixtureScrapRequestDto dto)
        {
            var result = new FunctionResult();
            try
            {
                if (dto == null)
                    throw new Exception("报废参数不能为空。");
                if (dto.fixtureId <= 0)
                    throw new Exception("测试架不能为空。");

                var db = DBProvider.MainDB;
                var stock = await db.Queryable<TBL_TEST_FIXTURE_STOCK>()
                    .Where(x => x.CID == dto.fixtureId && x.CSTATE == "A")
                    .FirstAsync();
                if (stock == null)
                    throw new Exception("测试架不存在。");
                if (stock.CFIXTURE_STATUS == "已报废")
                    throw new Exception("该测试架已报废。");

                var now = DateTime.Now;
                var account = GetCurrentAccount();
                await db.Updateable<TBL_TEST_FIXTURE_STOCK>()
                    .SetColumns(x => new TBL_TEST_FIXTURE_STOCK
                    {
                        CFIXTURE_STATUS = "已报废",
                        CSCRAP_TIME = now,
                        CSCRAP_ACCOUNT = account,
                        CUSER_MODIFIED = account,
                        CDATETIME_MODIFIED = now
                    })
                    .Where(x => x.CID == stock.CID)
                    .ExecuteCommandAsync();

                result.Success = true;
                result.Content = "报废成功！";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 编辑入库记录：校验规则与入库保持一致，同步更新测试架台账及验收报告文件。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> UpdateFixtureStock(TestFixtureStockUpdateRequestDto dto)
        {
            var result = new FunctionResult();
            try
            {
                if (dto == null)
                    throw new Exception("编辑参数不能为空。");
                if (dto.CID <= 0)
                    throw new Exception("测试架记录不能为空。");
                if (string.IsNullOrWhiteSpace(dto.location))
                    throw new Exception("库位不能为空。");
                if (string.IsNullOrWhiteSpace(dto.supplier))
                    throw new Exception("供应商不能为空。");
                if (dto.fixturePoints <= 0)
                    throw new Exception("测试架点数必须为正整数。");
                if (dto.lifeCount <= 0)
                    throw new Exception("使用寿命必须为正整数。");
                if (dto.alarmCount <= 0)
                    throw new Exception("报警次数必须为正整数。");

                var db = DBProvider.MainDB;
                var stock = await db.Queryable<TBL_TEST_FIXTURE_STOCK>()
                    .Where(x => x.CID == dto.CID && x.CSTATE == "A")
                    .FirstAsync();
                if (stock == null)
                    throw new Exception("测试架记录不存在。");

                var supplier = dto.supplier.Trim();
                var supplierExists = await db.Queryable<TBL_SYS_DICTIONARY>()
                    .AnyAsync(x => x.CSTATE == "A" && x.CPARENT == "TestFixtureSupplier" && x.CDIC_CODE == supplier);
                if (!supplierExists)
                    throw new Exception("供应商不存在，请从下拉选项中选择。");

                var location = dto.location.Trim();
                // 校验库位唯一性时排除当前记录本身；已报废的测试架不再占用库位
                var productionModel = stock.CPRODUCTION_MODEL?.Trim();
                var locationExists = await db.Queryable<TBL_TEST_FIXTURE_STOCK>()
                    .AnyAsync(x => x.CID != stock.CID && x.CLOCATION == location && x.CSTATE == "A" && x.CFIXTURE_STATUS != "已报废"
                        && (string.IsNullOrEmpty(productionModel) || x.CPRODUCTION_MODEL == productionModel));
                if (locationExists)
                    throw new Exception(string.IsNullOrEmpty(productionModel)
                        ? $"库位[{location}]已被占用，请更换库位。"
                        : $"库位[{location}]已存在生产型号[{productionModel}]的测试架，请更换库位或生产型号。");

                var now = DateTime.Now;
                var stockDate = DateTime.TryParse(dto.stockDate, out var parsedDate)
                    ? parsedDate.Date
                    : stock.CSTOCK_DATE;
                var account = GetCurrentAccount();

                var reports = (dto.acceReports ?? new List<TestFixtureAcceReportDto>())
                    .Where(x => !string.IsNullOrWhiteSpace(x.CFILE_PATH))
                    .Select(x => new
                    {
                        CFILE_PATH = x.CFILE_PATH!.Trim(),
                        CFILENAME = string.IsNullOrWhiteSpace(x.CFILENAME)
                            ? (Path.GetFileName(x.CFILE_PATH) ?? string.Empty)
                            : x.CFILENAME.Trim(),
                        CFILE_SIZE = x.CFILE_SIZE,
                        CFILE_EXTENSION = string.IsNullOrWhiteSpace(x.CFILE_EXTENSION)
                            ? (Path.GetExtension(x.CFILENAME ?? x.CFILE_PATH ?? string.Empty) ?? string.Empty)
                            : x.CFILE_EXTENSION.Trim()
                    })
                    .GroupBy(x => x.CFILE_PATH)
                    .Select(g => g.First())
                    .ToList();

                await db.Ado.BeginTranAsync();
                try
                {
                    await db.Updateable<TBL_TEST_FIXTURE_STOCK>()
                        .SetColumns(x => new TBL_TEST_FIXTURE_STOCK
                        {
                            CSTOCK_DATE = stockDate,
                            CLOCATION = location,
                            CSUPPLIER = supplier,
                            CFIXTURE_POINTS = dto.fixturePoints,
                            CLIFE_COUNT = dto.lifeCount,
                            CALARM_COUNT = dto.alarmCount,
                            CUSER_MODIFIED = account,
                            CDATETIME_MODIFIED = now
                        })
                        .Where(x => x.CID == stock.CID)
                        .ExecuteCommandAsync();

                    // 同步验收报告：保留仍存在的文件，新增本次上传的文件，移除已删除的文件
                    var existingReports = await db.Queryable<TBL_TEST_FIXTURE_ACCE_REPORT>()
                        .Where(x => x.CTEST_FIXTURE_STOCK_ID == stock.CID && x.CSTATE == "A")
                        .ToListAsync();
                    var existingPaths = existingReports
                        .Select(x => x.CFILE_PATH)
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Select(x => x!.Trim())
                        .ToHashSet(StringComparer.Ordinal);

                    var incomingPaths = reports.Select(x => x.CFILE_PATH).ToHashSet(StringComparer.Ordinal);

                    var removedIds = existingReports
                        .Where(x => string.IsNullOrWhiteSpace(x.CFILE_PATH) || !incomingPaths.Contains(x.CFILE_PATH.Trim()))
                        .Select(x => x.CID)
                        .ToList();
                    if (removedIds.Count > 0)
                    {
                        await db.Updateable<TBL_TEST_FIXTURE_ACCE_REPORT>()
                            .SetColumns(x => new TBL_TEST_FIXTURE_ACCE_REPORT
                            {
                                CSTATE = "D",
                                CUSER_MODIFIED = account,
                                CDATETIME_MODIFIED = now
                            })
                            .Where(x => removedIds.Contains(x.CID))
                            .ExecuteCommandAsync();
                    }

                    var newReports = reports
                        .Where(x => !existingPaths.Contains(x.CFILE_PATH))
                        .Select(x => new TBL_TEST_FIXTURE_ACCE_REPORT
                        {
                            CID = YitIdHelper.NextId(),
                            CTEST_FIXTURE_STOCK_ID = stock.CID,
                            CFILE_PATH = x.CFILE_PATH,
                            CFILENAME = x.CFILENAME,
                            CFILE_SIZE = x.CFILE_SIZE,
                            CFILE_EXTENSION = x.CFILE_EXTENSION,
                            CSTATE = "A",
                            CUSER_CREATED = account,
                            CDATETIME_CREATED = now,
                            CUSER_MODIFIED = account,
                            CDATETIME_MODIFIED = now
                        })
                        .ToList();
                    if (newReports.Count > 0)
                        await db.Insertable(newReports).ExecuteCommandAsync();

                    await db.Ado.CommitTranAsync();
                }
                catch
                {
                    try { await db.Ado.RollbackTranAsync(); } catch { }
                    throw;
                }

                result.Success = true;
                result.Content = "编辑成功！";
                result.Datas = new { stock.CID, CLOCATION = location };
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 删除入库记录：逻辑删除测试架台账（CSTATE=D），并将关联申请单的已入库数量减 1。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> DeleteFixtureStock(TestFixtureIdRequestDto dto)
        {
            var result = new FunctionResult();
            try
            {
                if (dto == null || dto.CID <= 0)
                    throw new Exception("测试架记录不能为空。");

                var db = DBProvider.MainDB;
                var stock = await db.Queryable<TBL_TEST_FIXTURE_STOCK>()
                    .Where(x => x.CID == dto.CID && x.CSTATE == "A")
                    .FirstAsync();
                if (stock == null)
                    throw new Exception("测试架记录不存在。");

                var now = DateTime.Now;
                var account = GetCurrentAccount();

                await db.Ado.BeginTranAsync();
                try
                {
                    await db.Updateable<TBL_TEST_FIXTURE_STOCK>()
                        .SetColumns(x => new TBL_TEST_FIXTURE_STOCK
                        {
                            CSTATE = "D",
                            CUSER_MODIFIED = account,
                            CDATETIME_MODIFIED = now
                        })
                        .Where(x => x.CID == stock.CID)
                        .ExecuteCommandAsync();

                    // 关联的验收报告一并逻辑删除，避免残留孤立数据
                    await db.Updateable<TBL_TEST_FIXTURE_ACCE_REPORT>()
                        .SetColumns(x => new TBL_TEST_FIXTURE_ACCE_REPORT
                        {
                            CSTATE = "D",
                            CUSER_MODIFIED = account,
                            CDATETIME_MODIFIED = now
                        })
                        .Where(x => x.CTEST_FIXTURE_STOCK_ID == stock.CID && x.CSTATE == "A")
                        .ExecuteCommandAsync();

                    // 申请单已入库数量减 1，最小为 0
                    var apply = await db.Queryable<TBL_TEST_FIXTURE_APPLY>()
                        .Where(x => x.CID == stock.CAPPLY_ID && x.CSTATE == "A")
                        .FirstAsync();
                    if (apply != null)
                    {
                        apply.CSTOCK_IN_QTY = Math.Max((apply.CSTOCK_IN_QTY ?? 0) - 1, 0);
                        apply.CUSER_MODIFIED = account;
                        apply.CDATETIME_MODIFIED = now;
                        await db.Updateable(apply).ExecuteCommandAsync();
                    }

                    await db.Ado.CommitTranAsync();
                }
                catch
                {
                    try { await db.Ado.RollbackTranAsync(); } catch { }
                    throw;
                }

                result.Success = true;
                result.Content = "删除成功！";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 查询指定测试架入库记录的验收报告清单（检验报告）。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetAcceReportList(long stockId)
        {
            var result = new FunctionResult();
            try
            {
                if (stockId <= 0)
                    throw new Exception("测试架记录不能为空。");

                var db = DBProvider.MainDB;
                var rows = await db.Queryable<TBL_TEST_FIXTURE_ACCE_REPORT>()
                    .Where(x => x.CTEST_FIXTURE_STOCK_ID == stockId && x.CSTATE == "A")
                    .OrderBy(x => x.CDATETIME_CREATED)
                    .Select(x => new
                    {
                        x.CID,
                        fileName = x.CFILENAME,
                        fileExtension = x.CFILE_EXTENSION,
                        fileSize = x.CFILE_SIZE,
                        filePath = x.CFILE_PATH,
                        createdTime = x.CDATETIME_CREATED
                    })
                    .ToListAsync();

                result.Success = true;
                result.Datas = rows;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 组装测试架清单查询：供应商按字典名称关联，日期条件按“小于等于”过滤。
        /// </summary>
        private ISugarQueryable<TBL_TEST_FIXTURE_STOCK, TBL_SYS_DICTIONARY> BuildFixtureStockQuery(ISqlSugarClient db,
            string? applyNo, string? location, string? productionModel, string? fixtureStatus, string? customerCode,
            string? fixtureType, string? supplier, string? stockStartDate, string? stockEndDate,
            string? lastUsedTime, string? lastMaintainTime)
        {
            var query = db.Queryable<TBL_TEST_FIXTURE_STOCK, TBL_SYS_DICTIONARY>((s, d) => new object[]
                {
                    JoinType.Left,
                    s.CSUPPLIER == d.CDIC_CODE && d.CPARENT == "TestFixtureSupplier" && d.CSTATE == "A"
                })
                .Where((s, d) => s.CSTATE == "A")
                .WhereIF(!string.IsNullOrWhiteSpace(applyNo), (s, d) => s.CAPPLY_NO.Contains(applyNo))
                .WhereIF(!string.IsNullOrWhiteSpace(location), (s, d) => s.CLOCATION.Contains(location))
                .WhereIF(!string.IsNullOrWhiteSpace(productionModel), (s, d) => s.CPRODUCTION_MODEL != null && s.CPRODUCTION_MODEL.Contains(productionModel))
                .WhereIF(!string.IsNullOrWhiteSpace(fixtureStatus), (s, d) => s.CFIXTURE_STATUS == fixtureStatus)
                .WhereIF(!string.IsNullOrWhiteSpace(customerCode), (s, d) => s.CCUSTOMER_CODE != null && s.CCUSTOMER_CODE.Contains(customerCode))
                .WhereIF(!string.IsNullOrWhiteSpace(fixtureType), (s, d) => s.CFIXTURE_TYPE == fixtureType)
                // 供应商支持按字典编码或字典名称模糊匹配
                .WhereIF(!string.IsNullOrWhiteSpace(supplier), (s, d) => s.CSUPPLIER.Contains(supplier) || (d.CDIC_NAME != null && d.CDIC_NAME.Contains(supplier)));

            if (DateTime.TryParse(stockStartDate, out var stockFrom))
                query = query.Where((s, d) => s.CSTOCK_DATE >= stockFrom.Date);
            if (DateTime.TryParse(stockEndDate, out var stockTo))
                query = query.Where((s, d) => s.CSTOCK_DATE <= stockTo.Date.AddDays(1).AddSeconds(-1));

            // 最后使用时间/最后保养时间：取小于等于所选日期的记录，未使用/未保养的记录不参与匹配
            if (DateTime.TryParse(lastUsedTime, out var lastUsed))
                query = query.Where((s, d) => s.CLAST_USED_TIME != null && s.CLAST_USED_TIME <= lastUsed.Date.AddDays(1).AddSeconds(-1));
            if (DateTime.TryParse(lastMaintainTime, out var lastMaintain))
                query = query.Where((s, d) => s.CLAST_MAINTAIN_TIME != null && s.CLAST_MAINTAIN_TIME <= lastMaintain.Date.AddDays(1).AddSeconds(-1));

            return query.OrderByDescending((s, d) => s.CDATETIME_CREATED);
        }

        /// <summary>
        /// 读取当前登录人姓名，缺少姓名声明时回退到登录账号。
        /// </summary>
        private string GetCurrentDisplayName()
        {
            var account = GetCurrentAccount();
            var displayName = DBProvider.MainDB.Queryable<TBL_SYS_USER>()
                .Where(x => x.CUSER_NAME != null && x.CUSER_NAME.ToLower() == account)
                .Select(x => x.CDISPLAY_NAME)
                .First();

            return displayName;
        }

        /// <summary>
        /// 测试架维修记录分页查询：支持报修人、报修时间区间、库位、生产型号、维修状态筛选。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetRepairList(string? reportUser, string? location, string? productionModel,
            string? fixStatus, string? repairStartDate, string? repairEndDate,
            int pageIndex = 1, int pageSize = 10)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                RefAsync<int> totalCount = 0;
                var rows = await BuildRepairQuery(db, reportUser, location, productionModel, fixStatus,
                        repairStartDate, repairEndDate)
                    .Select((r, s) => new TestFixtureRepairListDto
                    {
                        CID = r.CID,
                        fixtureId = r.CFIXTURE_ID,
                        location = r.CLOCATION,
                        // 生产型号优先取报修记录快照，历史数据回退到测试架台账
                        productionModel = SqlFunc.IsNull(r.CPRODUCTION_MODEL, s.CPRODUCTION_MODEL),
                        reportAccount = r.CREPORT_ACCOUNT,
                        reportUser = r.CREPORT_NAME,
                        reportTime = r.CREPORT_TIME,
                        fixStatus = r.CREPAIR_STATUS,
                        fixAccount = r.CREPAIR_ACCOUNT,
                        fixUser = r.CREPAIR_NAME,
                        fixTime = r.CREPAIR_TIME,
                        abnormalDesc = r.CABNORMAL_DESC,
                        abnormalReason = r.CREPAIR_CAUSE,
                        handleMeasure = r.CREPAIR_MEASURE
                    })
                    .ToPageListAsync(pageIndex, pageSize, totalCount);

                await FillUserDisplayNamesAsync(rows);

                result.TotalRows = totalCount;
                result.Success = true;
                result.Datas = rows;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 导出用：按查询条件返回全部维修记录（不分页），供前端生成 Excel。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetRepairListExport(string? reportUser, string? location,
            string? productionModel, string? fixStatus, string? repairStartDate, string? repairEndDate)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var rows = await BuildRepairQuery(db, reportUser, location, productionModel, fixStatus,
                        repairStartDate, repairEndDate)
                    .Select((r, s) => new TestFixtureRepairListDto
                    {
                        CID = r.CID,
                        fixtureId = r.CFIXTURE_ID,
                        location = r.CLOCATION,
                        productionModel = s.CPRODUCTION_MODEL,
                        reportAccount = r.CREPORT_ACCOUNT,
                        reportUser = r.CREPORT_NAME,
                        reportTime = r.CREPORT_TIME,
                        fixStatus = r.CREPAIR_STATUS,
                        fixAccount = r.CREPAIR_ACCOUNT,
                        fixUser = r.CREPAIR_NAME,
                        fixTime = r.CREPAIR_TIME,
                        abnormalDesc = r.CABNORMAL_DESC,
                        abnormalReason = r.CREPAIR_CAUSE,
                        handleMeasure = r.CREPAIR_MEASURE
                    })
                    .ToListAsync();

                await FillUserDisplayNamesAsync(rows);

                result.TotalRows = rows.Count;
                result.Success = true;
                result.Datas = rows;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 维修：回填异常原因、处理措施，状态改为已维修，并把对应库位的测试架状态改为正常。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> FinishRepair(TestFixtureFinishRepairDto dto)
        {
            var result = new FunctionResult();
            try
            {
                if (dto == null)
                    throw new Exception("维修参数不能为空。");
                if (dto.repairId <= 0)
                    throw new Exception("报修记录不能为空。");
                if (string.IsNullOrWhiteSpace(dto.abnormalReason))
                    throw new Exception("异常原因不能为空。");
                if (string.IsNullOrWhiteSpace(dto.handleMeasure))
                    throw new Exception("处理措施不能为空。");

                var db = DBProvider.MainDB;
                var repair = await db.Queryable<TBL_TEST_FIXTURE_REPAIR>()
                    .Where(x => x.CID == dto.repairId && x.CSTATE == "A")
                    .FirstAsync();
                if (repair == null)
                    throw new Exception("报修记录不存在。");
                if (repair.CREPAIR_STATUS == "已维修")
                    throw new Exception("该报修记录已维修，请勿重复提交。");

                var now = DateTime.Now;
                var account = GetCurrentAccount();
                await db.Ado.BeginTranAsync();
                await db.Updateable<TBL_TEST_FIXTURE_REPAIR>()
                    .SetColumns(x => new TBL_TEST_FIXTURE_REPAIR
                    {
                        CREPAIR_CAUSE = dto.abnormalReason.Trim(),
                        CREPAIR_MEASURE = dto.handleMeasure.Trim(),
                        CREPAIR_STATUS = "已维修",
                        CREPAIR_ACCOUNT = account,
                        CREPAIR_NAME = GetCurrentDisplayName(),
                        CREPAIR_TIME = now,
                        CUSER_MODIFIED = account,
                        CDATETIME_MODIFIED = now
                    })
                    .Where(x => x.CID == repair.CID)
                    .ExecuteCommandAsync();

                // 维修完成，测试架恢复可用状态
                await db.Updateable<TBL_TEST_FIXTURE_STOCK>()
                    .SetColumns(x => new TBL_TEST_FIXTURE_STOCK
                    {
                        CFIXTURE_STATUS = "正常",
                        CUSER_MODIFIED = account,
                        CDATETIME_MODIFIED = now
                    })
                    .Where(x => x.CID == repair.CFIXTURE_ID)
                    .ExecuteCommandAsync();
                await db.Ado.CommitTranAsync();

                result.Success = true;
                result.Content = "维修完成！";
            }
            catch (Exception ex)
            {
                try { await DBProvider.MainDB.Ado.RollbackTranAsync(); } catch { }
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 组装维修记录查询：关联测试架台账以支持生产型号筛选，按报修时间倒序。
        /// </summary>
        private ISugarQueryable<TBL_TEST_FIXTURE_REPAIR, TBL_TEST_FIXTURE_STOCK> BuildRepairQuery(ISqlSugarClient db,
            string? reportUser, string? location, string? productionModel, string? fixStatus,
            string? repairStartDate, string? repairEndDate)
        {
            var query = db.Queryable<TBL_TEST_FIXTURE_REPAIR, TBL_TEST_FIXTURE_STOCK>(
                    (r, s) => new object[]
                    {
                        JoinType.Left,
                        r.CFIXTURE_ID == s.CID && s.CSTATE == "A"
                    })
                .Where((r, s) => r.CSTATE == "A")
                .WhereIF(!string.IsNullOrWhiteSpace(reportUser), (r, s) => r.CREPORT_NAME != null && r.CREPORT_NAME.Contains(reportUser))
                .WhereIF(!string.IsNullOrWhiteSpace(location), (r, s) => r.CLOCATION != null && r.CLOCATION.Contains(location))
                .WhereIF(!string.IsNullOrWhiteSpace(productionModel), (r, s) => (r.CPRODUCTION_MODEL != null && r.CPRODUCTION_MODEL.Contains(productionModel))
                    || (s.CPRODUCTION_MODEL != null && s.CPRODUCTION_MODEL.Contains(productionModel)))
                .WhereIF(!string.IsNullOrWhiteSpace(fixStatus), (r, s) => r.CREPAIR_STATUS == fixStatus);

            if (DateTime.TryParse(repairStartDate, out var from))
                query = query.Where((r, s) => r.CREPORT_TIME >= from.Date);
            if (DateTime.TryParse(repairEndDate, out var to))
                query = query.Where((r, s) => r.CREPORT_TIME <= to.Date.AddDays(1).AddSeconds(-1));

            return query.OrderByDescending((r, s) => r.CREPORT_TIME);
        }

        /// <summary>
        /// 按工号左关联 TBL_SYS_USER.CUSER_NAME，关联上取 CDISPLAY_NAME 替换报修人/维修人，未关联上保留原记录中的姓名。
        /// </summary>
        private async Task FillUserDisplayNamesAsync(List<TestFixtureRepairListDto> rows)
        {
            if (rows == null || rows.Count == 0) return;

            var accounts = rows
                .SelectMany(x => new[] { x.reportAccount, x.fixAccount })
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x!.Trim())
                .Distinct()
                .ToList();
            if (accounts.Count == 0) return;

            var users = await DBProvider.MainDB.Queryable<TBL_SYS_USER>()
                .Where(x => x.CUSER_NAME != null && accounts.Contains(x.CUSER_NAME))
                .Select(x => new { x.CUSER_NAME, x.CDISPLAY_NAME })
                .ToListAsync();

            var displayNames = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            foreach (var user in users)
            {
                if (string.IsNullOrWhiteSpace(user.CUSER_NAME) || string.IsNullOrWhiteSpace(user.CDISPLAY_NAME))
                    continue;
                var key = user.CUSER_NAME.Trim();
                if (!displayNames.ContainsKey(key))
                    displayNames[key] = user.CDISPLAY_NAME;
            }
            if (displayNames.Count == 0) return;

            foreach (var row in rows)
            {
                row.reportUser = ResolveUserName(row.reportAccount, row.reportUser, displayNames);
                row.fixUser = ResolveUserName(row.fixAccount, row.fixUser, displayNames);
            }
        }

        /// <summary>
        /// 关联到用户时取用户显示名，否则沿用原记录中的姓名。
        /// </summary>
        private static string? ResolveUserName(string? account, string? originName, Dictionary<string, string?> displayNames)
        {
            if (!string.IsNullOrWhiteSpace(account) && displayNames.TryGetValue(account.Trim(), out var displayName))
                return displayName;
            return originName;
        }

        /// <summary>
        /// 测试架使用记录分页查询：支持库位、生产型号、使用日期区间筛选，生产型号取测试架台账。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetUseRecordList(string? location, string? productionModel,
            string? startDate, string? endDate, int pageIndex = 1, int pageSize = 10)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                RefAsync<int> totalCount = 0;
                var rows = await BuildUseRecordQuery(db, location, productionModel, startDate, endDate)
                    .Select((u, s) => new TestFixtureUseRecordListDto
                    {
                        CID = u.CID,
                        fixtureId = u.CFIXTURE_ID,
                        location = u.CLOCATION,
                        productionModel = s.CPRODUCTION_MODEL,
                        useCount = u.CUSE_COUNT,
                        useAccount = u.CUSER_CREATED,
                        useDate = u.CDATETIME_CREATED
                    })
                    .ToPageListAsync(pageIndex, pageSize, totalCount);

                await FillUseRecordUserNamesAsync(rows);

                result.TotalRows = totalCount;
                result.Success = true;
                result.Datas = rows;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 导出用：按查询条件返回全部使用记录（不分页），供前端生成 Excel。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetUseRecordListExport(string? location, string? productionModel,
            string? startDate, string? endDate)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var rows = await BuildUseRecordQuery(db, location, productionModel, startDate, endDate)
                    .Select((u, s) => new TestFixtureUseRecordListDto
                    {
                        CID = u.CID,
                        fixtureId = u.CFIXTURE_ID,
                        location = u.CLOCATION,
                        productionModel = s.CPRODUCTION_MODEL,
                        useCount = u.CUSE_COUNT,
                        useAccount = u.CUSER_CREATED,
                        useDate = u.CDATETIME_CREATED
                    })
                    .ToListAsync();

                await FillUseRecordUserNamesAsync(rows);

                result.TotalRows = rows.Count;
                result.Success = true;
                result.Datas = rows;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 录入前校验库位：返回库位上的测试架清单及其已使用次数、预警次数，供按生产型号定位唯一测试架。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetLocationFixtureInfo(string? location)
        {
            var result = new FunctionResult();
            try
            {
                var loc = location?.Trim();
                if (string.IsNullOrEmpty(loc))
                    throw new Exception("库位不能为空。");

                var db = DBProvider.MainDB;
                var stocks = await db.Queryable<TBL_TEST_FIXTURE_STOCK>()
                    .Where(x => x.CLOCATION == loc && x.CSTATE == "A" && x.CFIXTURE_STATUS == "正常")
                    .ToListAsync();

                var info = new TestFixtureLocationInfoDto { location = loc };
                info.fixtures = stocks
                    .Select(x => new TestFixtureLocationFixtureDto
                    {
                        fixtureId = x.CID,
                        productionModel = x.CPRODUCTION_MODEL,
                        fixtureStatus = x.CFIXTURE_STATUS,
                        usedCount = x.CUSED_COUNT,
                        alarmCount = x.CALARM_COUNT,
                        lifeCount = x.CLIFE_COUNT
                    })
                    .ToList();

                // 同一库位可存放多个测试架，兼容旧逻辑：取状态正常的一条作为库位默认信息
                var normal = stocks.FirstOrDefault(x => x.CFIXTURE_STATUS == "正常");
                var current = normal ?? stocks.FirstOrDefault(x => x.CFIXTURE_STATUS != "已报废");
                if (current != null)
                {
                    info.hasFixture = true;
                    info.fixtureStatus = current.CFIXTURE_STATUS;
                    info.usedCount = current.CUSED_COUNT;
                    info.alarmCount = current.CALARM_COUNT;
                    info.lifeCount = current.CLIFE_COUNT;
                    info.productionModel = current.CPRODUCTION_MODEL;
                }
                else if (stocks.Count > 0)
                {
                    // 该库位上的测试架均已报废，需要重新入库后才能使用
                    info.fixtureStatus = "已报废";
                }

                result.Success = true;
                result.Datas = info;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 新增使用记录：写入记录后累加台账已使用次数，并刷新最后使用时间。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> AddUseRecord(TestFixtureUseRecordRequestDto dto)
        {
            var result = new FunctionResult();
            try
            {
                if (dto == null)
                    throw new Exception("使用记录参数不能为空。");
                if (string.IsNullOrWhiteSpace(dto.location))
                    throw new Exception("库位不能为空。");
                if (dto.useCount <= 0)
                    throw new Exception("使用次数必须为大于0的正整数。");

                var db = DBProvider.MainDB;
                var stock = await ResolveNormalFixtureAsync(db, dto.location, dto.productionModel);
                var now = DateTime.Now;
                var account = GetCurrentAccount();

                await db.Ado.BeginTranAsync();
                await db.Insertable(new TBL_TEST_FIXTURE_USE_RECORD
                {
                    CID = YitIdHelper.NextId(),
                    CFIXTURE_ID = stock.CID,
                    CLOCATION = stock.CLOCATION,
                    CUSE_COUNT = dto.useCount,
                    CSTATE = "A",
                    CUSER_CREATED = account,
                    CDATETIME_CREATED = now,
                    CUSER_MODIFIED = account,
                    CDATETIME_MODIFIED = now
                }).ExecuteCommandAsync();

                await db.Updateable<TBL_TEST_FIXTURE_STOCK>()
                    .SetColumns(x => new TBL_TEST_FIXTURE_STOCK
                    {
                        CUSED_COUNT = stock.CUSED_COUNT + dto.useCount,
                        CLAST_USED_TIME = now,
                        CUSER_MODIFIED = account,
                        CDATETIME_MODIFIED = now
                    })
                    .Where(x => x.CID == stock.CID)
                    .ExecuteCommandAsync();
                await db.Ado.CommitTranAsync();

                result.Success = true;
                result.Content = "保存成功！";
                result.Datas = new { stock.CID, stock.CLOCATION };
            }
            catch (Exception ex)
            {
                try { await DBProvider.MainDB.Ado.RollbackTranAsync(); } catch { }
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 修改使用记录：先按原记录回退台账已使用次数，再按新库位、新次数累加，并刷新最后使用时间。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> UpdateUseRecord(TestFixtureUseRecordRequestDto dto)
        {
            var result = new FunctionResult();
            try
            {
                if (dto == null)
                    throw new Exception("使用记录参数不能为空。");
                if (dto.CID <= 0)
                    throw new Exception("使用记录不能为空。");
                if (string.IsNullOrWhiteSpace(dto.location))
                    throw new Exception("库位不能为空。");
                if (dto.useCount <= 0)
                    throw new Exception("使用次数必须为大于0的正整数。");

                var db = DBProvider.MainDB;
                var record = await db.Queryable<TBL_TEST_FIXTURE_USE_RECORD>()
                    .Where(x => x.CID == dto.CID && x.CSTATE == "A")
                    .FirstAsync();
                if (record == null)
                    throw new Exception("使用记录不存在。");

                var stock = await ResolveNormalFixtureAsync(db, dto.location, dto.productionModel);
                var oldStock = await db.Queryable<TBL_TEST_FIXTURE_STOCK>()
                    .Where(x => x.CID == record.CFIXTURE_ID && x.CSTATE == "A")
                    .FirstAsync();

                var now = DateTime.Now;
                var account = GetCurrentAccount();
                // 回退原记录占用的次数，避免重复累加
                var revertedCount = oldStock == null ? 0 : Math.Max(oldStock.CUSED_COUNT - record.CUSE_COUNT, 0);
                var newUsedCount = (oldStock != null && oldStock.CID == stock.CID ? revertedCount : stock.CUSED_COUNT) + dto.useCount;

                await db.Ado.BeginTranAsync();
                if (oldStock != null)
                {
                    await db.Updateable<TBL_TEST_FIXTURE_STOCK>()
                        .SetColumns(x => new TBL_TEST_FIXTURE_STOCK
                        {
                            CUSED_COUNT = revertedCount,
                            CUSER_MODIFIED = account,
                            CDATETIME_MODIFIED = now
                        })
                        .Where(x => x.CID == oldStock.CID)
                        .ExecuteCommandAsync();
                }

                await db.Updateable<TBL_TEST_FIXTURE_USE_RECORD>()
                    .SetColumns(x => new TBL_TEST_FIXTURE_USE_RECORD
                    {
                        CFIXTURE_ID = stock.CID,
                        CLOCATION = stock.CLOCATION,
                        CUSE_COUNT = dto.useCount,
                        CUSER_MODIFIED = account,
                        CDATETIME_MODIFIED = now
                    })
                    .Where(x => x.CID == record.CID)
                    .ExecuteCommandAsync();

                await db.Updateable<TBL_TEST_FIXTURE_STOCK>()
                    .SetColumns(x => new TBL_TEST_FIXTURE_STOCK
                    {
                        CUSED_COUNT = newUsedCount,
                        CLAST_USED_TIME = now,
                        CUSER_MODIFIED = account,
                        CDATETIME_MODIFIED = now
                    })
                    .Where(x => x.CID == stock.CID)
                    .ExecuteCommandAsync();
                await db.Ado.CommitTranAsync();

                result.Success = true;
                result.Content = "保存成功！";
            }
            catch (Exception ex)
            {
                try { await DBProvider.MainDB.Ado.RollbackTranAsync(); } catch { }
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 删除使用记录：逻辑删除，同时回退测试架台账已使用次数。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> DeleteUseRecord(TestFixtureIdRequestDto dto)
        {
            var result = new FunctionResult();
            try
            {
                if (dto == null || dto.CID <= 0)
                    throw new Exception("使用记录不能为空。");

                var db = DBProvider.MainDB;
                var record = await db.Queryable<TBL_TEST_FIXTURE_USE_RECORD>()
                    .Where(x => x.CID == dto.CID && x.CSTATE == "A")
                    .FirstAsync();
                if (record == null)
                    throw new Exception("使用记录不存在。");

                var stock = await db.Queryable<TBL_TEST_FIXTURE_STOCK>()
                    .Where(x => x.CID == record.CFIXTURE_ID && x.CSTATE == "A")
                    .FirstAsync();

                var now = DateTime.Now;
                var account = GetCurrentAccount();
                var revertedCount = stock == null ? 0 : Math.Max(stock.CUSED_COUNT - record.CUSE_COUNT, 0);

                await db.Ado.BeginTranAsync();
                await db.Updateable<TBL_TEST_FIXTURE_USE_RECORD>()
                    .SetColumns(x => new TBL_TEST_FIXTURE_USE_RECORD
                    {
                        CSTATE = "D",
                        CUSER_MODIFIED = account,
                        CDATETIME_MODIFIED = now
                    })
                    .Where(x => x.CID == record.CID)
                    .ExecuteCommandAsync();

                if (stock != null)
                {
                    await db.Updateable<TBL_TEST_FIXTURE_STOCK>()
                        .SetColumns(x => new TBL_TEST_FIXTURE_STOCK
                        {
                            CUSED_COUNT = revertedCount,
                            CUSER_MODIFIED = account,
                            CDATETIME_MODIFIED = now
                        })
                        .Where(x => x.CID == stock.CID)
                        .ExecuteCommandAsync();
                }
                await db.Ado.CommitTranAsync();

                result.Success = true;
                result.Content = "删除成功！";
            }
            catch (Exception ex)
            {
                try { await DBProvider.MainDB.Ado.RollbackTranAsync(); } catch { }
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 组装使用记录查询：左关联测试架台账取生产型号，支持库位、生产型号、使用日期区间筛选。
        /// </summary>
        private ISugarQueryable<TBL_TEST_FIXTURE_USE_RECORD, TBL_TEST_FIXTURE_STOCK> BuildUseRecordQuery(
            ISqlSugarClient db, string? location, string? productionModel, string? startDate, string? endDate)
        {
            var query = db.Queryable<TBL_TEST_FIXTURE_USE_RECORD, TBL_TEST_FIXTURE_STOCK>(
                    (u, s) => new object[]
                    {
                        JoinType.Left,
                        u.CFIXTURE_ID == s.CID
                    })
                .Where((u, s) => u.CSTATE == "A")
                .WhereIF(!string.IsNullOrWhiteSpace(location), (u, s) => u.CLOCATION.Contains(location))
                .WhereIF(!string.IsNullOrWhiteSpace(productionModel), (u, s) => s.CPRODUCTION_MODEL != null && s.CPRODUCTION_MODEL.Contains(productionModel));

            if (DateTime.TryParse(startDate, out var from))
                query = query.Where((u, s) => u.CDATETIME_CREATED >= from.Date);
            if (DateTime.TryParse(endDate, out var to))
                query = query.Where((u, s) => u.CDATETIME_CREATED <= to.Date.AddDays(1).AddSeconds(-1));

            return query.OrderByDescending((u, s) => u.CDATETIME_CREATED);
        }

        /// <summary>
        /// 按库位+生产型号取状态正常的测试架作为使用记录关联对象，定位不到或状态异常时抛出提示。
        /// 同一库位可存放多个测试架，未指定生产型号且库位存在多个正常测试架时不予通过。
        /// </summary>
        private async Task<TBL_TEST_FIXTURE_STOCK> ResolveNormalFixtureAsync(ISqlSugarClient db, string location, string? productionModel)
        {
            var loc = (location ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(loc))
                throw new Exception("库位不能为空。");
            var model = productionModel?.Trim();

            var stocks = await db.Queryable<TBL_TEST_FIXTURE_STOCK>()
                .Where(x => x.CLOCATION == loc && x.CSTATE == "A")
                .ToListAsync();

            var normals = stocks.Where(x => x.CFIXTURE_STATUS == "正常").ToList();

            if (!string.IsNullOrEmpty(model))
            {
                var matched = normals.FirstOrDefault(x => IsSameProductionModel(x.CPRODUCTION_MODEL, model));
                if (matched != null)
                    return matched;

                var other = stocks.FirstOrDefault(x => IsSameProductionModel(x.CPRODUCTION_MODEL, model));
                if (other != null)
                    throw new Exception($"库位[{loc}]生产型号[{model}]的测试架状态为[{other.CFIXTURE_STATUS}]，不能登记使用记录。");

                throw new Exception($"库位[{loc}]未找到生产型号[{model}]的测试架，请确认库位和生产型号是否正确。");
            }

            if (normals.Count == 1)
                return normals[0];
            if (normals.Count > 1)
                throw new Exception($"库位[{loc}]存在多个状态正常的测试架，请选择生产型号后再登记。");

            var abnormal = stocks.FirstOrDefault(x => x.CFIXTURE_STATUS != "已报废");
            if (abnormal != null)
                throw new Exception($"库位[{loc}]的测试架状态为[{abnormal.CFIXTURE_STATUS}]，不能登记使用记录。");

            throw new Exception($"库位[{loc}]未关联测试架，请确认库位是否正确。");
        }

        /// <summary>
        /// 生产型号比较：忽略首尾空格与大小写
        /// </summary>
        private static bool IsSameProductionModel(string? source, string target)
        {
            return string.Equals((source ?? string.Empty).Trim(), target.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 使用人显示名：按工号关联 TBL_SYS_USER.CUSER_NAME，关联不上时保留工号。
        /// </summary>
        private async Task FillUseRecordUserNamesAsync(List<TestFixtureUseRecordListDto> rows)
        {
            if (rows == null || rows.Count == 0) return;

            foreach (var row in rows)
                row.useUser = row.useAccount;

            var accounts = rows
                .Select(x => x.useAccount)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x!.Trim())
                .Distinct()
                .ToList();
            if (accounts.Count == 0) return;

            var users = await DBProvider.MainDB.Queryable<TBL_SYS_USER>()
                .Where(x => x.CUSER_NAME != null && accounts.Contains(x.CUSER_NAME))
                .Select(x => new { x.CUSER_NAME, x.CDISPLAY_NAME })
                .ToListAsync();

            var displayNames = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            foreach (var user in users)
            {
                if (string.IsNullOrWhiteSpace(user.CUSER_NAME) || string.IsNullOrWhiteSpace(user.CDISPLAY_NAME))
                    continue;
                var key = user.CUSER_NAME.Trim();
                if (!displayNames.ContainsKey(key))
                    displayNames[key] = user.CDISPLAY_NAME;
            }
            if (displayNames.Count == 0) return;

            foreach (var row in rows)
                row.useUser = ResolveUserName(row.useAccount, row.useAccount, displayNames);
        }

        /// <summary>
        /// 测试架保养分页查询：只返回状态正常，且超过3个月未使用、同时距离上次保养也超过3个月的测试架。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetMaintainList(string? location, string? productionModel,
            string? lastUsedTime, string? lastMaintainTime, int pageIndex = 1, int pageSize = 10)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                RefAsync<int> totalCount = 0;
                var rows = await BuildMaintainQuery(db, location, productionModel, lastUsedTime, lastMaintainTime)
                    .Select(s => new TestFixtureMaintainListDto
                    {
                        CID = s.CID,
                        location = s.CLOCATION,
                        productionModel = s.CPRODUCTION_MODEL,
                        fixtureType = s.CFIXTURE_TYPE,
                        lastUsedTime = s.CLAST_USED_TIME,
                        lastMaintainTime = s.CLAST_MAINTAIN_TIME
                    })
                    .ToPageListAsync(pageIndex, pageSize, totalCount);

                result.TotalRows = totalCount;
                result.Success = true;
                result.Datas = rows;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 导出用：按查询条件返回全部待保养测试架（不分页），供前端生成 Excel。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetMaintainListExport(string? location, string? productionModel,
            string? lastUsedTime, string? lastMaintainTime)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var rows = await BuildMaintainQuery(db, location, productionModel, lastUsedTime, lastMaintainTime)
                    .Select(s => new TestFixtureMaintainListDto
                    {
                        CID = s.CID,
                        location = s.CLOCATION,
                        productionModel = s.CPRODUCTION_MODEL,
                        fixtureType = s.CFIXTURE_TYPE,
                        lastUsedTime = s.CLAST_USED_TIME,
                        lastMaintainTime = s.CLAST_MAINTAIN_TIME
                    })
                    .ToListAsync();

                result.TotalRows = rows.Count;
                result.Success = true;
                result.Datas = rows;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 保养：为所选测试架批量新增保养记录，并把台账的最后保养时间刷新为本次保养时间。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> AddMaintainRecord(TestFixtureMaintainRequestDto dto)
        {
            var result = new FunctionResult();
            try
            {
                if (dto == null || dto.fixtureIds == null || dto.fixtureIds.Count == 0)
                    throw new Exception("请至少选择一条测试架数据。");

                var ids = dto.fixtureIds.Where(x => x > 0).Distinct().ToList();
                if (ids.Count == 0)
                    throw new Exception("请至少选择一条测试架数据。");

                var db = DBProvider.MainDB;
                var stocks = await db.Queryable<TBL_TEST_FIXTURE_STOCK>()
                    .Where(x => ids.Contains(x.CID) && x.CSTATE == "A")
                    .ToListAsync();
                if (stocks.Count == 0)
                    throw new Exception("所选测试架不存在，请刷新列表后重试。");

                var abnormalLocations = stocks
                    .Where(x => x.CFIXTURE_STATUS != "正常")
                    .Select(x => x.CLOCATION)
                    .ToList();
                if (abnormalLocations.Count > 0)
                    throw new Exception($"库位[{string.Join("、", abnormalLocations)}]的测试架状态不是正常，不能保养。");

                var now = DateTime.Now;
                var account = GetCurrentAccount();
                var name = GetCurrentDisplayName();
                var deadline = now.AddMonths(-3);
                var remark = dto.remark?.Trim();
                // 同一次批量保养共用一个保养时间，台账与保养记录保持一致
                var records = stocks
                    .Select(stock => new TBL_TEST_FIXTURE_MAINTAIN
                    {
                        CID = YitIdHelper.NextId(),
                        CFIXTURE_ID = stock.CID,
                        CLOCATION = stock.CLOCATION,
                        CPRODUCTION_MODEL = stock.CPRODUCTION_MODEL,
                        CMAINTAIN_TYPE = ResolveMaintainType(stock, deadline),
                        CMAINTAIN_TIME = now,
                        CMAINTAIN_ACCOUNT = account,
                        CMAINTAIN_NAME = name,
                        CREMARK = string.IsNullOrEmpty(remark) ? null : remark,
                        CSTATE = "A",
                        CUSER_CREATED = account,
                        CDATETIME_CREATED = now,
                        CUSER_MODIFIED = account,
                        CDATETIME_MODIFIED = now
                    })
                    .ToList();

                await db.Ado.BeginTranAsync();
                await db.Insertable(records).ExecuteCommandAsync();
                await db.Updateable<TBL_TEST_FIXTURE_STOCK>()
                    .SetColumns(x => new TBL_TEST_FIXTURE_STOCK
                    {
                        CLAST_MAINTAIN_TIME = now,
                        CUSER_MODIFIED = account,
                        CDATETIME_MODIFIED = now
                    })
                    .Where(x => ids.Contains(x.CID))
                    .ExecuteCommandAsync();
                await db.Ado.CommitTranAsync();

                result.Success = true;
                result.Content = $"保养成功，共处理{records.Count}条测试架！";
                result.Datas = new { count = records.Count };
            }
            catch (Exception ex)
            {
                try { await DBProvider.MainDB.Ado.RollbackTranAsync(); } catch { }
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 组装待保养查询：状态正常，且超过3个月未使用、同时距离上次保养也超过3个月；
        /// 即3个月内有过使用记录或保养记录的测试架都不进入清单。
        /// 从未使用/从未保养的以入库日期作为起算点，避免刚入库的测试架立刻出现在保养清单中。
        /// </summary>
        private ISugarQueryable<TBL_TEST_FIXTURE_STOCK> BuildMaintainQuery(ISqlSugarClient db,
            string? location, string? productionModel, string? lastUsedTime, string? lastMaintainTime)
        {
            var deadline = DateTime.Now.AddMonths(-3);

            var query = db.Queryable<TBL_TEST_FIXTURE_STOCK>()
                .Where(s => s.CSTATE == "A" && s.CFIXTURE_STATUS == "正常")
                // 超过3个月未使用
                .Where(s => (s.CLAST_USED_TIME == null && s.CSTOCK_DATE < deadline)
                    || (s.CLAST_USED_TIME != null && s.CLAST_USED_TIME < deadline))
                // 距离上次保养也超过3个月，3个月内保养过的不显示
                .Where(s => (s.CLAST_MAINTAIN_TIME == null && s.CSTOCK_DATE < deadline)
                    || (s.CLAST_MAINTAIN_TIME != null && s.CLAST_MAINTAIN_TIME < deadline))
                .WhereIF(!string.IsNullOrWhiteSpace(location), s => s.CLOCATION.Contains(location))
                .WhereIF(!string.IsNullOrWhiteSpace(productionModel), s => s.CPRODUCTION_MODEL != null && s.CPRODUCTION_MODEL.Contains(productionModel));

            // 最后使用时间/最后保养时间：取小于等于所选日期的记录，不参与匹配时空值记录排除
            if (DateTime.TryParse(lastUsedTime, out var lastUsed))
                query = query.Where(s => s.CLAST_USED_TIME != null && s.CLAST_USED_TIME <= lastUsed.Date.AddDays(1).AddSeconds(-1));
            if (DateTime.TryParse(lastMaintainTime, out var lastMaintain))
                query = query.Where(s => s.CLAST_MAINTAIN_TIME != null && s.CLAST_MAINTAIN_TIME <= lastMaintain.Date.AddDays(1).AddSeconds(-1));

            return query.OrderBy(s => new { s.CLAST_USED_TIME, s.CLAST_MAINTAIN_TIME });
        }

        /// <summary>
        /// 保养类型：超过3个月未使用的记为超期未使用保养，其余记为定期保养。
        /// </summary>
        private static string ResolveMaintainType(TBL_TEST_FIXTURE_STOCK stock, DateTime deadline)
        {
            var lastUsed = stock.CLAST_USED_TIME ?? stock.CSTOCK_DATE;
            return lastUsed < deadline ? "超期未使用保养" : "定期保养";
        }

        /// <summary>
        /// 测试架保养记录分页查询：支持库位、生产型号、保养日期（取小于等于所选日期的数据）筛选。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetMaintainRecordList(string? location, string? productionModel,
            string? maintainDate, int pageIndex = 1, int pageSize = 10)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                RefAsync<int> totalCount = 0;
                var rows = await BuildMaintainRecordQuery(db, location, productionModel, maintainDate)
                    .Select((m, s) => new TestFixtureMaintainRecordListDto
                    {
                        CID = m.CID,
                        fixtureId = m.CFIXTURE_ID,
                        location = m.CLOCATION,
                        // 生产型号优先取保养记录快照，历史数据回退到测试架台账
                        productionModel = SqlFunc.IsNull(m.CPRODUCTION_MODEL, s.CPRODUCTION_MODEL),
                        fixtureType = s.CFIXTURE_TYPE,
                        maintainAccount = m.CMAINTAIN_ACCOUNT,
                        maintainUser = m.CMAINTAIN_NAME,
                        maintainTime = m.CMAINTAIN_TIME,
                        maintainType = m.CMAINTAIN_TYPE,
                        remark = m.CREMARK
                    })
                    .ToPageListAsync(pageIndex, pageSize, totalCount);

                await FillMaintainRecordUserNamesAsync(rows);

                result.TotalRows = totalCount;
                result.Success = true;
                result.Datas = rows;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 导出用：按查询条件返回全部保养记录（不分页），供前端生成 Excel。
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetMaintainRecordListExport(string? location, string? productionModel,
            string? maintainDate)
        {
            var result = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var rows = await BuildMaintainRecordQuery(db, location, productionModel, maintainDate)
                    .Select((m, s) => new TestFixtureMaintainRecordListDto
                    {
                        CID = m.CID,
                        fixtureId = m.CFIXTURE_ID,
                        location = m.CLOCATION,
                        productionModel = SqlFunc.IsNull(m.CPRODUCTION_MODEL, s.CPRODUCTION_MODEL),
                        fixtureType = s.CFIXTURE_TYPE,
                        maintainAccount = m.CMAINTAIN_ACCOUNT,
                        maintainUser = m.CMAINTAIN_NAME,
                        maintainTime = m.CMAINTAIN_TIME,
                        maintainType = m.CMAINTAIN_TYPE,
                        remark = m.CREMARK
                    })
                    .ToListAsync();

                await FillMaintainRecordUserNamesAsync(rows);

                result.TotalRows = rows.Count;
                result.Success = true;
                result.Datas = rows;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 组装保养记录查询：左关联测试架台账取测试架类型，支持库位、生产型号、保养日期筛选。
        /// </summary>
        private ISugarQueryable<TBL_TEST_FIXTURE_MAINTAIN, TBL_TEST_FIXTURE_STOCK> BuildMaintainRecordQuery(
            ISqlSugarClient db, string? location, string? productionModel, string? maintainDate)
        {
            var query = db.Queryable<TBL_TEST_FIXTURE_MAINTAIN, TBL_TEST_FIXTURE_STOCK>(
                    (m, s) => new object[]
                    {
                        JoinType.Left,
                        m.CFIXTURE_ID == s.CID && s.CSTATE == "A"
                    })
                .Where((m, s) => m.CSTATE == "A")
                .WhereIF(!string.IsNullOrWhiteSpace(location), (m, s) => m.CLOCATION != null && m.CLOCATION.Contains(location))
                .WhereIF(!string.IsNullOrWhiteSpace(productionModel), (m, s) => (m.CPRODUCTION_MODEL != null && m.CPRODUCTION_MODEL.Contains(productionModel))
                    || (s.CPRODUCTION_MODEL != null && s.CPRODUCTION_MODEL.Contains(productionModel)));

            if (DateTime.TryParse(maintainDate, out var maintainTo))
                query = query.Where((m, s) => m.CMAINTAIN_TIME <= maintainTo.Date.AddDays(1).AddSeconds(-1));

            return query.OrderByDescending((m, s) => m.CMAINTAIN_TIME);
        }

        /// <summary>
        /// 保养人显示名：按工号关联 TBL_SYS_USER.CUSER_NAME，关联不上时保留保养记录中的姓名，再回退到工号。
        /// </summary>
        private async Task FillMaintainRecordUserNamesAsync(List<TestFixtureMaintainRecordListDto> rows)
        {
            if (rows == null || rows.Count == 0) return;

            foreach (var row in rows)
            {
                if (string.IsNullOrWhiteSpace(row.maintainUser))
                    row.maintainUser = row.maintainAccount;
            }

            var accounts = rows
                .Select(x => x.maintainAccount)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x!.Trim())
                .Distinct()
                .ToList();
            if (accounts.Count == 0) return;

            var users = await DBProvider.MainDB.Queryable<TBL_SYS_USER>()
                .Where(x => x.CUSER_NAME != null && accounts.Contains(x.CUSER_NAME))
                .Select(x => new { x.CUSER_NAME, x.CDISPLAY_NAME })
                .ToListAsync();

            var displayNames = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            foreach (var user in users)
            {
                if (string.IsNullOrWhiteSpace(user.CUSER_NAME) || string.IsNullOrWhiteSpace(user.CDISPLAY_NAME))
                    continue;
                var key = user.CUSER_NAME.Trim();
                if (!displayNames.ContainsKey(key))
                    displayNames[key] = user.CDISPLAY_NAME;
            }
            if (displayNames.Count == 0) return;

            foreach (var row in rows)
                row.maintainUser = ResolveUserName(row.maintainAccount, row.maintainUser, displayNames);
        }

        /// <summary>
        /// 上传测试架验收报告文件，返回文件存储信息，由入库接口统一保存到验收报告表。
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> UploadAcceReport([FromForm] IFormFile formFile)
        {
            var result = new FunctionResult();
            try
            {
                if (formFile == null || formFile.Length == 0)
                    throw new Exception("请选择要上传的文件。");

                var path = await _storageService.SaveFileAndRename(formFile, $"test-fixture-acce-report", StorageTypeEnum.MinIO);

                var minioEndpoint = Configuration.GetSection("Minio:Endpoint").Value?.Trim();
                var isSecureText = Configuration.GetSection("Minio:IsSecure").Value;
                var isSecure = string.Equals(isSecureText, "true", StringComparison.OrdinalIgnoreCase);
                var protocol = isSecure ? "https" : "http";
                var fullPath = string.IsNullOrWhiteSpace(minioEndpoint) ? path.CFILE_PATH : $"{protocol}://{minioEndpoint}/{path.CFILE_PATH}";

                result.Success = true;
                result.Datas = new
                {
                    CFILE_PATH = fullPath,
                    CFILENAME = formFile.FileName,
                    CFILE_SIZE = formFile.Length,
                    CFILE_EXTENSION = Path.GetExtension(formFile.FileName)
                };
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.ToString();
            }
            return result;
        }
    }
}
