using CI.Base.MVVM;
using CI.Client.Infrastructure;
using CI.Client.Infrastructure.MVVM;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Input;

namespace CI.Client.Plugins.UD.JY.FP.Package.CheckLogin
{
    public class EditWindowModel : WindowViewModelBase
    {
        EditWindow editWindow;
        public EditWindowModel(IWindowPlugin plugin, OpenWindowCategory openWindowCategroy = OpenWindowCategory.Add, object model = null) : base(plugin, openWindowCategroy, model)
        {
            this.WP = this.editWindow = plugin as EditWindow;

            this.editWindow.txt_userName.Text = GlobalConfigInfo.UserName;
            this.editWindow.txt_userName.Focus();
        }


        public string Password { get; set; }

        private string loginStatusMsg = "";
        public string LoginStatusMsg
        {
            get { return loginStatusMsg; }
            set
            {
                loginStatusMsg = value;
                OnPropertyChanged("LoginStatusMsg");
            }
        }

        protected override void RefreshUI(object CommandParameter)
        {
            LoadWindowXaml((WindowPlugin)editWindow);
        }
        protected override void Mouse(object CommandParameter)
        {
            editWindow.Border_MouseDown(null, null);
        }


        protected override void Commit(object CommandParameter)
        {
            CheckIn();
        }

        private void CheckIn()
        {
            string userName = this.editWindow.txt_userName.Text.ToString().Trim();
            //string pwd = this.editWindow.txt_pwd.Text.ToString().Trim();

            if (string.IsNullOrEmpty(userName))
            {
                MessageBoxUtil.ShowErrorMessage("用户名不能为空！");
                editWindow.txt_userName.Focus();
                return;
            }

            if (string.IsNullOrEmpty(Password))
            {
                MessageBoxUtil.ShowErrorMessage("密码不能为空！");
                editWindow.txt_pwd.Focus();
                return;
            }

            string pwd = GetPwd(Password);
            string realName = "";
            try
            {
                realName = CheckUserLogin(userName, pwd);

                GlobalConfigInfo.UserName = userName;
                GlobalConfigInfo.RealName = realName;
                editWindow.DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBoxUtil.ShowErrorMessage(ex.Message);
            }
            //List<object> checkVal = new List<object> { userName, Encoding.Unicode.GetBytes(pwd) };
            //var data = SerializeJSON<dynamic>(checkVal);
            //var result = plugin.Framework.PostData(PluginConsts.PluginName, CI.Client.Plugins.UD.JY.FP.Package.Package.Services.CheckIn, data);
            //if (!MessageBoxUtil.ShowResponseResult(result))
            //{
            //    return;
            //}

           
        }

        private ICommand commandEnterDown;
        public ICommand CommandEnterDown
        {
            get { return commandEnterDown ?? (commandEnterDown = new RelayCommand<object>(EnterDown, (object CommandParameter) => true)); }
        }
        public void EnterDown(object CommandParameter)
        {
            CheckIn();

            //if (CommandParameter != null && CommandParameter.ToString() == "ENTER" && barcode != "")
            //{

            //    var rst = GetData(PluginConsts.PluginName, string.Format(Services.RemoveBarCode, barcode));
            //    if (rst.data == null)
            //    {
            //        MessageBoxUtil.ShowMessage("服务不存在，请联系管理员");
            //        return;
            //    }
            //    if (rst.data.Success == "false")
            //    {
            //        Color color = (Color)ColorConverter.ConvertFromString("Red");
            //        editWindow.lab_tip.Foreground = new SolidColorBrush(color);
            //    }
            //    else
            //    {
            //        Color color = (Color)ColorConverter.ConvertFromString("Green");
            //        editWindow.lab_tip.Foreground = new SolidColorBrush(color);
            //    }
            //    editWindow.lab_tip.Content = rst.data.Content;
            //    this.editWindow.txt_barcode.Text = "";
            //}
        }

        public  string CheckUserLogin(string name, string password)
        {
            string api = "api/SYS/User/uservalidate";
            //string server = Context.ReadValue("Middleware", "Name").ToString().ToUpper();
            string apiUrl = $"http://192.168.4.98:6691/{api}";
            List<object> checkVal = new List<object> { name, Encoding.Unicode.GetBytes(password) };
            string data = SerializeJSON<List<object>>(checkVal);
            var result = HttpWebRequestHelper.Post<ResponseMessage<dynamic>>(apiUrl, data);

            if (!result.data.Success)
            {
                throw new System.Exception (result.data.Content);
            }

            string realName = result.data.Datas.CDISPLAY_NAME;
            return realName;
        }

        public string GetPwd(string password)
        {
            string pwd = "";
            using (var md5 = MD5.Create())
            {
                byte[] data = md5.ComputeHash(Encoding.UTF8.GetBytes(password));
                string sh1 = "";
                for (int i = 0; i < data.Length; i++)
                {
                    sh1 += data[i].ToString("X2").ToUpperInvariant();
                }
                pwd = sh1.Substring(8, 16).ToLower();
            }
            return pwd;
        }

         public string SerializeJSON<T>(T data)
        {
            IsoDateTimeConverter timeConverter = new IsoDateTimeConverter { DateTimeFormat = "yyyy-MM-dd HH:mm:ss" };
            return JsonConvert.SerializeObject(data, Formatting.Indented, timeConverter);
            //return Newtonsoft.Json.JsonConvert.SerializeObject(data);
        }
         public T DeserializeJSON<T>(string json)
        {
            return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(json);
        }

        //public string CheckUserLogin(string name, string password)
        //{
        //    string api = "api/SYS/User/uservalidate";
        //    string apiUrl = $"{AppConfigInfo.ServerUrl}/{api}";
        //    List<object> checkVal = new List<object> { name, Encoding.Unicode.GetBytes(password) };
        //    string data = JSONHelper.SerializeJSON<List<object>>(checkVal);
        //    var result = HttpWebRequestHelper.Post<ResponseMessage<dynamic>>(apiUrl, data);

        //    if (!result.data.Success)
        //    {
        //        throw new CustomException(result.data.Content);
        //    }

        //    string realName = result.data.Datas.CDISPLAY_NAME;
        //    return realName;
        //}
    }
}
