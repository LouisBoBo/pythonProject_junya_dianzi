using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;


namespace CI.Client.Plugins.UD.JY.FP.Package
{
   public class MessageBoxHelper
    {
        public static void ShowMessage(string msg)
        {
            MessageBox.Show(msg, "提示");
        }

        public static void ShowErrorMessage(string msg)
        {
            MessageBox.Show(msg, "错误");
        }

        public static void ShowMessage(string msg,string caption)
        {
            MessageBox.Show(msg, caption);
        }

        public static MessageBoxResult ShowOKCancelMessage(string msg)
        {
           return  MessageBox.Show(msg, "请确认", MessageBoxButton.OKCancel);
        }
    }
}
