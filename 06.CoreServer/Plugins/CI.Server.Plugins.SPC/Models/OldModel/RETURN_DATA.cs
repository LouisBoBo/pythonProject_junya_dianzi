namespace CI.Server.Plugins.SPC
{
    public class RETURN_DATA
    {
        public List<string> NameList { get; set; }
        public List<Value_Data> value_data { get; set; }
        //1倍标准差
        public List<double> up_sl { get; set; }
        //-1倍标准差
        public List<double> low_sl { get; set; }
        //2倍标准差
        public List<double> up_sl_2 { get; set; }
        //-2倍标准差
        public List<double> low_sl_2 { get; set; }
        //UCL
        public List<double> up_cl { get; set; }
        //CL
        public List<double> mI_cl { get; set; }
        //LCL
        public List<double> low_cl { get; set; }
        //规格上限
        public List<double> usl_list { get; set; }
        //规格下限
        public List<double> lsl_list { get; set; }
        public string CPK { get; set; }
        //规格上限
        public string USL { get; set; }
        //规格下限
        public string LSL { get; set; }
        //上控制图管控上限
        public string U_UCL { get; set; }
        //上控制图管控下限
        public string U_LCL { get; set; }
        //上控制图管控中线
        public string U_MIDDLE { get; set; }
        //下控制图管控上限
        public string L_UCL { get; set; }
        //下控制图管控下限
        public string L_LCL { get; set; }
        //下控制图管控中线
        public string L_MIDDLE { get; set; }
        //工序
        public string CPROCESS_NAME { get; set; }
        //设备
        public string CWC_NAME { get; set; }
        //药水缸或者模板
        public string CTEMP_NAME { get; set; }
        //管控项目
        public string CITEM_NAME { get; set; }
    }
    public class Value_Data
    {
        public long CID { get; set; }
        public string Name { get; set; }
        public double Value { get; set; }
        //颜色，异常点的颜色为红色
        public string Color { get; set; }
        //异常说明
        public string error { get; set; }
        //对比前一个点位置是下降还是上升
        public string up_or_down { get; set; }
        //位于中心线哪一侧
        public string side { get; set; }
        //点的顺序
        public int seq { get; set; }
    }
}
