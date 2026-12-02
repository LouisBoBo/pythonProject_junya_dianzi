using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.SPC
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
        public List<string> usl_list { get; set; }
        //规格下限
        public List<string> lsl_list { get; set; }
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
        public DateTime? dateTime { get; set; }
        //工艺审核人
        public string CCRAFT_AUDIT_MAN_NAME { get; set; }
        //IPQA审核人
        public string CIPQA_AUDIT_MAN_NAME { get; set; }
        //品保审核人
        public string CQA_AUDIT_MAN_NAME { get; set; }
        //品质工程审核人
        public string CQUALITY_AUDIT_MAN_NAME { get; set; }
        /// <summary>
        /// 工艺审核时间
        /// </summary>
        public DateTime? CCRAFT_AUDIT_TIME { get; set; }
        /// <summary>
        /// IPQA审核时间
        /// </summary>
        public DateTime? CIPQA_AUDIT_TIME { get; set; }
        /// <summary>
        /// 品保审核时间
        /// </summary>
        public DateTime? CQA_AUDIT_TIME { get; set; }
        /// <summary>
        /// 品质工程审核时间
        /// </summary>
        public DateTime? CQUALITY_AUDIT_TIME { get; set; }
        /// <summary>
        /// 工艺审核状态
        /// </summary>
        public int? CCRAFT_AUDIT_STATUS { get; set; }
        public string CCRAFT_AUDIT_STATUS_NAME
        {
            get
            {
                var name = "";
                switch (CCRAFT_AUDIT_STATUS)
                {
                    case 1:
                        name = "通过";
                        break;
                    case 2:
                        name = "不通过";
                        break;
                    default:
                        name = "";
                        break;
                }
                return name;
            }
            set
            {

            }
        }
        /// <summary>
        /// IPQA审核状态
        /// </summary>
        public int? CIPQA_AUDIT_STATUS { get; set; }
        public string CIPQA_AUDIT_STATUS_NAME
        {
            get
            {
                var name = "";
                switch (CIPQA_AUDIT_STATUS)
                {
                    case 1:
                        name = "通过";
                        break;
                    case 2:
                        name = "不通过";
                        break;
                    default:
                        name = "";
                        break;
                }
                return name;
            }
            set
            {

            }
        }
        /// <summary>
        /// 品保审核状态
        /// </summary>
        public int? CQA_AUDIT_STATUS { get; set; }
        public string CQA_AUDIT_STATUS_NAME
        {
            get
            {
                var name = "";
                switch (CQA_AUDIT_STATUS)
                {
                    case 1:
                        name = "通过";
                        break;
                    case 2:
                        name = "不通过";
                        break;
                    default:
                        name = "";
                        break;
                }
                return name;
            }
            set
            {

            }
        }
        /// <summary>
        /// 品质工程审核状态
        /// </summary>
        public int? CQUALITY_AUDIT_STATUS { get; set; }
        public string CQUALITY_AUDIT_STATUS_NAME
        {
            get
            {
                var name = "";
                switch (CQUALITY_AUDIT_STATUS)
                {
                    case 1:
                        name = "通过";
                        break;
                    case 2:
                        name = "不通过";
                        break;
                    default:
                        name = "";
                        break;
                }
                return name;
            }
            set
            {

            }
        }
        /// <summary>
        /// 原因分析
        /// </summary>
        public string CREASON_ANALYSIS { get; set; }
        /// <summary>
        /// 纠正措施
        /// </summary>
        public string CREDRESS_MEASURE { get; set; }
        /// <summary>
        /// 车间
        /// </summary>
        public string CPROCESS_NAME { get; set; }
        /// <summary>
        /// 设备
        /// </summary>
        public string CWC_NAME { get; set; }
        /// <summary>
        /// 管控项目
        /// </summary>
        public string CITEM_NAME { get; set; }
        /// <summary>
        /// 产品型号
        /// </summary>
        public string CITEM_NO { get; set; }
    }

    public class MONTH_OR_WEEK_COUNT
    {
        public int Month_Or_Week { get; set; }
    }

    public class AVERAGE_AND_RANGE
    {
        //平均值
        public double X { get; set; }
        //差值
        public double R { get; set; }
        public DateTime? CTIME { get; set; }
        public string CITEM_NAME { get; set; }
        public string CTEMP_NAME { get; set; }
        //是否是异常的点
        public string CIS_NG { get; set; }
        //异常的原因
        public string CNG_REASON { get; set; }
        //异长点最后一个审核状态，用于判断异常点是绿色还是红色
        public int? CQUALITY_AUDIT_STATUS { get; set; }
    }

    public class AVERAGE_AND_RANGE1
    {
        //平均值
        public double X { get; set; }
        //差值
        public double R { get; set; }
        public string CDATE { get; set; }
        public string CITEM_NAME { get; set; }
        public string CTEMP_NAME { get; set; }
        //已经跑过图的数据的CID
        public long? CREAL_DATA_ID { get; set; }
        //是否是异常的点
        public string CIS_NG { get; set; }
        //异常的原因
        public string CNG_REASON { get; set; }
        //异长点最后一个审核状态，用于判断异常点是绿色还是红色
        public int? CQUALITY_AUDIT_STATUS { get; set; }
        public DateTime? CTIME { get; set; }
        public long? CITEM_ID { get; set; }
        public long CID { get; set; }
        /// <summary>
        /// 产品型号
        /// </summary>
        public string CITEM_NO { get; set; }
    }

    public class DATA
    {
        public string CINPUT_VALUE { get; set; }
        public DateTime? CTIME { get; set; }
        public long CID { get; set; } = 0;
        public string CITEM_NAME { get; set; }
        public string CTEMP_NAME { get; set; }
        //已经跑过图的数据的CID
        public long? CREAL_DATA_ID { get; set; } = 0;
        //是否是异常的点
        public string CIS_NG { get; set; }
        //异常的原因
        public string CNG_REASON { get; set; }
        //异长点最后一个审核状态，用于判断异常点是绿色还是红色
        public int? CQUALITY_AUDIT_STATUS { get; set; }
    }
    public class DATA1
    {
        public string CINPUT_VALUE { get; set; }
        public DateTime? CTIME { get; set; }
        public long CID { get; set; }
        public string CITEM_NAME { get; set; }
        public string CTEMP_NAME { get; set; }
        public long? CITEM_ID { get; set; }
        public string Date { get; set; }
        public int? CSEQ { get; set; }
        public long? CREAL_DATA_ID { get; set; }
        public string CIS_NG { get; set; }
        public string CNG_REASON { get; set; }
        public int? CQUALITY_AUDIT_STATUS { get; set; }
        /// <summary>
        /// 产品型号
        /// </summary>
        public string CITEM_NO { get; set; }
        //public int? CINPUT_VALUE_COUNT { get; set; }
    }
    public class XBar_Value
    {
        public string CDATE { get; set; }
        public double CVALUE { get; set; }
        public DateTime? CTIME { get; set; }
        public string CITEM_NAME { get; set; }
        public string CTEMP_NAME { get; set; }
        public long? CREAL_DATA_ID { get; set; }
        public string CIS_NG { get; set; }
        public string CNG_REASON { get; set; }
        public int? CQUALITY_AUDIT_STATUS { get; set; }
        public long? CITEM_ID { get; set; }
        public long CID { get; set; }
        /// <summary>
        /// 产品型号
        /// </summary>
        public string CITEM_NO { get; set; }
    }

    public class AuditData
    {
        public int type { get; set; }
        public int dataType { get; set; }
        public long[] ids { get; set; }
        public int status { get; set; }
    }

    public class Month_CPK
    {
        public string CVARIABLE_NAME { get; set; }
        public string CCHART_TYPE { get; set; }
        public string CPROCESS_NAME { get; set; }
        public string CWC_NAME { get; set; }
        public string CTEMP_NAME { get; set; }
        public string CITEM_NAME { get; set; }
        public double CPK { get; set; }
        public string CSTART_DATE { get; set; }
        public string CEND_DATE { get; set; }
        public string CTYPE { get; set; }
        public int CYEAR { get; set; }
        public int CMONTH_OF_WEEK { get; set; }
        public string CERROR { get; set; }
        public string COLOR { get; set; }
        public int ID { get; set; }
        public long CVARIABLE_ID { get; set; }
        public DateTime? CINPUT_TIME { get; set; }
        public string CINPUT_VALUE { get; set; }
        public string CSPECIFICATION_UP_LIMIT { get; set; }
        public string CSPECIFICATION_LOW_LIMIT { get; set; }
        public string CDATE { get; set; }
        public int? CSEQ { get; set; }
    }

    public class Month_Data
    {
        public string CVARIABLE_NAME { get; set; }
        public string CINPUT_VALUE { get; set; }
        public string CITEM_ID { get; set; }
        public string CPROCESS_NAME { get; set; }
        public string CWC_NAME { get; set; }
        public string CTEMP_NAME { get; set; }
        public string CTEMPLATE_ITEM_NAME { get; set; }
        public string CDATE { get; set; }
        public string CTYPE { get; set; }
        public double CSPECIFICATION_LOW_LIMIT { get; set; }
        public double CSPECIFICATION_UP_LIMIT { get; set; }
    }
}
