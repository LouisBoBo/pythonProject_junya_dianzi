namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class SendRecipeFile_CAM_Args
    {
        /// <summary>
        /// 工厂
        /// </summary>
        public string plant { get; set; } = "2F";
        /// <summary>
        /// 料号
        /// </summary>
        public string project { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string machineAssetNo { get; set; }
        /// <summary>
        /// 工序编号
        /// </summary>
        public string spec { get; set; }
        public SendRecipeFile_CAM_Args() { }
        public SendRecipeFile_CAM_Args(string _project,string _machineAssetNo,string _spec) 
        {
            project = _project;
            machineAssetNo = _machineAssetNo;
            spec = _spec;
        }
    }
    public class SendRecipeFile_CAM_ReturnArgs 
    {
        /// <summary>
        /// 工厂
        /// </summary>
        public string plant { get; set; }
        /// <summary>
        /// 产品编号
        /// </summary>
        public string project { get; set; }
        /// <summary>
        /// Cam文件列表
        /// </summary>
        public List<filedoc> camfileList { get; set; }
        /// <summary>
        /// Ezd文件列表
        /// </summary>
        public List<filedoc> ezdfileList { get; set; }
    
        public class filedoc
        {
            /// <summary>
            /// 文件名
            /// </summary>
            public string name { get; set; }
            /// <summary>
            /// 文件编号
            /// </summary>
            public string documentno { get; set; }
        }
    }

     
      

}
