using CI.Server.Infrastructure;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    [Route("api/EAP/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "EAP")]
    public class OverhaulController : BaseRepository<TBL_EAP_DC_STATUS>
    {
        private readonly ISqlSugarClient db;
        public OverhaulController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            db = DBProvider.MainDB;
        }


        /// <summary>
        /// 炬森设备检测结果上传接口
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunctionResult> SaveData(TBL_EAP_S_OVERHAUL_UPLOAD data)
        {
            FunctionResult functionResult = new FunctionResult();
            try
            {
                TBL_EAP_OVERHAUL_UPLOAD inserData = new TBL_EAP_OVERHAUL_UPLOAD()
                {
                    CID = YitIdHelper.NextId(),
                    CDATETIME_CREATED = DateTime.Now,
                    CUSER_CREATED = CurrentUserName,
                    CDATETIME_MODIFIED = DateTime.Now,
                    CUSER_MODIFIED = CurrentUserName,

                    CMACHINE_AOI = data.aoi,
                    CMACHINE_CODE = data.machine,
                    CITEM_NO = data.item,
                    CSTAGE = data.stage,
                    CLOT=data.lot,
                    CLAYER=data.layer,
                    CLAYERS=data.layers,
                    CUSER=data.@operator,
                    CBARCODE=data.barcode,
                    CBOARDCOUNT=data.boardCount,
                    CBOARDIDX=data.boardIdx,
                    CSTARTTIME=data.startTime,
                    CENDTIME=data.endTime,
                    SETCOUNT=data.setCount,
                    PCSCOUNT=data.pcsCount,
                    ISLAYERA=data.isLayerA,
                    ISSCRAP=data.isScrap,
                    DUAL=data.dual
                };

                List<TBL_EAP_OVERHAUL_UPLOAD_ITEM> listData = new List<TBL_EAP_OVERHAUL_UPLOAD_ITEM>();

                foreach (var item in data.defectList)
                {
                    TBL_EAP_OVERHAUL_UPLOAD_ITEM itemData = new TBL_EAP_OVERHAUL_UPLOAD_ITEM()
                    {
                        CID = YitIdHelper.NextId(),
                        CDATETIME_CREATED = DateTime.Now,
                        CUSER_CREATED = CurrentUserName,
                        CDATETIME_MODIFIED = DateTime.Now,
                        CUSER_MODIFIED = CurrentUserName,
                        AOIID= item.ID,
                        OverhaulId=inserData.CID,
                        AOICODE=item.code,
                        USERCODE=item.userCode,
                        USERTEXT=item.userTxt,
                        STRIPIDTXT=item.StripIdTxt,
                        PIECEIDTXT=item.PieceIdTxt,
                        IMGPATH=item.imgPath,
                        X=item.x,
                        Y=item.y,
                        CONFRIMTIME=item.confirmTime

                    };
                    listData.Add(itemData);
                }

                var datas = await db.Insertable<TBL_EAP_OVERHAUL_UPLOAD>(inserData).ExecuteCommandAsync();

                var datas1 = await db.Insertable<TBL_EAP_OVERHAUL_UPLOAD_ITEM>(listData).ExecuteCommandAsync();

                functionResult.Success = true;
                functionResult.Content = "数据上传成功!";
            }
            catch (Exception ex)
            {
                functionResult.Success = false;
                functionResult.Content = ex.Message;
            }
            return functionResult;
        }



        /// <summary>
        /// 检测结果上传对象
        /// </summary>
        public class TBL_EAP_S_OVERHAUL_UPLOAD
        {
            public string aoi { get; set; }
            public string item { get; set; }
            public string stage { get; set; }
            public string lot { get; set; }
            public string layer { get; set; }
            public string layers { get; set; }
            public string machine { get; set; }
            public string @operator { get; set; }
            public string barcode { get; set; }
            public string boardCount { get; set;}
            public  int boardIdx { get; set; }
            public string startTime { get; set; }
            public string endTime { get; set; }
            public int setCount { get; set; }
            public int pcsCount { get; set; }
            public int isLayerA { get; set; }
            public int isScrap { get; set; }
            public int dual { get; set; }

            public List<defectList> defectList { get; set; }


        }

        /// <summary>
        /// 报警上传对象
        /// </summary>
        public class defectList
        {

            public int ID { get; set; }
            public int code { get; set; }
            public int userCode{get;set;}
            public string userTxt { get; set; }
            public string StripIdTxt { get; set; }
            public string PieceIdTxt { get; set; }
            public string imgPath { get; set; }
            public decimal x { get; set; }
            public decimal y { get; set; }
            public DateTime confirmTime { get; set; }

        }

    }
}
