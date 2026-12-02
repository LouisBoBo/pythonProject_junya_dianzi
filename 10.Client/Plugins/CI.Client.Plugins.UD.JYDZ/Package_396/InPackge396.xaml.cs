using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Globalization;
using System.ComponentModel;
using CI.Client.Infrastructure;
 

namespace CI.Client.Plugins.UD.JY.FP.Package.Package_396
{
    [Function(PluginCategory.WPF, "396内箱标签打印", "", "Home.png")]
    public partial class InPackge396 : PagePlugin
    {
        InPackge396Model VM;
        public InPackge396()
        {
             BVM= VM = new InPackge396Model(this);
            InitializeComponent();
            this.DataContext = VM;
            //this.Resources["FullScreen"] = "FullScreen";
            // MessageBox.Show(this.Resources.Keys.Count.ToString());
            //this.Resources["ZH_CN_InputQueryKeyWords"] = "请输入...";
 
        }
        public override void RefreshUI()
        {
                       RefreshUI(this);
        }

        private void CUSTOMER_TYPE_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }

     
}
