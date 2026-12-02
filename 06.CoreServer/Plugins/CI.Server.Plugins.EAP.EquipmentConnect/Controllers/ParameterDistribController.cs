using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Plugins.EAP.AVI.Models;
using CI.Server.Plugins.EAP.EquipmentConnect.Bll;
using CI.Server.Plugins.EAP.EquipmentConnect.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Server.IIS.Core;
using NPOI.OpenXmlFormats.Wordprocessing;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SqlSugar;
using System.Net.NetworkInformation;
using static CI.Server.Plugins.EAP.EquipmentConnect.Bll.CieapConnect;

namespace CI.Server.Plugins.EAP.EquipmentConnect.Controllers
{

    /// <summary>
    /// 数据采集
    /// </summary>
    [Route("/api/EAP/EquipmentConnect/[action]")]
    [ApiExplorerSettings(GroupName = "EquipmentConnect")]
    public class ParameterDistribController : BaseRepository<TBL_EAP_CURRENT_DATA>
	{

        

		public ParameterDistribController(IUnitOfWork unitOfWork, ILoggerFactory loggerFactory) : base(unitOfWork, loggerFactory)
		{
		}

		/// <summary>
		/// 转向机转向
		/// </summary>
		/// <param name="param"></param>
		/// <returns></returns>
		[HttpPost]
        public async Task<FunctionResult> TrasnferAngle(EapSteering param)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                string PlcIp = "192.168.101.86";//转向机设备IP地址
                // 检测转向机通讯是否正常
                if (!PingHost(PlcIp))//判断是设备是否开启
                {
                    //throw new Exception("连接转向机异常");
                }

                string sendMsg = "";
                using (var db = DBProvider.MainDB)
                {
                    //获取转向机当前的模式
                    string isvalue = await db.Queryable<TBL_EAP_CURRENT_DATA>()
                        .Where(i => i.CTAG_ID == 103230001)
                        .Select(i => i.CVALUE)
                        .FirstAsync();

                    if (isvalue != "1")
                    {
                        throw new Exception("转向机当前处于手动模式，不允许操作");
                    }
                    // 下发转向参数
                    ModelEapData Issued = new ModelEapData();//实例化下发参数
                    Issued.data = "压合车间/裁磨后转向机-1/转向角度"; //下发地址
                    Issued.value = param.Angle.ToString(); //下发值
                    sendMsg = await Plc(Issued);//将参数下发到对应PLC
                }
                rst.Success = true;
                rst.Content = "下发成功";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;

            }
            return rst;
        }

        private bool PingHost(string ipAddress)
        {
            try
            {
                using (Ping ping = new Ping())
                {
                    PingReply reply = ping.Send(ipAddress, 1000); // 超时时间设为1秒
                    return reply.Status == IPStatus.Success;
                }
            }
            catch (PingException)
            {
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
