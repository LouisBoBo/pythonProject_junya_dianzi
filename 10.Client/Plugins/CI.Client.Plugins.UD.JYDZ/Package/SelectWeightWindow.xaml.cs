using CI.Client.Infrastructure;
using System;
using System.Windows;
using System.Windows.Input;

namespace CI.Client.Plugins.UD.JY.FP.Package.Package
{
    public partial class SelectWeightWindow : WindowPlugin
    {
       public SelectWeightWindowModel VM { get; set; }
        public SelectWeightWindow(string parameters, ResourceDictionary rd, IFramework fr, OpenWindowCategory openWindowCategroy = OpenWindowCategory.Add,object model =null)
            : base(parameters, openWindowCategroy, model)
        {
            try
            {
                InitializeComponent();
                this.Framework = fr;
                this.Parameters = parameters;
                WindowStartupLocation = WindowStartupLocation.CenterScreen;
                VM = new SelectWeightWindowModel(this, openWindowCategroy, model);
              this.DataContext = VM;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
