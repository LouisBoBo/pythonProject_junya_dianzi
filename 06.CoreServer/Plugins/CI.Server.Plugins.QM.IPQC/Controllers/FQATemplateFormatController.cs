using CI.Server.Infrastructure;
using CI.Server.Plugins.QM.IPQC.Bll;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System.Data;
using System.Diagnostics;

namespace CI.Server.Plugins.QM.IPQC
{
    [Route("api/qm/ipqc/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "IPQC")]
    public class FQATemplateFormatController : BaseRepository<TBL_NP_TEMPLATE>
    {
        public FQATemplateFormatController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 获取通用FQA详情导出
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetFQACommonDetail(string id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    FQADataDetailFormat bll = new FQADataDetailFormat(db);
                    rst.Datas = await bll.GetFQACommonDetail(id);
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
        /// 获取通用FQA详情导出(新)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetFQACommonDetailNew(string id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    FQADataDetailFormat bll = new FQADataDetailFormat(db);
                    var dt = await bll.GetFQACommonDetail(id);
                    int layerCount = 0;
                    int requireCount = 0;
                    //int measureCount = 0;

                    //int measure1Count = 0;
                    //int measure2Count = 0;
                    //int measure3Count = 0;
                    //int measure4Count = 0;
                    //int measure5Count = 0;
                    //int measure6Count = 0;

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            var layer = row["层别"];
                            if (layer != null)
                            {
                                var layerStr = layer.ToString();
                                var layerStrSplitCount = layerStr.Split(';').Length;
                                layerCount = layerStrSplitCount > layerCount ? layerStrSplitCount : layerCount;
                            }

                            var require = row["要求"];
                            if (require != null)
                            {
                                var requireStr = require.ToString();
                                var requireStrSplitCount = requireStr.Split(';').Length;
                                requireCount = requireStrSplitCount > requireCount ? requireStrSplitCount : requireCount;
                            }
                            //if (dt.Columns.Contains("实测"))
                            //{
                            //    var measure = row["实测"];
                            //    if (measure != null)
                            //    {
                            //        var measureStr = measure.ToString();
                            //        var measureStrSplitCount = measureStr.Split(';').Length;
                            //        measureCount = measureStrSplitCount > measureCount ? measureStrSplitCount : measureCount;
                            //    }
                            //}

                            //if (dt.Columns.Contains("实测1"))
                            //{
                            //    var measure1 = row["实测1"];
                            //    if (measure1 != null)
                            //    {
                            //        var measure1Str = measure1.ToString();
                            //        var measure1StrSplitCount = measure1Str.Split(';').Length;
                            //        measure1Count = measure1StrSplitCount > measure1Count ? measure1StrSplitCount : measure1Count;
                            //    }
                            //}

                            //if (dt.Columns.Contains("实测2"))
                            //{
                            //    var measure2 = row["实测2"];
                            //    if (measure2 != null)
                            //    {
                            //        var measure2Str = measure2.ToString();
                            //        var measure2StrSplitCount = measure2Str.Split(';').Length;
                            //        measure2Count = measure2StrSplitCount > measure2Count ? measure2StrSplitCount : measure2Count;
                            //    }
                            //}

                            //if (dt.Columns.Contains("实测3"))
                            //{
                            //    var measure3 = row["实测3"];
                            //    if (measure3 != null)
                            //    {
                            //        var measure3Str = measure3.ToString();
                            //        var measure3StrSplitCount = measure3Str.Split(';').Length;
                            //        measure3Count = measure3StrSplitCount > measure3Count ? measure3StrSplitCount : measure3Count;
                            //    }
                            //}

                            //if (dt.Columns.Contains("实测4"))
                            //{
                            //    var measure4 = row["实测4"];
                            //    if (measure4 != null)
                            //    {
                            //        var measure4Str = measure4.ToString();
                            //        var measure4StrSplitCount = measure4Str.Split(';').Length;
                            //        measure4Count = measure4StrSplitCount > measure4Count ? measure4StrSplitCount : measure4Count;
                            //    }
                            //}

                            //if (dt.Columns.Contains("实测5"))
                            //{
                            //    var measure5 = row["实测5"];
                            //    if (measure5 != null)
                            //    {
                            //        var measure5Str = measure5.ToString();
                            //        var measure5StrSplitCount = measure5Str.Split(';').Length;
                            //        measure5Count = measure5StrSplitCount > measure5Count ? measure5StrSplitCount : measure5Count;
                            //    }
                            //}

                            //if (dt.Columns.Contains("实测6"))
                            //{
                            //    var measure6 = row["实测6"];
                            //    if (measure6 != null)
                            //    {
                            //        var measure6Str = measure6.ToString();
                            //        var measure6StrSplitCount = measure6Str.Split(';').Length;
                            //        measure6Count = measure6StrSplitCount > measure6Count ? measure6StrSplitCount : measure6Count;
                            //    }
                            //}

                        }

                        for (int i = 0; i < layerCount; i++)
                        {
                            dt.Columns.Add("层别" + (i + 1));
                        }

                        for (int i = 0; i < requireCount; i++)
                        {
                            dt.Columns.Add("要求" + (i + 1));
                        }

                        //for (int i = 0; i < measureCount; i++)
                        //{
                        //    dt.Columns.Add("实测" + (i + 1));
                        //}


                        foreach (DataRow row in dt.Rows)
                        {
                            var layer = row["层别"];
                            if (layer != null)
                            {
                                var layerStr = layer.ToString();
                                var layerStrSplit = layerStr.Split(';');
                                for (int j = 0; j < layerStrSplit.Length; j++)
                                {
                                    row["层别" + (j + 1)] = layerStrSplit[j];
                                }
                            }

                            var require = row["要求"];
                            if (require != null)
                            {
                                var requireStr = require.ToString();
                                var requireStrSplit = requireStr.Split(';');
                                for (int j = 0; j < requireStrSplit.Length; j++)
                                {
                                    row["要求" + (j + 1)] = requireStrSplit[j];
                                }
                            }

                            //if (dt.Columns.Contains("实测"))
                            //{
                            //    var measure = row["实测"];
                            //    if (measure != null)
                            //    {
                            //        var measureStr = measure.ToString();
                            //        var measureStrSplit = measureStr.Split(';');
                            //        for (int j = 0; j < measureStrSplit.Length; j++)
                            //        {
                            //            dt.Columns.Add("实测" + (j + 1));
                            //            row["实测" + (j + 1)] = measureStrSplit[j];
                            //        }
                            //    }
                            //}

                            if (dt.Columns.Contains("实测2"))
                            {
                                var measure2 = row["实测2"];
                                if (measure2 != null)
                                {
                                    var measure2Str = measure2.ToString();
                                    var measure2StrSplit = measure2Str.Split(';');
                                    for (int j = 0; j < measure2StrSplit.Length; j++)
                                    {
                                        dt.Columns.Add("实测2_" + (j + 1));
                                        row["实测2_" + (j + 1)] = measure2StrSplit[j];
                                    }
                                }
                            }

                            if (dt.Columns.Contains("实测3"))
                            {
                                var measure3 = row["实测3"];
                                if (measure3 != null)
                                {
                                    var measure3Str = measure3.ToString();
                                    var measure3StrSplit = measure3Str.Split(';');
                                    for (int j = 0; j < measure3StrSplit.Length; j++)
                                    {
                                        dt.Columns.Add("实测3_" + (j + 1));
                                        row["实测3_" + (j + 1)] = measure3StrSplit[j];
                                    }
                                }
                            }

                            if (dt.Columns.Contains("实测4"))
                            {
                                var measure4 = row["实测4"];
                                if (measure4 != null)
                                {
                                    var measure4Str = measure4.ToString();
                                    var measure4StrSplit = measure4Str.Split(';');
                                    for (int j = 0; j < measure4StrSplit.Length; j++)
                                    {
                                        dt.Columns.Add("实测4_" + (j + 1));
                                        row["实测4_" + (j + 1)] = measure4StrSplit[j];
                                    }
                                }
                            }

                            if (dt.Columns.Contains("实测5"))
                            {
                                var measure5 = row["实测5"];
                                if (measure5 != null)
                                {
                                    var measure5Str = measure5.ToString();
                                    var measure5StrSplit = measure5Str.Split(';');
                                    for (int j = 0; j < measure5StrSplit.Length; j++)
                                    {
                                        dt.Columns.Add("实测5_" + (j + 1));
                                        row["实测5_" + (j + 1)] = measure5StrSplit[j];
                                    }
                                }
                            }

                            if (dt.Columns.Contains("实测6"))
                            {
                                var measure6 = row["实测6"];
                                if (measure6 != null)
                                {
                                    var measure6Str = measure6.ToString();
                                    var measure6StrSplit = measure6Str.Split(';');
                                    for (int j = 0; j < measure6StrSplit.Length; j++)
                                    {
                                        dt.Columns.Add("实测6_" + (j + 1));
                                        row["实测6_" + (j + 1)] = measure6StrSplit[j];
                                    }
                                }
                            }

                            if (dt.Columns.Contains("实测1"))
                            {
                                var measure1 = row["实测1"];
                                if (measure1 != null)
                                {
                                    var measure1Str = measure1.ToString();
                                    var measure1StrSplit = measure1Str.Split(';');
                                    for (int j = 0; j < measure1StrSplit.Length; j++)
                                    {
                                        dt.Columns.Add("实测1_" + (j + 1));
                                        row["实测1_" + (j + 1)] = measure1StrSplit[j];
                                    }
                                }
                            }

                        }
                    }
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
        /// 获取测厚仪校正记录导出
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetFQAThicknessTestDetail(string id)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                using (var db = DBProvider.MainDB)
                {
                    FQADataDetailFormat bll = new FQADataDetailFormat(db);
                    rst.Datas = await bll.GetFQAThicknessTestDetail(id);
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
        /// 获取切片记录导出
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        //[HttpGet]
        //public async Task<FunctionResult> GetFQASliceDetail(string id)
        //{
        //    FunctionResult rst = new FunctionResult();
        //    try
        //    {
        //        using (var db = DBProvider.MainDB)
        //        {
        //            FQADataDetailFormat bll = new FQADataDetailFormat(db);
        //            rst.Datas = await bll.GetFQAThicknessTestDetail(id);
        //        }
        //        rst.Success = true;
        //    }
        //    catch (Exception ex)
        //    {
        //        rst.Success = false;
        //        rst.Content = ex.Message;
        //    }
        //    return rst;
        //}
    }
}
