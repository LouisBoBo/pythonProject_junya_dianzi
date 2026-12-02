using CI.Base.MVVM;
using CI.Client.Infrastructure;
using CI.Client.Infrastructure.MVVM;
using CI.Client.Plugins.UD.JY.FP.Package.Model;
using CI.Common;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace CI.Client.Plugins.UD.JY.FP.Package.Package
{
    public class SelectWeightWindowModel : WindowViewModelBase
    {
        public ObservableCollection<TBL_BD_CustomerDetail> SelectDatas { get; set; } = new ObservableCollection<TBL_BD_CustomerDetail>();
        SelectWeightWindow editWindow;
        string serverIP = "";

        public SelectWeightWindowModel(IWindowPlugin plugin, OpenWindowCategory openWindowCategroy = OpenWindowCategory.Add, object model = null) : base(plugin, openWindowCategroy, model)
        {
            this.WP = this.editWindow = plugin as SelectWeightWindow;

            //dynamic dto = (dynamic)model;


            //customerCode = dto.CustomCode.ToString();
            //customerPart = dto.CustomerPart.ToString();
        }

        private ObservableCollection<SALES_ORDER_INFO> datas;
        public ObservableCollection<SALES_ORDER_INFO> Datas
        {
            get
            {
                if (datas == null)
                {
                    datas = new ObservableCollection<SALES_ORDER_INFO>();
                }
                return datas;
            }
            set
            {
                if (datas != value)
                {
                    datas = value;
                    OnPropertyChanged("Datas");
                }
            }
        }







        private SALES_ORDER_INFO selectData;
        public SALES_ORDER_INFO SelectData
        {
            get
            {
                if (selectData == null)
                {
                    selectData = new SALES_ORDER_INFO();
                }
                return selectData;
            }
            set
            {
                if (selectData != value)
                {
                    selectData = value;
                    OnPropertyChanged("SelectData");
                }
            }
        }


        //重量
        string _Weight = "";

        public string Weight
        {
            get
            {
                return _Weight;
            }
            set
            {
                _Weight = value;
                OnPropertyChanged("Weight");
                // setLab();
            }
        }



        private ICommand queryCustomersCommand;
        public ICommand QueryCustomersCommand
        {
            get { return queryCustomersCommand ?? (queryCustomersCommand = new RelayCommand<object>(QueryCustomers, (object CommandParameter) => true)); }
        }

        public void QueryCustomers(object commandArgumenet)
        {
            //string customersPO = Customer_DescS;
            Query(null);
        }

        protected override void Query(object CommandParameter)
        {
            base.Query(null);

            string contion = "";
            InPkgInitDto _pkgInitDto = new InPkgInitDto();
            editWindow.txtSearch1.Text = plugin.Parameters.ToString();
            contion = editWindow.txtSearch1.Text;
            //string url = string.Format(@"http://218.95.67.64:6682/api/Package/Common/GetItemDatas?condition={0}&pageIndex=1&pageSize=100", contion);

            //var rst = Program.GetRequest(url);
            //JObject jo = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rst));

            //string json = jo["data"]["Datas"].ToString();//json串

            //List<TBL_BD_ITEM> Item = JsonConvert.DeserializeObject<List<TBL_BD_ITEM>>(json);

            //editWindow.dataGridMain.ItemsSource = Item;

            string api = $"api/Package/Common/GetInPkgInitInfo?itemNo={contion}";
            string apiUrl = $"{serverIP}/{api}";

            var result = HttpWebRequestHelper.Get<ResponseMessage<InPkgInitDto>>(apiUrl);

            if (!result.data.Success)
            {
                Refresh(null);
                MessageBoxHelper.ShowMessage(result.data.Content);
                return;
            }


            _pkgInitDto = result.data.Datas;

            Datas = new ObservableCollection<SALES_ORDER_INFO>(_pkgInitDto.OrderList);



        }


        public class TBL_BD_ITEM
        {
            public long CITEM_ID { get; set; }

            public string CITEM_NO { get; set; }

            public string CITEM_NAME { get; set; }

            public string CITEM_VERSION { get; set; }
        }



        private ICommand selWeightCommand;
        public ICommand SelWeightCommand
        {
            get { return selWeightCommand ?? (selWeightCommand = new RelayCommand<object>(selWeight, (object CommandParameter) => true)); }
        }


        //同步重量
        protected virtual void selWeight(object CommandParameter)
        {
            MessageBoxUtil.ShowMessage("待开发!");
            return;
        }


        protected override void Commit(object CommandParameter)
        {
            Weight = editWindow.txtSearch1.Text;

            try
            {
                decimal weight_ = Convert.ToDecimal(Weight);
            }
            catch (Exception)
            {
                MessageBoxUtil.ShowMessage("请输入正确的格式！");
                editWindow.txtSearch1.Text = "";
                editWindow.txtSearch1.Focus();
                return;
            }

            editWindow.DialogResult = true;
        }
        protected override void RefreshUI(object CommandParameter)
        {
            LoadWindowXaml((WindowPlugin)editWindow);
        }
        protected override void Loaded(object CommandParameter)
        {
            if (IsLoad) return;
            base.PageSize = 20;
            serverIP = plugin.Framework.Context.ServiceAddress;
           // serverIP = @"http://localhost:6008";
            //Query(null);
            IsLoad = true;
           
        }
        private ICommand selCommand;
        public ICommand SelCommand
        {
            get { return selCommand ?? (selCommand = new RelayCommand<object>(SelItem, (object CommandParameter) => true)); }
        }
        protected virtual void SelItem(object CommandParameter)
        {
            if (SelectData.ITEM_NO == "")
            {
                MessageBoxUtil.ShowMessage("请先选择一条记录");
                return;
            }
            editWindow.DialogResult = true;
        }
    }
}
