namespace CI.Server.Plugins.PCB.Package.JYDZ.Interface
{
    public interface IPackage
    {
        /// <summary>
        /// 保存模板标签
        /// </summary>
        /// <param name="pkgList"></param>
        /// <param name="funcList"></param>
        void SaveTemplateTags(List<VM_PACKAGE> pkgList,List<TBL_BD_FUNCTION> funcList);
    }
}
