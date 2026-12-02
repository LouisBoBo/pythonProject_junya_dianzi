using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Infrastructure.Domain.IServices.Storage;
using CI.Server.Infrastructure.Domain.Services.Storage;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    /// <summary>
    /// 资产管理
    /// </summary>
    [Route("api/JYDZ/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Package")]
    public class AssetManageMentController : BaseRepository<TBL_EAM_EQUIPMENT_MODEL>
    {
        readonly IStorageService storageService;
        public AssetManageMentController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory, IStorageService storageService) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            // PluginCode = PluginConsts.PluginCode;
            this.storageService = storageService;
        }


        /// <summary>
        /// 资产型号管理查询
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAll_EAM_EquipMentData(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();

                var datas = await DBProvider.MainDB.Queryable<TBL_EAM_EQUIPMENT_MODEL, TBL_EAM_EQUIPMENT_TYPE, TBL_EAM_EQUIPMENT_BRAND>((a, b, c) => new object[] { JoinType.Left, a.CEQUIPMENT_TYPE == b.CID, JoinType.Left, a.CEQUIPMENT_BRAND_ID == c.CID })
                      .Where((a) => (SqlFunc.IsNull(a.CEQUIPMENT_MODEL_CODE, "") + SqlFunc.IsNull(a.CEQUIPMENT_MODEL_NAME, "") +
                      SqlFunc.IsNull(a.CEQUIPMENT_MODEL_NAME, "")).Contains(condition))
                       .OrderBy((a) => a.CID, OrderByType.Asc)
                       .Select((a, b, c) => new
                       {
                           a.CID,
                           a.CEQUIPMENT_MODEL_CODE,
                           a.CEQUIPMENT_MODEL_NAME,
                           a.CEQUIPMENT_MODEL_DESC,
                           b.CEQUIPMENT_TYPE_NAME,
                           CEQUIPMENT_TYPE_ID = a.CEQUIPMENT_TYPE,
                           CEQUIPMENT_BRAND_ID = a.CEQUIPMENT_BRAND_ID,
                           c.CBRAND_NAME,
                           a.CSTATUS,
                           a.CIMAGE_PATH
                       }).ToPageListAsync(pageIndex, pageSize, totalCount);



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
        /// 资产型号新增
        /// </summary>
        /// <param name="Model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddEAM_EquipMentData(TBL_EAM_EQUIPMENT_MODEL Model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var result = await DBProvider.MainDB.Insertable<TBL_EAM_EQUIPMENT_MODEL>(Model).ExecuteCommandAsync();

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


        /// <summary>
        /// 资产型号修改
        /// </summary>
        /// <param name="Model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UpdateEAM_EquipMentData(TBL_EAM_EQUIPMENT_MODEL Model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var result = await DBProvider.MainDB.Updateable<TBL_EAM_EQUIPMENT_MODEL>(Model).ExecuteCommandAsync();

                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新数据失败！";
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
        /// 资产定义查询(上表格)
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllAssetData(string condition, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();

                var datas = await DBProvider.MainDB.Queryable<TBL_EAM_ASSET, TBL_BD_SUPPLIER>((a, b) => new object[] { JoinType.Left, a.CSUPPLIER_ID == b.CID })
                      .Where((a) => (SqlFunc.IsNull(a.CASSET_NO, "") + SqlFunc.IsNull(a.CASSET_NAME, "")).Contains(condition))
                       .OrderBy((a) => a.CID, OrderByType.Asc)
                       .Select((a, b) => new
                       {
                           a.CID,
                           a.CASSET_NO,
                           a.CASSET_NAME,
                           a.CMANUFACTURER,
                           b.CSUPPLIER_NAME,
                           a.CREMARK,
                           a.CSTATUS,
                           a.CSUPPLIER_ID,
                           a.CSUPPLIER_BARCODE,
                           a.CENTER_DATE
                       }).ToPageListAsync(pageIndex, pageSize, totalCount);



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
        /// 根据资产ID查询关联的分类
        /// </summary>
        /// <param name="CID"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetAllAssetTypeData(long CID)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();

                var datas = await DBProvider.MainDB.Queryable<TBL_EAM_ASSET_TYPE, TBL_EAM_ASSET_TYPE_LINK>((a, b) => new object[] { JoinType.Left, a.CID == b.CASSET_TYPE_ID })
                       .Where((a, b) => b.CASSET_ID == CID)
                       .Select((a, b) => new
                       {
                           a.CID,
                           a.CASSET_TYPE_NO,
                           a.CASSET_TYPE_NAME,
                           a.CASSET_TYPE_DESC,
                           a.CSTATUS
                       }).ToListAsync();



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
        /// 资产定义新增
        /// </summary>
        /// <param name="Model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddEAM_ASSETData(TBL_EAM_ASSET Model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var result = await DBProvider.MainDB.Insertable<TBL_EAM_ASSET>(Model).ExecuteCommandAsync();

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


        /// <summary>
        /// 资产定义修改
        /// </summary>
        /// <param name="Model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UpdateEAM_ASSETData(TBL_EAM_ASSET Model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var result = await DBProvider.MainDB.Updateable<TBL_EAM_ASSET>(Model).ExecuteCommandAsync();

                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "更新数据失败！";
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
        /// 资产定义 分类关联
        /// </summary>
        /// <param name="ListModel"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> AddEAM_SETTypeTData(List<TBL_EAM_ASSET_TYPE_LINK> ListModel)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                //TBL_EAM_ASSET_TYPE_LINK model = new TBL_EAM_ASSET_TYPE_LINK();

                //foreach (var item in ListModel)
                //{
                //    model.CASSET_ID = item.CASSET_ID;
                //    model.CASSET_TYPE_ID = item.CASSET_TYPE_ID;
                //}

                bool isflag = false;
                foreach (var item in ListModel)
                {
                    var Count = await DBProvider.MainDB.Queryable<TBL_EAM_ASSET_TYPE_LINK>().Where(a => a.CASSET_ID ==item.CASSET_ID && a.CASSET_TYPE_ID==item.CASSET_TYPE_ID).FirstAsync();
                    if (Count != null)
                    {
                        isflag = true;
                    }
                }
                if (isflag)
                {
                    rst.Success = false;
                    rst.Content = "不能重复关联！";
                    return rst;
                }



                //if (Count != null)
                //{

                //    rst.Success = false;
                //    rst.Content =  "不能重复关联！";
                //    return rst;
                //}

                var result = await DBProvider.MainDB.Insertable<TBL_EAM_ASSET_TYPE_LINK>(ListModel).ExecuteCommandAsync();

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

        /// <summary>
        /// 资产定义 取消分类关联
        /// </summary>
        /// <param name="CID"></param>
        /// <param name="CASSET_TYPE_ID"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> DeleteEAM_SETTypeTData(long CID, long CASSET_TYPE_ID)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var ModelLink = await DBProvider.MainDB.Queryable<TBL_EAM_ASSET_TYPE_LINK>().Where(a => a.CASSET_ID == CID && a.CASSET_TYPE_ID == CASSET_TYPE_ID).ToListAsync();

                var result = await DBProvider.MainDB.Deleteable<TBL_EAM_ASSET_TYPE_LINK>(ModelLink).ExecuteCommandAsync();

                if (result < 1)
                {
                    rst.Success = false;
                    rst.Content = "取消关联失败！";
                    return rst;
                }
                rst.Success = true;
                rst.Content = "取消关联成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }




        /// <summary>
        /// 上传图片 
        /// </summary>
        /// <param name="formFile"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> UploadImages(IFormFile formFile)
        {
            var path = await storageService.SaveFile(formFile, "assetimages", Infrastructure.Domain.Enums.StorageTypeEnum.MinIO);
            return new FunctionResult { Datas = path };

        }


        async Task<List<string>> GetCodeByRule(string RuleCode, int qty)
        {
            List<string> lists = new List<string>();
            try
            {
                var model = DBProvider.MainDB.Ado.GetDataTable($@"select top(1)* from TBL_BD_RULE where CRULE_NO='{RuleCode}'");
                var Id = model.Rows[0]["CID"].ToString();

                Auto_Rule_Model wwmodel = new Auto_Rule_Model() { ruleID = long.Parse(Id), qty = qty };
                var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/bd/RuleGenerator/GetCodeByRuleID", wwmodel);
                if (rst1 != null && rst1.Data.Datas != null)
                {
                    for (int i = 0; i < qty; i++)
                    {
                        var test2 = rst1.Data.Datas[i];
                        if (test2 != null)
                        {
                            lists.Add(test2.ToString());
                        }
                        else
                        {
                            lists.Add(RuleCode + "_" + Guid.NewGuid().ToString().Replace("-", ""));
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < qty; i++)
                    {
                        lists.Add(RuleCode + "_" + Guid.NewGuid().ToString().Replace("-", ""));
                    }
                }
            }
            catch (Exception ex)
            {
                for (int i = 0; i < qty; i++)
                {
                    lists.Add(RuleCode + "_" + Guid.NewGuid().ToString().Replace("-", ""));
                }
            }
            return lists;
        }

        public class Auto_Rule_Model
        {
            public long ruleID { get; set; }
            public Dictionary<string, string> dicParam { get; set; }
            public int qty { get; set; }
            public bool isUpdate { get; set; } = true;
        }


    }
}
