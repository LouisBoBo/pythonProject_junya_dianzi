using System;
using CI.Client.Infrastructure;
using CI.Client.Infrastructure.MVVM;
using System.Collections.ObjectModel;
using Newtonsoft.Json;
using CI.Common;
using System.Windows;
using System.Windows.Input;
using CI.Controls.Actions;
using System.Collections.Generic;
using CI.Client.Controls;
using System.Drawing.Printing;
using CI.Client.Plugins.UD.JY.FP.Package.Model;
using CI.Client.Common.Model;
using CI.Base.MVVM;
using Newtonsoft.Json.Linq;

namespace CI.Client.Plugins.UD.JY.FP.Package.Unpacking
{
    public class IndexViewModel : PageViewModelBase
    {
        IndexPage mainPage;
        string serverIP = "";
        public IndexViewModel(IPagePlugin plugin) : base(plugin)
        {
            IsShowRight = true;
            ToolbarRightShowHide = GetResource("CN_GL_HIDE").ToString();
            this.mainPage = plugin as IndexPage;
            ViewPage = mainPage;
            Framework = mainPage.Framework;
            Children = this;

            if (ColorCllection.Count == 0)
            {
                ColorCllection.Add("#808000");//浅绿
                ColorCllection.Add("#8B0000");//红色
                ColorCllection.Add("#008000");//绿色
            }           
        }
         
        private ObservableCollection<ScanModel> scanDatas;
        public ObservableCollection<ScanModel> ScanDatas
        {
            get
            {
                if (scanDatas == null)
                {
                    scanDatas = new ObservableCollection<ScanModel>();
                }
                return scanDatas;
            }
            set
            {
                if (scanDatas != value)
                {
                    scanDatas = value;
                    OnPropertyChanged("ScanDatas");
                }
            }
        }        

        private ObservableCollection<SubmitModel> attrDatas;
        public ObservableCollection<SubmitModel> AttrDatas
        {
            get
            {
                if (attrDatas == null)
                {
                    attrDatas = new ObservableCollection<SubmitModel>();
                }
                return attrDatas;
            }
            set
            {
                if (attrDatas != value)
                {
                    attrDatas = value;
                    OnPropertyChanged("AttrDatas");
                }
            }
        }

        //private TBL_BD_WORKSTATION stationEntity;
        //public TBL_BD_WORKSTATION StationEntity
        //{
        //    get
        //    {
        //        if (stationEntity == null)
        //        {
        //            stationEntity = new TBL_BD_WORKSTATION();
        //        }
        //        return stationEntity;
        //    }
        //    set
        //    {
        //        if (stationEntity != value)
        //        {
        //            stationEntity = value;
        //            OnPropertyChanged("StationEntity");
        //        }
        //    }
        //}
        //扫描横幅颜色
        public static  List<string> ColorCllection = new List<string>();//["","",""];
         
        public string backgroundColor = "#808000";
        public string BackgroundColor
        {
            get {
               
                return backgroundColor;
            }
            set {
                if (backgroundColor != value) {
                    backgroundColor = value;
                    OnPropertyChanged("BackgroundColor");
                }
            } 
        }         
        //SCAN_TXT
        public string _SCAN_TXT =String.Empty;
        public string SCAN_TXT
        {
            get
            {

                return _SCAN_TXT;
            }
            set
            {
                if (_SCAN_TXT != value)
                {
                    _SCAN_TXT = value;
                    OnPropertyChanged("SCAN_TXT");
                }
            }
        }
        private TBL_SFC_PACKAGE packageInfo;
        public TBL_SFC_PACKAGE PackageInfo
        {
            get
            {
                if (packageInfo == null)
                {
                    packageInfo = new TBL_SFC_PACKAGE();
                }
                return packageInfo;
            }
            set
            {
                if (packageInfo != value)
                {
                    packageInfo = value;
                    OnPropertyChanged("PackageInfo");
                }
            }
        }
        //打印机
        string _PRINT_NAME = "";

        public string PRINT_NAME
        {
            get
            {
                return _PRINT_NAME;
            }
            set
            {
                _PRINT_NAME = value;
                OnPropertyChanged("PRINT_NAME");
            }
        }
        //系统打印机列表
        public List<TBL_SYS_DICTIONARY> Printers
        {
            get
            {
                List<TBL_SYS_DICTIONARY> list = new List<TBL_SYS_DICTIONARY>();
                try
                {
                    PrintDocument print = new PrintDocument();
                    string sDefault = print.PrinterSettings.PrinterName;//默认打印机名
                    list.Add(new TBL_SYS_DICTIONARY { CDIC_NAME = sDefault, CDIC_CODE = sDefault });

                    foreach (string sPrint in PrinterSettings.InstalledPrinters)//获取所有打印机名称
                    {
                        if (sPrint != sDefault)
                            list.Add(new TBL_SYS_DICTIONARY { CDIC_NAME = sPrint, CDIC_CODE = sPrint });
                    }
                }
                catch (Exception ex)
                {
                    MessageBoxUtil.ShowErrorMessage(ex.Message.ToString());
                }
                return list;
            }
            set
            {
                OnPropertyChanged("Printers");
            }
        }
        protected override void Loaded(object CommandParameter)
        {
            if (IsLoad) return;
			IsLoad = true;
            //base.PageSize = 20;
            //Query(null);
            this.mainPage.txt_barcode.Focus();
            serverIP = plugin.Framework.Context.ServiceAddress;
        }
        protected override void Refresh(object CommandParameter)
        {
            SCAN_TXT = "";
            this.mainPage.txt_barcode.Text = "";
            PackageInfo = new TBL_SFC_PACKAGE();
            ScanDatas.Clear();
            AttrDatas.Clear();
            this.mainPage.txt_barcode.Focus();
        }
        private ICommand commandEnterDown;
        public ICommand CommandEnterDown
        {
            get { return commandEnterDown ?? (commandEnterDown = new RelayCommand<object>(EnterDown, (object CommandParameter) => true)); }
        }
        string rst = "";

        SubmitModel model = new SubmitModel();
        public void EnterDown(object CommandParameter)
        {
            string barcode = this.mainPage.txt_barcode.Text.ToString().Trim();
            if (CommandParameter != null && CommandParameter.ToString() == "ENTER" && barcode != "")
            {
                if (string.IsNullOrEmpty(barcode))
                {
                    BackgroundColor = ColorCllection[1];//红色
                    MessageBoxUtil.ShowErrorMessage("扫入了空的条码，请重试！");
                    return;
                }

                string json = GetOrderInfo(barcode);

                if (string.IsNullOrEmpty(json))
                {
                    BackgroundColor = ColorCllection[1];//红色
                    MessageBoxUtil.ShowErrorMessage("无数据返回,请检查");
                    return;
                }

                AttrDatas.Clear();

                List<SubmitModel> QModel = JsonConvert.DeserializeObject<List<SubmitModel>>(json);

                if (QModel.Count > 0)
                {
                    model.CID = QModel[0].CID;
                    model.CITEM_ID = QModel[0].CITEM_ID;
                    model.CBARCODE = QModel[0].CBARCODE;
                    model.CQTY = QModel[0].CQTY;
                    model.CORDER_ID = QModel[0].CORDER_ID;
                    model.CORDER_NO = QModel[0].CORDER_NO;
                    model.CITEM_CODE = QModel[0].CITEM_CODE;
                    model.CCYCLE = QModel[0].CCYCLE;
                    model.CBATCH_NUMBER = QModel[0].CBATCH_NUMBER;
                    model.CMO_LOT = QModel[0].CMO_LOT;
                    model.CCUSTOMER_CODE = QModel[0].CCUSTOMER_CODE;
                    model.CCUSTOMER_MATERIAL = QModel[0].CCUSTOMER_MATERIAL;
                    model.CCUSTOMER_MODEL = QModel[0].CCUSTOMER_MODEL;
                    model.CEND_CUSTOMER = QModel[0].CEND_CUSTOMER;
                    model.CPARAM_VALUE = QModel[0].CPARAM_VALUE;

                    mainPage.txt_CBARCODE.Text = model.CBARCODE;
                    mainPage.txt_ITEM_NO.Text = model.CITEM_CODE;
                    mainPage.txt_CCUSTOMER_MATERIAL.Text = model.CCUSTOMER_MATERIAL;
                    mainPage.txt_CYCLE.Text = model.CCYCLE;
                    mainPage.txt_QTY.Text = model.CQTY.ToString();
                    //mainPage.txt_QTY.Text = txt_unpacking_qty;
                }
                else
                {
                    BackgroundColor = ColorCllection[1];//红色
                    MessageBoxUtil.ShowErrorMessage("无数据");
                    return;
                }

                addScanData(model);


                addScanDataMes(barcode + "：扫描成功");
                this.mainPage.txt_barcode.Text = "";
            }


        }
        //打印内箱标签
        private ICommand printPackageCommand;
        public ICommand PrintPackageCommand
        {
            get { return printPackageCommand ?? (printPackageCommand = new RelayCommand<object>(PrintPackage, (object CommandParameter) => true)); }
        }
        protected virtual void PrintPackage(object CommandParameter)
        {
            BackgroundColor = ColorCllection[2];//绿色

            if (AttrDatas.Count > 0)
            {
                List<SubmitModel> listModel = new List<SubmitModel>();

                SubmitModel model = new SubmitModel();

                foreach (var item in AttrDatas)
                {
                    model.CID = item.CID;
                    model.CBARCODE = item.CBARCODE;
                    model.CQTY = item.CQTY;
                    model.CORDER_ID = item.CORDER_ID;
                    model.CORDER_NO = item.CORDER_NO;
                    model.CITEM_ID = item.CITEM_ID;
                    model.CCYCLE = item.CCYCLE;
                    model.CBATCH_NUMBER = item.CBATCH_NUMBER;
                    model.CITEM_CODE = item.CITEM_CODE;
                    model.CLEVEL = 1;
                    model.CPACKING_TIME = DateTime.Now;
                    model.CSTATUS = "PACKAGE_BARCODE_STATUS_1";
                    model.CMO_LOT = item.CMO_LOT;
                    model.CCUSTOMER_CODE = item.CCUSTOMER_CODE;
                    model.CCUSTOMER_MATERIAL = item.CCUSTOMER_MATERIAL;
                    model.CCUSTOMER_MODEL = item.CCUSTOMER_MODEL;
                    model.CREMARK = item.CCYCLE;
                    model.CUSER_CREATED = CurUser.UserName;
                    model.CPARAM_VALUE = item.CPARAM_VALUE;
                    model.SPLIT_QTY =Convert.ToInt32(mainPage.txt_unpacking_qty.Text);//拆分数量

                   // listModel.Add(model);
                }
                string PostCation = JsonConvert.SerializeObject(model);

                try
                {
                    string url = string.Format(@"/api/Package/PackagePrint/UnpackingBoxPrint");
                    rst = Program.POSTRequest(serverIP + url, PostCation);
                }
                catch (Exception ex)
                {
                    MessageBoxUtil.ShowErrorMessage(ex.Message);
                    return;
                }

                if (rst == "无法连接到远程服务器")
                {
                    MessageBoxUtil.ShowErrorMessage("无法连接到远程服务器");
                    return;
                }

                try
                {

                    JObject jo = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rst));//返回的外箱信息
                    string json = jo["data"]["Datas"].ToString();
                    TBL_SFC_PACKAGE packModel = JsonConvert.DeserializeObject<TBL_SFC_PACKAGE>(json);

                    MessageBoxUtil.ShowMessage("拆箱成功!新箱号为:" + packModel.CBARCODE);
                }
                catch (Exception ex)
                {
                    MessageBoxUtil.ShowMessage("发生异常:" + ex.Message);

                    return;
                }

            }

        }

        //返回列表
        public void addScanData(SubmitModel model)
        {
            //BackgroundColor = ColorCllection[1];

            bool isflag = false;
            bool isflag2 = false;
            if (AttrDatas.Count > 0)
            {
                //for (int i = 0; i < ScanDatas.Count; i++)
                //{
                //    if (model.CBARCODE == attrDatas[i].CBARCODE)
                //    {
                //        isflag = true;
                //    }

                //    if (model.CITEM_CODE != AttrDatas[i].CITEM_CODE)
                //    {
                //        isflag2 = true;
                //    }
                //}

                //if (isflag)
                //{
                //    MessageBoxUtil.ShowErrorMessage("不允许多次扫描同一个条码!");
                //    return;
                //}

                //if (isflag2)
                //{
                //    MessageBoxUtil.ShowErrorMessage("不同料号不能合箱!");
                //    return;
                //}


            }

            AttrDatas.Insert(0, new SubmitModel
            {
                CID = model.CID,
                CBARCODE = model.CBARCODE,
                CQTY = model.CQTY,
                CORDER_ID = model.CORDER_ID,
                CORDER_NO = model.CORDER_NO,
                CITEM_ID = model.CITEM_ID,
                CITEM_CODE = model.CITEM_CODE,
                CCYCLE = model.CCYCLE,
                CBATCH_NUMBER = model.CBATCH_NUMBER,
                CMO_LOT = model.CMO_LOT,
                CCUSTOMER_CODE = model.CCUSTOMER_CODE,
                CCUSTOMER_MATERIAL = model.CCUSTOMER_MATERIAL,
                CCUSTOMER_MODEL = model.CCUSTOMER_MODEL,
                CEND_CUSTOMER = model.CEND_CUSTOMER,
                CPARAM_VALUE = model.CPARAM_VALUE
            });


        }

        //返回消息
        public void addScanDataMes(object message)
        {
            BackgroundColor = ColorCllection[0];//浅绿
            ScanDatas.Insert(0, new ScanModel
            {
                CSCAN_TIME = DateTime.Now,
                CSCAN_INFO = message.ToString()
            });
        }


        /// <summary>
        /// 根据扫描工单查询明细信息
        /// </summary>
        /// <param name="barcode"></param>
        /// <returns></returns>
        public string GetOrderInfo(string barcode)
        {
            //根据工单查询信息
            try
            {
                string url = string.Format(@"/api/Package/PackagePrint/GetBarcode_N?Barcode={0}", barcode);
                url = serverIP + url;
                rst = Program.GetRequest(url);
            }
            catch (Exception ex)
            {
                MessageBoxUtil.ShowErrorMessage(ex.Message);
                return "";
            }

            if (rst == "无法连接到远程服务器")
            {
                MessageBoxUtil.ShowErrorMessage("无法连接到远程服务器");
                return "";
            }

            JObject jo = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rst));
            string json = "";
            if (jo != null)
            {
                if (Convert.ToBoolean(jo["data"]["Success"]) == false)
                {
                    MessageBoxUtil.ShowErrorMessage(jo["data"]["Content"].ToString());
                    return "";
                }

                json = jo["data"]["Datas"].ToString();

            }

            return json;
        }

        public class TBL_SFC_PACKAGE
        {

            public string CBARCODE { get; set; }
            public decimal? CQTY { get; set; }//数量

            public string CCYCLE { get; set; }

            public long CITEM_ID { get; set; }
            public string CITEM_CODE { get; set; }
            public string CCUSTOMER_CODE { get; set; }//客户编码

            public string CCUSTOMER_MATERIAL { get; set; }//客户料号
            public string CCUSTOMER_MODEL { get; set; }//客户型号


        }

        public class SubmitModel
        {
            public long CID { get; set; }
            public long CPARENT_ID { get; set; }

            public string CBARCODE { get; set; }

            public decimal CQTY { get; set; }

            public long CORDER_ID { get; set; }

            public string CORDER_NO { get; set; }

            public long CITEM_ID { get; set; }

            public string CCYCLE { get; set; }

            public string CBATCH_NUMBER { get; set; }

            public string CITEM_CODE { get; set; }

            public int CLEVEL { get; set; }
            public DateTime CPACKING_TIME { get; set; }
            public string CSTATUS { get; set; }

            public string CMO_LOT { get; set; }
            public string CCUSTOMER_CODE { get; set; }


            public string CCUSTOMER_MATERIAL { get; set; }
            public string CCUSTOMER_MODEL { get; set; }

            public decimal CITEM_Weight { get; set; }

            public string CREMARK { get; set; }

            public string CEND_CUSTOMER { get; set; }

            public string CUSER_CREATED { get; set; }

            public string CPARAM_VALUE { get; set; }

            public int SPLIT_QTY { get; set; }//拆分数量

        }
    }
}
