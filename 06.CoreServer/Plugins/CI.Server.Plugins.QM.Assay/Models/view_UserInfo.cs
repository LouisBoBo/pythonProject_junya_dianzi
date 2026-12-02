using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.QM.Assay
{
    [SugarTable("view_UserInfo")]
    public class view_UserInfo
    {
        public string UserName
        {
            get; set;
        }
        public string UserID
        {
            get; set;
        }
        public string OrganizationName
        {
            get; set;
        }
        public string ORGLevel
        {
            get; set;
        }
        public string ORGSName
        {
            get; set;
        }
        public string PostName
        {
            get; set;
        }
    }
}