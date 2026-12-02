namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using System;

    /// <summary>
    /// 设备信息表
    /// </summary>
    public class TBL_EAM_EQUIPMENT : ModelBase
    {
        public string CEQUIPMENT_CODE { get; set; }
        public string CEQUIPMENT_MODEL { get; set; }
        public string CQTY { get; set; }
        public string CSTATUS { get; set; }
        public string CEQUIPMENT_SUPPLIER { get; set; }
        public string CPURCHASE_WAY { get; set; }
        public DateTime? CMANUFACTURING_DATE { get; set; }
        public DateTime? CAPPROACH_DATE { get; set; }
        public string CWORKSHOP { get; set; }
        public string CLINK { get; set; }
        public long? CDEPT_ID { get; set; }
        public string CLIABLE_PERSON { get; set; }
        public string CREMARK { get; set; }
        public long? CWORK_CENTER_CID { get; set; }
        public string CFACTORY_EQUIPMENT_CODE { get; set; }
        public string CEQUIPMENT_NAME { get; set; }
        public string CWORK_SHOP_NO { get; set; }
        public string CIS_CONNECT { get; set; }
        public string CSPEC { get; set; }
        public string CBRAND { get; set; }
        public long? CTYPE_ID { get; set; }
        public string CSUPPLIER_NO { get; set; }
        public string CDUTY_DEPT_NO { get; set; }
        public string CCAPACITY { get; set; }
        public long? CWC_ID { get; set; }
        public string CUSE_DEPT_NO { get; set; }
        public string CDUTY_PERSON_NO { get; set; }
        public DateTime? CENTER_DATE { get; set; }
        public string CASSET_NUMBER { get; set; }
    }
}
