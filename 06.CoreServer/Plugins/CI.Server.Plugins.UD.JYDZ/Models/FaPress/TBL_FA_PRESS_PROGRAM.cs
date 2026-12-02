using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 压板程序库。选择程序号后，用对应步骤参数自动填充制作记录。
    /// </summary>
    [SugarTable("TBL_FA_PRESS_PROGRAM")]
    public class TBL_FA_PRESS_PROGRAM : ModelBase
    {
        /// <summary>程序号，例如 TG150-2</summary>
        public string? CPROGRAM_NO { get; set; }

        /// <summary>程序名称</summary>
        public string? CPROGRAM_NAME { get; set; }
    }
}
