using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.PCB.CNC
{
    [SugarTable("TBL_EAP_DRILL_FILE")]
    public class TBL_EAP_DRILL_FILE : ModelBase 
    {
        public long CITEM_ID { get; set; }
        public double CPARAM_X { get; set; }
        public double CPARAM_Y { get; set; }
        public string CFILE_NAME { get; set; }
        public string CFILE_DIRECTORY { get; set; }
        public byte[] CFILE_BODY { get; set; }
        public int CFILE_TYPE { get; set; }
        public string CMD5 { get; set; }
        public long CPROCESS_ID { get; set; }
        public double CSTACK_QTY { get; set; }
        public double CDEPTH { get; set; }
        public string CREMARK { get; set; }
        //新增三个字段
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_VERSION { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CDISPLAY_NAME { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string UriString { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CFILE_CONTENT { get; set; }
    }
    public class ModelDrillFile
    {
        public string IdList { get; set; }
        public string MachineNo { get; set; }
        public string LotNo { get; set; }
        public string PersonNo { get; set; }
    }
    public class ModelDrillFilePath
    {
        public string FilePath { get; set; }
    }
}