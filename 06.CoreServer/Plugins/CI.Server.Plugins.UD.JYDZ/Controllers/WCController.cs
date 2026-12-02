using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Infrastructure.Helpers;
using CI.Server.Plugins.ProjectManager;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nest;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Utilities;
using SqlSugar;
using System.Collections.Generic;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    /// <summary>
    /// 设备  时间：2024年8月10日
    /// </summary>
    [Route("api/jydz/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class WCController : BaseRepository<TBL_BD_WC_INFO>
    {

        ChangeSeqHelper helper = new ChangeSeqHelper();

        /// <summary>
        /// 构造方法
        /// </summary>
        /// <param name="unitOfWork">工作单元</param>
        /// <param name="httpContext">上下文访问</param>
        public WCController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext)
           : base(unitOfWork, httpContext)
        { }


        /// <summary>
        /// 查找工作中心信息的子节点 By 工作中心ID  
        /// </summary>
        /// <param name="cid">工作中心id</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> GetWcByID(long cid)
        {

            var fr = new FunctionResult();
            try
            {
                var ListDatas = new List<TBL_BD_WC_INFO>();

                var list = DBProvider.MainDB.Queryable<TBL_BD_WC_INFO>().ToTree(it => it.Children, it => it.CPARENT, cid);
                ListDatas.AddRange(list);

                fr.Datas = ListDatas.OrderBy(t => t.CWC_NAME).ToList();
                fr.Content = "操作成功";
            }
            catch (Exception ex)
            {
                fr.Success = false;
                fr.Content = ex.Message;
            }

            return fr;
        }



        /// <summary>
        /// 查询所有车间
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> Get_WC_Info()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.
                    GetDataTableAsync($@"  SELECT a.CID CWC_ID,a.CWC_NO,a.CWC_NAME FROM dbo.TBL_BD_WC a INNER JOIN dbo.TBL_SYS_DICTIONARY b ON a.CWC_TYPE=b.CID
                                           WHERE b.CDIC_CODE='WORKSHOP' OR a.CWC_NAME LIKE '%实验室%' ORDER BY a.CID");
                rst.Success = true;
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
        /// 根据车间ID查询已绑定的部门
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> Get_ORG_Info(long CWC_ID)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.
                    GetDataTableAsync($@"   SELECT a.CID,a.CORG_ID,c.CORG_NO,c.CORG_NAME FROM dbo.TBL_SYS_CWC_ORG_MAP a LEFT JOIN dbo.TBL_BD_WC b ON a.CWC_ID=b.CID
                          LEFT JOIN dbo.TBL_SYS_ORGANIZATION c ON a.CORG_ID=c.CID WHERE a.CWC_ID={CWC_ID}");
                rst.Success = true;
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
        /// 车间关联部门提交
        /// </summary>
        /// <param name="listmodel"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> GetBandCWC_ORG(List<TBL_SYS_CWC_ORG_MAP> listmodel)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                List<string> listCheck = new List<string>();//获取所有已经添加的部门

                foreach (var item in listmodel)
                {
                    var data = await DBProvider.MainDB.Queryable<TBL_SYS_CWC_ORG_MAP>().Where(x => x.CORG_ID == item.CORG_ID).FirstAsync();
                    //if (data != null)
                    //{
                    //    listCheck.Add(item.CORG_NAME);
                    //}
                }

                //if (listCheck.Count > 0)
                //{
                //    string[] array = listCheck.ToArray();
                //    string result = string.Join(",", array);

                //    rst.Success = false;
                //    rst.Content = "当前部门已绑定,不能重复添加:"+ result;
                //    return rst;
                //}

                var datas = await DBProvider.MainDB.Insertable<TBL_SYS_CWC_ORG_MAP>(listmodel).ExecuteCommandAsync();

                rst.Success = true;
                rst.Content = "操作成功!";
            }
            catch (Exception)
            {

                throw;
            }

            return rst;
        }


        /// <summary>
        /// 移除绑定部门
        /// </summary>
        /// <param name="CWC_ID"></param>
        /// <param name="CORG_ID"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> DeleteBandCWC_ORG(long CWC_ID, long CORG_ID)
        {
            FunctionResult rst = new FunctionResult();
            try
            {

                TBL_SYS_CWC_ORG_MAP mapModel = await DBProvider.MainDB.Queryable<TBL_SYS_CWC_ORG_MAP>().Where(x => x.CWC_ID == CWC_ID && x.CORG_ID == CORG_ID).FirstAsync();

                var datas = await DBProvider.MainDB.Deleteable<TBL_SYS_CWC_ORG_MAP>(mapModel).ExecuteCommandAsync();

                rst.Success = true;
                rst.Content = "移除成功!";
            }
            catch (Exception ex)
            {
                rst.Success = true;
                rst.Content = ex.Message;
                return rst;
            }

            return rst;
        }




        /// <summary>
        /// 查询人员资格统计报表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> Get_QUALIFICATION_COUNT()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var page = await DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTableAsync("SP_Get_QUALIFICATION_COUNT");

                rst.Datas = page;
            }
            catch (Exception)
            {

                throw;
            }

            return rst;
        }

        /// <summary>
        /// 查看资格证明细
        /// </summary>
        /// <param name="CORG_NAME"></param>
        /// <param name="CQUALIFICATION"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<FunctionResult> Get_QUALIFICATION_Detail(string CORG_NAME, string CQUALIFICATION, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();

                var datas = await DBProvider.MainDB.Queryable<TBL_BD_QUALIFICATION, TBL_SYS_USER, TBL_SYS_USER_ORG_MAP, Models.TBL_SYS_ORGANIZATION, TBL_SYS_CWC_ORG_MAP, TBL_BD_WC>((a, b, c, d, e, f) => new object[]
                { JoinType.Inner, a.CUSER_NO == b.CUSER_NAME, JoinType.Inner, b.CID == c.CUSER_ID,
                    JoinType.Left, c.CORG_ID == d.CID,JoinType.Left,d.CID==e.CORG_ID,JoinType.Left,e.CWC_ID==f.CID})
                     .Where((a, b, c, d, e, f) => f.CWC_NAME == CORG_NAME && a.CQUALIFICATION == CQUALIFICATION)

                     .OrderBy((a, b, c, d) => a.CDATETIME_CREATED, OrderByType.Desc)
                     .Select((a, b, c, d, e, f) => new
                     {
                         f.CWC_NAME,
                         a.CUSER_NO,
                         b.CDISPLAY_NAME,
                         a.CQUALIFICATION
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
        /// 获取IPQC模板
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetIPQC_TEMP_NAME(string condition, string TempType, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                if (TempType == "FQA")
                {
                    //只查询模板类型=FQA模板
                    var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>()
                    .Where(a =>a.CTEMPLATE_TYPE_ID==11)
                    .Select(a => new
                    {
                        CTEMPLATE_ID = a.CID,
                        a.CDATETIME_CREATED,
                        a.CTEMPLATE_CODE,
                        a.CTEMPLATE_NAME,
                        a.CTEMPLATE_DESC,
                        a.CTEMPLATE_VERSION
                    })
                    .OrderBy(a => a.CDATETIME_CREATED, SqlSugar.OrderByType.Desc)
                    .ToPageListAsync(pageIndex, pageSize, totalCount);
                    rst.TotalRows = totalCount;
                    rst.Datas = datas;
                }
                else if (TempType == "PC")
                {
                    var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>()
                    .Where(a => a.CTEMPLATE_TYPE_ID == 6)
                    .Select(a => new
                    {
                        CTEMPLATE_ID = a.CID,
                        a.CDATETIME_CREATED,
                        a.CTEMPLATE_CODE,
                        a.CTEMPLATE_NAME,
                        a.CTEMPLATE_DESC,
                        a.CTEMPLATE_VERSION
                    })
                    .OrderBy(a => a.CDATETIME_CREATED, SqlSugar.OrderByType.Desc)
                    .ToPageListAsync(pageIndex, pageSize, totalCount);
                    rst.TotalRows = totalCount;
                    rst.Datas = datas;
                }
                else
                {
                    //只查询模板类型=IPQC模板
                    var datas = await DBProvider.MainDB.Queryable<TBL_NP_TEMPLATE>()
                    .Where(a => a.CTEMPLATE_TYPE_ID == 3 && a.CTEMPLATE_NAME.Contains(TempType) && (SqlFunc.IsNull(a.CTEMPLATE_CODE, "") + a.CTEMPLATE_NAME).Contains(condition))
                    .Select(a => new
                    {
                        CTEMPLATE_ID = a.CID,
                        a.CDATETIME_CREATED,
                        a.CTEMPLATE_CODE,
                        a.CTEMPLATE_NAME,
                        a.CTEMPLATE_DESC,
                        a.CTEMPLATE_VERSION
                    })
                    .OrderBy(a => a.CDATETIME_CREATED, SqlSugar.OrderByType.Desc)
                    .ToPageListAsync(pageIndex, pageSize, totalCount);
                    rst.TotalRows = totalCount;
                    rst.Datas = datas;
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
        /// 选择车间
        /// </summary>
        /// <returns></returns>
        public async Task<FunctionResult> GetStationDatas()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_EAP_STATION>().Where(a=>a.CSTATION_CODE== "SERVER-WATER-01")
                    .Select((a) => new TBL_EAP_STATION
                    {
                         CID=a.CID,
                        CSTATION_CODE=a.CSTATION_CODE,
                        CSTATION_NAME=a.CSTATION_NAME
                    }).ToListAsync();
                rst.Success = true;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = true;
                rst.Content = ex.Message;
            }
            return rst;
        }
        /// <summary>
        /// 通过车间获取设备
        /// </summary>
        /// <param name="stationId"></param>
        /// <returns></returns>
        public async Task<FunctionResult> GetWcByStation(string stationId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = new RefAsync<int>();
                var datas = await DBProvider.MainDB.Ado.
                    GetDataTableAsync($@"   SELECT a.CDEVICE_NO,a.CDEVICE_NAME FROM TBL_EAP_DEVICE a INNER JOIN TBL_EAP_DEVICE_VIEW b ON a.CDEVICE_NAME=b.CDEVICE_NAME
                                WHERE a.CSTATION_ID='{stationId}'
                                GROUP BY a.CDEVICE_NO,a.CDEVICE_NAME");
                rst.Success = true;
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
        /// 水平线碎片图
        /// </summary>
        /// <param name="charting">产品加工信息BARDATA、状态分布PIE、碎片图BAR</param>
        /// <param name="deviceNo">设备编号</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns></returns>
        public FunctionResult GetDateTimeStatus(string charting, string deviceNo, DateTime startTime, DateTime endTime)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrEmpty(deviceNo))
                {
                    rst.Success = false;
                    rst.Content = "设备编号不能为空！";
                    return rst;
                }
                var p1 = new SugarParameter("@MachineNo", deviceNo);
                var p2 = new SugarParameter("@StartTime", startTime);
                var p3 = new SugarParameter("@EndTime", endTime);
                var p4 = new SugarParameter("@Charting", charting);
                var datas = DBProvider.MainDB.Ado.UseStoredProcedure().GetDataTable("SP_EAP_HORIZONTAL_DIAGRAM", p1, p2, p3, p4);
                rst.Datas = datas;
                rst.Success = true;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        private class TBL_EAP_STATION
        {
            public string CID { get; set; }
            public string CSTATION_CODE { get; set; }

            public string CSTATION_NAME { get; set; }
        }





    }
}
