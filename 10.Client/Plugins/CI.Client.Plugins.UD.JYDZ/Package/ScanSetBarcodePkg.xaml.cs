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
 

namespace CI.Client.Plugins.UD.JY.FP.Package
{
    [Function(PluginCategory.WPF, "Set扫描装包", "", "Home.png")]
    public partial class ScanSetBarcodePkg : PagePlugin
    {
        ScanSetBarcodePkgModel VM;
        public ScanSetBarcodePkg()
        {
             BVM= VM = new ScanSetBarcodePkgModel(this);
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
    }

     
}
