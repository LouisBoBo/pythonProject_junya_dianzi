using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 压板程序步骤参数。压板步骤 1 到 15，冷压步骤号为 0。
    /// </summary>
    [SugarTable("TBL_FA_PRESS_PROGRAM_STEP")]
    public class TBL_FA_PRESS_PROGRAM_STEP : ModelBase
    {
        /// <summary>程序 ID，关联 TBL_FA_PRESS_PROGRAM.CID</summary>
        public long CPROGRAM_ID { get; set; }

        /// <summary>参数类型：压板 / 冷压</summary>
        public string? CPARAM_TYPE { get; set; }

        /// <summary>步骤号。压板为 1 到 15，冷压为 0</summary>
        public int CSTEP_NO { get; set; }

        /// <summary>温度，单位 ℃</summary>
        public string? CTEMP { get; set; }

        /// <summary>压力，单位 KG/c㎡</summary>
        public string? CPRESSURE { get; set; }

        /// <summary>时间，单位 min</summary>
        public string? CTIME { get; set; }
    }
}
