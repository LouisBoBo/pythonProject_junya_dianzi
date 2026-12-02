namespace CI.Server.Plugins.NP.Template
{
    public class IMPORT_OBJ
    {
        public TBL_NP_TEMPLATE_CHANGE TempInfo { get; set; }
        public List<TBL_NP_TEMPLATE_CHANGE_ITEM> TempItems { get; set; } = new List<TBL_NP_TEMPLATE_CHANGE_ITEM>();
    }
}
