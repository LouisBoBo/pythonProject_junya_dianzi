using CI.Server.Infrastructure;
using CI.Server.Plugins.Common.Common;
using CI.Server.Plugins.UD.JYDZ.Domain;
using CI.Server.Plugins.UD.JYDZ.DTO;
using CI.Server.Plugins.UD.JYDZ.Models;
using CI.Server.Plugins.Common.Utils;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    [Route("api/JYDZ/[controller]/[action]")]
    public class ProductRepairController : BaseRepository<TBL_ProductRepair>
    {
        IConfiguration Cfg;
        FunctionResult result = new FunctionResult();
        public ProductRepairController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IConfiguration configuration, ILoggerFactory loggerFactory)
            : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
            Cfg = configuration;
        }

        [HttpPost]
        public dynamic SaveProductRepair(TBL_ProductRepair dto)
        {
            WebApiLogger.Write(nameof(ProductRepairController), nameof(SaveProductRepair), dto);
            try
            {
                DataTable dt = new CommonDomain(DBProvider.MainDB).GetUserInfo(CurrentUserName);
                if (dt.Rows.Count > 0)
                {
                    dto.CUSER_CREATED = CurrentUserName;
                    dto.CNAME_CREATED = dt.Rows[0]["CDISPLAY_NAME"].ToString();
                    dto.CUSER_MODIFIED = CurrentUserName;
                    dto.CNAME_MODIFIED = dt.Rows[0]["CDISPLAY_NAME"].ToString();

                    if ((dto.CRepairUser ?? "") == "")
                    {
                        dto.CRepairUser = CurrentUserName;
                        dto.CRepairName = dt.Rows[0]["CDISPLAY_NAME"].ToString();
                    }
                }
                dto.CRepairTime = DateTime.Now;
                dto.CMachineNo = CurrentUserName;
                new ProductRepairDomain().SaveProductRepair(DBProvider.MainDB, dto);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        [HttpPost]
        public dynamic SaveProductRepairBatch(ProductRepairDto dto)
        {
            WebApiLogger.Write(nameof(ProductRepairController), nameof(SaveProductRepairBatch), dto);
            try
            {
                string userNo = "", userName = "";
                DateTime repairTime = DateTime.Now;

                if (dto.BarcodeList == null || dto.BarcodeList.Count == 0)
                {
                    result.Success = false;
                    result.Content = "条码列表不能为空！";
                    return result;
                }

                DataTable dt = new CommonDomain(DBProvider.MainDB).GetUserInfo(CurrentUserName);
                if (dt.Rows.Count > 0)
                {
                    userNo = CurrentUserName;
                    userName = dt.Rows[0]["CDISPLAY_NAME"].ToString();
                }

                List<TBL_ProductRepair> list=new List<TBL_ProductRepair>();

                dto.BarcodeList.ForEach(barcode => {
                    TBL_ProductRepair item=new TBL_ProductRepair();
                    item.CDATETIME_CREATED = repairTime;
                    item.CUSER_CREATED = userNo;
                    item.CNAME_CREATED = userName;
                    item.CDATETIME_MODIFIED = repairTime;
                    item.CUSER_MODIFIED = userNo;
                    item.CNAME_MODIFIED = userName;
                    item.CRepairType = dto.RepairType;
                    item.CBarcode = barcode.PNL;
                    item.CLotNo = barcode.LotNo;
                    item.CItem_No = barcode.PrNo+barcode.Ver;
                    item.CBarCodeType = "PNL";

                    if ((item.CRepairUser ?? "") == "")
                    {
                        item.CRepairUser = userNo;
                        item.CRepairName = userName;
                    }
                    item.CRepairTime = repairTime;
                    item.CMachineNo = dto.MachineNo;
                    list.Add(item);
                });
                new ProductRepairDomain().SaveProductRepairBatch(DBProvider.MainDB, list);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        [HttpGet]
        public dynamic GetDictionaryList(string parent= "PRepair")
        {
            WebApiLogger.Write(nameof(ProductRepairController), nameof(GetDictionaryList), new { parent });
            try
            {
                result.Datas = new ProductRepairDomain().GetDictionaryList(DBProvider.MainDB, parent);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        [HttpGet]
        public dynamic GetBarcodeInfo(string barcode)
        {
            WebApiLogger.Write(nameof(ProductRepairController), nameof(GetBarcodeInfo), new { barcode });
            try
            {
                var data= new ProductRepairDomain().GetBarcodeInfo(DBProvider.MainDB, barcode);
                if (data != null)
                {
                    result.Datas = data;
                }
                else 
                { 
                    result.Success = false;
                    result.Content = $"MES系统未查到条码【{barcode}】！";
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        [HttpGet]
        public dynamic GetBarcodeList(int nums, string machineNo)
        {
            WebApiLogger.Write(nameof(ProductRepairController), nameof(GetBarcodeList), new { nums, machineNo });
            try
            {
                result.Datas= new ProductRepairDomain().GetBarcodeList(DBProvider.MainDB, nums, machineNo);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }
    }
}
