using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.EAP.AVI
{
    [SugarTable("VW_TBL_EAP_DRIVE")]
    public class VW_TBL_EAP_DRIVE : ModelBase
    {
        public string CDEVICE_NO { get; set; }
        public string CDEVICE_NAME { get; set; }
    }
}