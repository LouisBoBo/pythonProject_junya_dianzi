using CI.Client.Infrastructure;

namespace CI.Client.Plugins.UD.JY.FP.Package.MergePrint
{
    [Function(PluginCategory.WPF, "成品仓", "合箱", "Home.png")]
    public partial class IndexPage : PagePlugin
    {
        IndexViewModel VM;
        public IndexPage()
        {
            BVM = VM = new IndexViewModel(this);
            InitializeComponent();
            this.DataContext = VM;
        }
        public override void RefreshUI()
        {
            RefreshUI(this);
        }
    }
}
