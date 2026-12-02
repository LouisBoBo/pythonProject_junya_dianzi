using CI.Client.Infrastructure;
using System;
using System.Windows;
using System.Windows.Input;

namespace CI.Client.Plugins.UD.JY.FP.Package.OffPackage
{
    public partial class SelectCustomerPOWindow : WindowPlugin
    {
       public SelectCustomerPOWindowModel VM { get; set; }
        public SelectCustomerPOWindow(string parameters, ResourceDictionary rd, IFramework fr, OpenWindowCategory openWindowCategroy = OpenWindowCategory.Add,object model =null)
            : base(parameters, openWindowCategroy, model)
        {
            try
            {
                InitializeComponent();
                this.Framework = fr;
                this.Parameters = parameters;
                WindowStartupLocation = WindowStartupLocation.CenterScreen;
                VM = new SelectCustomerPOWindowModel(this, openWindowCategroy, model);
              this.DataContext = VM;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
