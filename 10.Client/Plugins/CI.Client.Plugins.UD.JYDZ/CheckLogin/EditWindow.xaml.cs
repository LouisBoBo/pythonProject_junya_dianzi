using CI.Client.Infrastructure;
using System;
using System.Windows;
using System.Windows.Input;

namespace CI.Client.Plugins.UD.JY.FP.Package.CheckLogin
{
    public partial class EditWindow : WindowPlugin
    {
        EditWindowModel vm;
        public EditWindow(string parameters, ResourceDictionary rd, IFramework fr, OpenWindowCategory openWindowCategroy = OpenWindowCategory.Add,object model =null)
            : base(parameters, openWindowCategroy, model)
        {
            try
            {
                InitializeComponent();
                this.Framework = fr;
                WindowStartupLocation = WindowStartupLocation.CenterScreen;
                vm = new EditWindowModel(this, openWindowCategroy, model);
              this.DataContext = vm;

               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
