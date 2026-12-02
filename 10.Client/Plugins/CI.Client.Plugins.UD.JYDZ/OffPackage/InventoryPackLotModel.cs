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
using System.Linq;
using System.Drawing.Printing;
using System.Data;
using CI.Client.Plugins.UD.JY.FP.Package.Model;
using Newtonsoft.Json.Linq;
using CI.Base.MVVM;
using CI.Client.Common.Model;
using System.Net;
using static CI.Client.Plugins.UD.JY.FP.Package.OffPackage.InventoryPackLotModel;
using System.Security.Cryptography;
using System.IO;
using Seagull.BarTender.Print;
using BarTender;
using CI.Client.Plugins.UD.JY.FP.Package.GetPackage;
using System.Windows.Controls;
using System.Windows.Forms;

namespace CI.Client.Plugins.UD.JY.FP.Package.OffPackage
{
    public class InventoryPackLotModel : PageViewModelBase
    {
        string itemId = "";
        string LotNO = "";
        string serverIP = "";

        string N_PackUrl = "";
        string W_PackUrl = "";

        public static IDBContext DB = new DBContext();

        //string serverIP = @"http://localhost:6008";//本地环境
        // string serverIP = @"http://218.95.67.64:6682";//中络环境

        InventoryPackLot mainPage;
        public InventoryPackLotModel(IPagePlugin plugin) : base(plugin)
        {
            IsShowRight = true;
            ToolbarRightShowHide = GetResource("CN_GL_HIDE").ToString();
            this.mainPage = plugin as InventoryPackLot;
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


        private ObservableCollection<TBL_SFC_PACKAGE> attrDatas;
        public ObservableCollection<TBL_SFC_PACKAGE> AttrDatas
        {
            get
            {
                if (attrDatas == null)
                {
                    attrDatas = new ObservableCollection<TBL_SFC_PACKAGE>();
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

        DateTime _CDATE = DateTime.Now.Date;
        public DateTime CDATE
        {
            get
            {
                return _CDATE;
            }
            set
            {
                _CDATE = value;
                OnPropertyChanged("CDATE");
                if (!IsLoad) return;
            }
        }


        //扫描横幅颜色

        public static List<string> ColorCllection = new List<string>();//["","",""];

        public string backgroundColor = "#808000";
        public string BackgroundColor
        {
            get
            {

                return backgroundColor;
            }
            set
            {
                if (backgroundColor != value)
                {
                    backgroundColor = value;
                    OnPropertyChanged("BackgroundColor");
                }
            }
        }
        public string boxColor = "#8D0000";
        public string BoxColor
        {
            get
            {

                return boxColor;
            }
            set
            {
                if (boxColor != value)
                {
                    boxColor = value;
                    OnPropertyChanged("BoxColor");
                }
            }
        }
        public string cycleColor = "#8D0000";
        public string CycleColor
        {
            get
            {

                return cycleColor;
            }
            set
            {
                if (cycleColor != value)
                {
                    cycleColor = value;
                    OnPropertyChanged("CycleColor");
                }
            }
        }
        public string setWeightColor = "#8D0000";
        public string SetWeightColor
        {
            get
            {

                return setWeightColor;
            }
            set
            {
                if (setWeightColor != value)
                {
                    setWeightColor = value;
                    OnPropertyChanged("SetWeightColor");
                }
            }
        }
        public string qtyColor = "#8D0000";
        public string QtyColor
        {
            get
            {

                return qtyColor;
            }
            set
            {
                if (qtyColor != value)
                {
                    qtyColor = value;
                    OnPropertyChanged("QtyColor");
                }
            }
        }
        public string effetiveMonthColor = "#000000";
        public string EffetiveMonthColor
        {
            get
            {

                return effetiveMonthColor;
            }
            set
            {
                if (effetiveMonthColor != value)
                {
                    effetiveMonthColor = value;
                    OnPropertyChanged("EffetiveMonthColor");
                }
            }
        }
        public string dateColor = "#000000";
        public string DateColor
        {
            get
            {

                return dateColor;
            }
            set
            {
                if (dateColor != value)
                {
                    dateColor = value;
                    OnPropertyChanged("DateColor");
                }
            }
        }
        public string sumQtyColor = "#8D0000";
        public string SumQtyColor
        {
            get
            {

                return sumQtyColor;
            }
            set
            {
                if (sumQtyColor != value)
                {
                    sumQtyColor = value;
                    OnPropertyChanged("SumQtyColor");
                }
            }
        }
        //SCAN_TXT
        public string _SCAN_TXT = String.Empty;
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
        //打印机
        string _PRINT_NAME_W = "";

        public string PRINT_NAME_W
        {
            get
            {
                return _PRINT_NAME_W;
            }
            set
            {
                _PRINT_NAME_W = value;
                OnPropertyChanged("PRINT_NAME_W");
            }
        }


        string _FCUSTNAME_W = "";//首次客户名称

        public string FCUSTNAME_W
        {
            get
            {
                return _FCUSTNAME_W;
            }
            set
            {
                _FCUSTNAME_W = value;
                OnPropertyChanged("FCUSTNAME_W");
                // setLab();
            }
        }


        //客户名称
        string _CUSTNAME_W = "";

        public string CUSTNAME_W
        {
            get
            {
                return _CUSTNAME_W;
            }
            set
            {
                _CUSTNAME_W = value;
                OnPropertyChanged("CUSTNAME_W");
                // setLab();
            }
        }

        //客户PO
        string _CUSTNAME_PO = "";

        public string CUSTNAME_PO
        {
            get
            {
                return _CUSTNAME_PO;
            }
            set
            {
                _CUSTNAME_PO = value;
                OnPropertyChanged("CUSTNAME_PO");
                // setLab();
            }
        }

        //客户物料
        string _Customer_Desc = "";

        public string Customer_Desc
        {
            get
            {
                return _Customer_Desc;
            }
            set
            {
                _Customer_Desc = value;
                OnPropertyChanged("Customer_Desc");
                // setLab();
            }
        }

        //客户型号
        string _Customer_Part = "";

        public string Customer_Part
        {
            get
            {
                return _Customer_Part;
            }
            set
            {
                _Customer_Part = value;
                OnPropertyChanged("Customer_Part");
                // setLab();
            }
        }

        //厂内型号
        string _Customer_PartCP = "";

        public string Customer_PartCP
        {
            get
            {
                return _Customer_PartCP;
            }
            set
            {
                _Customer_PartCP = value;
                OnPropertyChanged("Customer_PartCP");
                // setLab();
            }
        }


        private ICommand selCustomerCommand;
        public ICommand SelCustomerCommand
        {
            get { return selCustomerCommand ?? (selCustomerCommand = new RelayCommand<object>(selCustomer, (object CommandParameter) => true)); }
        }


        /// <summary>
        /// 选择产品型号
        /// </summary>
        /// <param name="CommandParameter"></param>
        protected virtual void selCustomer(object CommandParameter)
        {
            var window = new SelectCustomerPOWindow("", null, plugin.Framework, OpenWindowCategory.Update, null);
            if (window.ShowDialog() == true)
            {
                CUSTNAME_PO = window.VM.SelectData.ITEM_NO;//客户PO
                //Customer_Desc = window.VM.SelectData.CUSTOMER_DESC;//客户物料
                //Customer_Part = window.VM.SelectData.CUSTOMER_PART;//客户型号
                //Customer_PartCP = window.VM.SelectData.CUSTOMER_PARTCP;//厂内型号
            }
        }



        string _PRINTNAME = "";

        public string PRINTNAME
        {
            get
            {
                return _PRINTNAME;
            }
            set
            {
                _PRINTNAME = value;
                OnPropertyChanged("PRINTNAME");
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
     
        //发货地
        public List<TBL_SYS_DICTIONARY> AddressList
        {
            get
            {
                List<TBL_SYS_DICTIONARY> list = new List<TBL_SYS_DICTIONARY>();
                try
                {
                    list.Add(new TBL_SYS_DICTIONARY { CDIC_NAME = "中山", CDIC_CODE = "中山" });
                    list.Add(new TBL_SYS_DICTIONARY { CDIC_NAME = "重庆", CDIC_CODE = "重庆" });
                    list.Add(new TBL_SYS_DICTIONARY { CDIC_NAME = "692", CDIC_CODE = "692" });
                }
                catch (Exception ex)
                {
                    MessageBoxUtil.ShowErrorMessage(ex.Message.ToString());
                }
                return list;
            }
            set
            {
                OnPropertyChanged("AddressList");
            }
        }
        protected override void Loaded(object CommandParameter)
        {
            if (IsLoad) return;
            IsLoad = true;
            ScanDatas.Clear();
            AttrDatas.Clear();
            this.mainPage.txt_barcode.Focus();
            base.PageSize = 20;

           serverIP =plugin.Framework.Context.ServiceAddress;
            // serverIP = @"http://localhost:6008";
            
        }
        protected override void Refresh(object CommandParameter)
        {
            SCAN_TXT = "";
            itemId = "";
            this.mainPage.txt_barcode.Text = "";
            PackageInfo = new TBL_SFC_PACKAGE();
            ScanDatas.Clear();
            AttrDatas.Clear();
            mainPage.AttrGrid.ItemsSource = null;
            HideControls();//隐藏控件
            this.mainPage.txt_barcode.Focus();
        }
        private ICommand commandEnterDown;
        public ICommand CommandEnterDown
        {
            get { return commandEnterDown ?? (commandEnterDown = new RelayCommand<object>(EnterDown, (object CommandParameter) => true)); }
        }

        #region 变量
        string rst = "";
        string rst2 = "";
        long CITEM_ID = 0;
        string CUSTOMER_CODE = "";
        string CCYLE = "";

        string CEND_CUSTOMER = "";

        decimal CITEM_Weight = 0;//产品重量
        decimal Nweight = 0;//隔板重量

        string CMO_ID = "";
        string CIS_MULTI_X = "";

        string CITEM_SPEC = "";

        string CLEN = "0";
        string CWIDTH = "0";
        string CHEIGHT = "0";

        string CPARAM_VALUE = "";
        #endregion

      
        public void EnterDown(object CommandParameter)
        {
            string lotNo = this.mainPage.txt_barcode.Text.ToString().Trim();
            LotNO = lotNo;//扫描的工单
            if (CommandParameter != null && CommandParameter.ToString() == "ENTER" && lotNo != "")
            {
                CUSTNAME_PO = "";
                Customer_Desc = "";
                Customer_Part = "";
                Customer_PartCP = "";

                PackageInfo = new TBL_SFC_PACKAGE();
                AttrDatas = new ObservableCollection<TBL_SFC_PACKAGE>();//清空内箱条码列表
                HideControls();//隐藏控件

                //根据工单查询信息
                try
                {
                    string url = string.Format(@"/api/Package/PackagePrint/GetInfo_JYDZ?orderNo={0}&itemId={1}", LotNO, 0);
                    url = serverIP + url;
                    rst = Program.GetRequest(url);
                }
                catch (Exception ex)
                {
                    addScanData(ex.Message);
                    return;
                }

                if (rst == "无法连接到远程服务器")
                {
                    addScanData("无法连接到远程服务器");
                    return;
                }

                if (rst2 == "无法连接到远程服务器")
                {
                    addScanData("无法连接到远程服务器");
                    return;
                }

                JObject jo = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rst));

                if (jo != null)
                {
                    if (Convert.ToBoolean(jo["data"]["Success"]) == false)
                    {
                        addScanData(jo["data"]["Content"]);
                        return;
                    }

                    //CPARAM_VALUE = Convert.ToString(jo["data"]["Datas"]["CPARAM_VALUE"]);//板厚

                    CITEM_ID = Convert.ToInt64(jo["data"]["Datas"]["CITEM_ID"]);

                    //string url2 = string.Format(@"/api/Package/PackagePrint/GetQty?itemId={0}", CITEM_ID);
                    //url2 = serverIP + url2;
                    //rst2 = Program.GetRequest(url2);

                    //JObject jo2 = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rst2));
                    //string json = "";
                    //string MinQty = "0";
                    //string MAXQty = "0";


                    //if (string.IsNullOrEmpty(Convert.ToString(jo["data"]["Datas"]["CITEM_WEIGHT"])))
                    //{
                    //    CITEM_Weight = 0;
                    //}
                    //else
                    //{
                    //    CITEM_Weight = Convert.ToDecimal(jo["data"]["Datas"]["CITEM_WEIGHT"]);
                    //}


                    //if (jo2 != null)
                    //{
                    //    json = jo2["data"]["Datas"].ToString();

                    //    List<QtyModel> QModel = JsonConvert.DeserializeObject<List<QtyModel>>(json);

                    //    if (QModel.Count > 0)
                    //    {

                    //        MinQty = QModel[0].CMIN_QTY;
                    //        MAXQty = QModel[0].CMAX_QTY;

                    //        if (CIS_MULTI_X == "Y")
                    //        {
                    //            mainPage.txtSetYQty.IsEnabled = true;
                    //        }
                    //        else
                    //        {
                    //            mainPage.txtSetYQty.IsEnabled = false;
                    //        }
                    //    }
                    //    else
                    //    {
                    //        MinQty = "0";
                    //        MAXQty = "0";
                    //        Nweight = 0;
                    //        mainPage.txtSetYQty.IsEnabled = false;
                    //    }
                    //}


                    mainPage.CITEM_NO.Text = jo["data"]["Datas"]["CITEM_NO"].ToString();
                    mainPage.CUSTOMER_TYPE.Text = jo["data"]["Datas"]["CCUSTOMER_MODEL"].ToString();//客户型号
                    mainPage.CCUSTOMER_MATERIAL.Text = jo["data"]["Datas"]["CCUSTOMER_MATERIAL"].ToString();//客户料号

                    mainPage.txtAllSumQty.Text = jo["data"]["Datas"]["MoQty"].ToString();//总数
                    mainPage.txtPrintSumQty.Text = jo["data"]["Datas"]["PrintQty"].ToString();//已打印数量


                    CMO_ID = jo["data"]["Datas"]["CMO_ID"].ToString();//CMO_ID
                    int AllSumQty = Convert.ToInt32(mainPage.txtAllSumQty.Text);//总数
                    int PrintQty = Convert.ToInt32(mainPage.txtPrintSumQty.Text);//已打印数量
                    mainPage.txtSumQty.Text = (AllSumQty - PrintQty).ToString();//可以打印数量



                    //mainPage.txtSetYQty.Text = MinQty;//单包数量
                    //mainPage.txtBoxQty.Text = MAXQty;//标准数量

                    CUSTOMER_CODE = jo["data"]["Datas"]["CUSTOMER_CODE"].ToString();//客户编号
                    CEND_CUSTOMER = jo["data"]["Datas"]["CEND_CUSTOMER"].ToString();//尾号客户
                    CCYLE = jo["data"]["Datas"]["CCYLE"].ToString();//周期
                    mainPage.txtCycle.Text = CCYLE;

                    CITEM_SPEC = jo["data"]["Datas"]["CITEM_SPEC"].ToString();//物料描述

                    addScanData("包装信息获取成功");
                }
                else
                {
                    addScanData("包装信息获取失败！");
                }

                 N_PackUrl = AppDomain.CurrentDomain.BaseDirectory + @"Template\Print\测试内箱1.btw";//内箱模板名称
                 W_PackUrl = AppDomain.CurrentDomain.BaseDirectory + @"Template\Print\测试外标1.btw";//外箱模板名称

                #region 根据料号获取打印模板
                // 根据料号获取模板并下载
                string citem_No = mainPage.CITEM_NO.Text;
                string Serverurl = string.Format(@"/api/Package/LabelTemplate/TemplateUrl?CITEM_NO={0}", citem_No);

                try
                {
                    rst = Program.GetRequest(serverIP + Serverurl);
                }
                catch (Exception ex)
                {

                    addScanData(ex.Message);
                    return;
                }

                if (rst == "无法连接到远程服务器")
                {
                    addScanData("无法连接到远程服务器");
                    return;
                }

                JObject ject = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rst));

                if (ject != null)
                {
                    if (Convert.ToBoolean(ject["data"]["Success"]) == false)
                    {
                        addScanData(ject["data"]["Content"]);
                        return;
                    }
                    string jectjson = ject["data"]["Datas"].ToString();
                    List<ItemUrl> ItemUrl_MO = JsonConvert.DeserializeObject<List<ItemUrl>>(jectjson);


                    if (ItemUrl_MO.Count == 0)
                    {
                        addScanData("未配置打印模板");
                        return;
                    }

                    if (ItemUrl_MO.Count == 1)
                    {

                        if (ItemUrl_MO[0].CTEMPLATE_PATH == "")
                        {
                            addScanData("还未配置打印模板");
                            return;
                        }
                    }

                    if (ItemUrl_MO.Count == 2)
                    {

                        if (ItemUrl_MO[0].CTEMPLATE_PATH == "")
                        {
                            addScanData("还未配置打印模板");
                            return;
                        }
                        if (ItemUrl_MO[1].CTEMPLATE_PATH == "")
                        {
                            addScanData("还未配置打印模板");
                            return;
                        }
                    }



                    string filePath = "";
                    foreach (var item in ItemUrl_MO)
                    {
                        //下载模板
                        string url = item.CTEMPLATE_PATH;
                        int lastIndex = url.LastIndexOf('/');
                        if (item.CTEMPLATE_GROUP_NO == "PackageInner")//内箱
                        {
                            filePath = AppDomain.CurrentDomain.BaseDirectory + @"Template\Print\" + url.Substring(lastIndex + 1);
                            N_PackUrl = filePath;//内箱
                        }
                        else
                        {
                            filePath = AppDomain.CurrentDomain.BaseDirectory + @"Template\Print\" + url.Substring(lastIndex + 1);
                            W_PackUrl = filePath;//外箱
                        }


                        //if (!CheckFileMD5(url, filePath))
                        //{
                        using (WebClient client = new WebClient())
                        {
                            client.DownloadFile(serverIP + url, filePath);
                        }
                        // }
                    }
                }

                #endregion


            }
        }
        public void HideControls()
        {
            mainPage.lab_so.Visibility = Visibility.Collapsed;
            mainPage.txt_so.Visibility = Visibility.Collapsed;
            mainPage.lab_cust_order.Visibility = Visibility.Collapsed;
            mainPage.txt_cust_order.Visibility = Visibility.Collapsed;
            mainPage.lab_cust_cust_no.Visibility = Visibility.Collapsed;
            mainPage.txt_cust_cust_no.Visibility = Visibility.Collapsed;
            mainPage.lab_lot.Visibility = Visibility.Collapsed;
            mainPage.txt_lot.Visibility = Visibility.Collapsed;
            mainPage.lab_address.Visibility = Visibility.Collapsed;
            mainPage.cbx_address.Visibility = Visibility.Collapsed;
            mainPage.lab_remark.Visibility = Visibility.Hidden;
            mainPage.txt_remark.Visibility = Visibility.Hidden;
        }


        //打印内箱标签
        private ICommand printPackageCommand;
        public ICommand PrintPackageCommand
        {
            get { return printPackageCommand ?? (printPackageCommand = new RelayCommand<object>(PrintPackage, (object CommandParameter) => true)); }
        }

        /// <summary>
        /// 条码打印
        /// </summary>
        /// <param name="CommandParameter"></param>
        protected virtual void PrintPackage(object CommandParameter)
        {
            //非空判断
            if (string.IsNullOrEmpty(mainPage.txt_barcode.Text))
            {
                addScanData("请扫描工单!");
                return;
            }
            if (string.IsNullOrEmpty(mainPage.CITEM_NO.Text))
            {
                addScanData("请录入产品型号!");
                return;
            }
            //if (!string.IsNullOrEmpty(mainPage.txtBatch_Number.Text))
            //{
            //    if (mainPage.txtBatch_Number.Text.Length != 7)
            //    {
            //        addScanData("批次号必须为7位数!");
            //        return;
            //    }
            //}

            if (string.IsNullOrEmpty(mainPage.txtAllSumQty.Text))
            {
                addScanData("工单数量为空!");
                return;
            }

            if (string.IsNullOrEmpty(mainPage.txtSumQty.Text))
            {
                addScanData("请录入打印数量!");
                return;
            }
            if (string.IsNullOrEmpty(mainPage.txtSetYQty.Text))
            {
                addScanData("请录入单包数量!");
                return;
            }
            if (string.IsNullOrEmpty(mainPage.txtBoxQty.Text))
            {
                addScanData("请录入标准数量!");
                return;
            }
            if (string.IsNullOrEmpty(mainPage.txtCycle.Text))
            {
                addScanData("请录入周期!");
                return;
            }

            if (Convert.ToDouble(mainPage.txtSumQty.Text) <= 0)
            {
                addScanData("打印数量不能为0!");
                return;
            }

            if (Convert.ToDouble(mainPage.txtSetYQty.Text) <= 0)
            {
                addScanData("单包数量不能为0!");
                return;
            }


            int AllQty = Convert.ToInt32(mainPage.txtAllSumQty.Text);//总数
            int PrintQty = Convert.ToInt32(mainPage.txtPrintSumQty.Text);//已经打印数量
            int RQty = Convert.ToInt32(mainPage.txtSumQty.Text);//本次数量
            string XOUT = "";
            if (RQty > (AllQty - PrintQty))
            {
                addScanData("本次打印数量，不能大于可打印数量!");
                return;
            }


            //int SetYQty=Convert.ToInt32(Convert.ToDecimal(mainPage.txtSetYQty.Text));//单包数量

            //if (SetYQty > RQty)
            //{
            //    addScanData("单包数量不能大于本次打印数量");
            //    return;
            //}


            //调用离线打印接口
            SubmitModel model = new SubmitModel();
            model.CORDER_NO = mainPage.txt_barcode.Text;//工单
            model.CITEM_ID = CITEM_ID;//工单ID
            if (mainPage.PrintType.Text == "是")
            {
                model.CIS_BILAYER = "1";//是否套打
            }
            else
            {
                model.CIS_BILAYER = "0";//正常
            }

            model.SUM_QTY = mainPage.txtSumQty.Text;//本次打印数量
            model.CQTY = mainPage.txtSetYQty.Text;//单箱数
            model.CBOX_QTY = mainPage.txtBoxQty.Text;//标准数
            model.CBATCH_NUMBER = mainPage.txtBatch_Number.Text;//批次号
            model.CCYCLE = mainPage.txtCycle.Text;//周期
            model.CREMARK = mainPage.txtCycle.Text;//备注
            model.CMO_ID = CMO_ID;
            model.PrintUser = CurUser.UserName;
            model.CPARAM_VALUE = CPARAM_VALUE;
            model.EXPAND1 = "";
          

            if (mainPage.chkState1.IsChecked == true)
            {
                model.XOUT= XOUT = "X-OUT";
            }
            else
            {
                model.XOUT= XOUT = "";
            }

            string PostCation = JsonConvert.SerializeObject(model);

            try
            {
                string url = string.Format(@"/api/Package/PackagePrint/OfflinePrint_JYDZ");
                rst = Program.POSTRequest(serverIP + url, PostCation);
            }
            catch (Exception ex)
            {
                addScanData(ex.Message);
                return;
            }

            if (rst == "无法连接到远程服务器")
            {
                addScanData("无法连接到远程服务器");
                return;
            }

            JObject jo = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rst));

            string json = jo["data"]["Datas"].ToString();
            List<PackModel> Model2 = JsonConvert.DeserializeObject<List<PackModel>>(json);

            List<PackModel> Model = Model2.OrderBy(p => p.CLEVEL).ToList();//按内箱排序

            if (Model == null)
            {
                addScanData("当前工单无打印数据,请重试!");
                return;
            }



            #region 参数
            long packageOutId = 0;//外箱ID
            long orderId = 0;
            long itemId = 0;
            string cycle = "";
            string lotNo = "";
            string packageDate = "";
            string remark = "";

            #endregion



            //Label路径位置
            string strPath = "";
            //开始打印
            BarTender.Application btApp;
            BarTender.Format bFormat;

            btApp = new BarTender.Application();
            foreach (var model2 in Model)//循环打印
            {

                if (model2.CLEVEL == "2")
                {
                    strPath = W_PackUrl;
                    packageOutId = model2.CID;
                }
                else
                {
                    strPath = N_PackUrl;
                }


                orderId = model2.CORDER_ID;
                itemId = model2.CITEM_ID;
                cycle = model2.CREMARK;

                btApp = new BarTender.Application();
                bFormat = btApp.Formats.Open(strPath, false, "");

                //var tt1=  bFormat.GetNamedSubStringValue("CustomerMaterielNo");
                //var tt = bFormat.NamedSubStrings;
                //var tt1 = bFormat.NumberSerializedLabels;

                //var tt2 = bFormat.Databases;

                //var boject = bFormat.Objects;
                bFormat.Printer = PRINT_NAME;
                bFormat.IdenticalCopiesOfLabel = 1;

                string cproduction_date = mainPage.CPRODUCTION_DATE.SelectedDate==null?"":mainPage.CPRODUCTION_DATE.SelectedDate.GetValueOrDefault().ToString();
                string cps_datetime = mainPage.CPS_DATETIME.SelectedDate==null?"":mainPage.CPS_DATETIME.SelectedDate.GetValueOrDefault().ToString();

                var rsts = "";
                //获取要打印的标签变量
                #region 获取打印标签变量
                int CQTY = Convert.ToInt32(Convert.ToDecimal(model2.CQTY));//数量
                cycle = mainPage.txtCycle.Text;//周期
                string Batch_Number = mainPage.txtBatch_Number.Text;//客户批次号
                string variableUrl = string.Format(@"/api/Package/PackagePrint/GetPACKAGE_VARIABLE?packageOutId={0}&orderId={1}&itemId={2}&cycle={3}&lotNo={4}&packageDate={5}&remark={6}&cqty={7}&cbarcode={8}&Batch_Number={9}&xout={10}&cproduction_date={11}&cps_datetime={12}", packageOutId, orderId, itemId, cycle, lotNo, packageDate, remark, CQTY, model2.CBARCODE, Batch_Number,XOUT, cproduction_date, cps_datetime);

                try
                {
                    rsts = Program.GetRequest(serverIP + variableUrl);
                }
                catch (Exception ex)
                {

                    addScanData(ex.Message);
                    return;
                }

                if (rsts == "无法连接到远程服务器")
                {
                    addScanData("无法连接到远程服务器");
                    return;
                }

                JObject json_Val = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rsts));

                List<Variable> Variable_list = null;
                if (json_Val != null)
                {
                    string jectjson = json_Val["data"]["Datas"].ToString();
                    Variable_list = JsonConvert.DeserializeObject<List<Variable>>(jectjson);
                }

                if (Variable_list != null)
                {
                    foreach (var item in Variable_list)
                    {

                        try
                        {
                            var tt = bFormat.GetNamedSubStringValue(item.CKEY);
                        }
                        catch (Exception ex)
                        {

                            continue;
                        }

                        bFormat.SetNamedSubStringValue(item.CKEY, item.CVALUE);

                        //if (item.CKEY == "周期")
                        //{
                        //    bFormat.SetNamedSubStringValue(item.CKEY, mainPage.txtCycle.Text);
                        //}
                        //  else 

                        //if (item.CKEY == "客户批次号")
                        //{
                        //    bFormat.SetNamedSubStringValue(item.CKEY, mainPage.txtBatch_Number.Text);
                        //}

                        //else
                        //{

                        // }
                    }

                }

                #endregion

                //获取流水号字段
                List<Variable> Variable_list2 = JsonConvert.DeserializeObject<List<Variable>>(GetSFC_PACKAGE_RULENO(itemId));

                if (Variable_list2 != null)
                {
                    foreach (var item in Variable_list2)
                    {
                        try
                        {
                            var tt = bFormat.GetNamedSubStringValue(item.CKEY);
                        }
                        catch (Exception)
                        {
                            continue;
                        }

                        if (item.CKEY.Contains("条形码"))
                        {
                            string sql = $"update TBL_SFC_PACKAGE set EXPAND1='{GetRuleString(Convert.ToInt64(item.CVALUE), Convert.ToInt32(model2.CQTY).ToString())}' where CBARCODE='{model2.CBARCODE}'";
                            DB.MainDB.Ado.ExecuteCommand(sql);
                        }

                        bFormat.SetNamedSubStringValue(item.CKEY, GetRuleString(Convert.ToInt64(item.CVALUE),Convert.ToInt32(model2.CQTY).ToString()));
                    }

                }


                bFormat.PrintOut(false, false);
                bFormat.Close(BarTender.BtSaveOptions.btDoNotSaveChanges); //退出时是否保存标签
            }

            btApp.Quit(BarTender.BtSaveOptions.btDoNotSaveChanges);

            foreach (var item in Model)
            {
                if (item.CLEVEL == "2")
                {
                    item.CLEVEL = "外箱";
                }
                else
                {
                    item.CLEVEL = "内箱";
                }

            }

            mainPage.AttrGrid.ItemsSource = Model;//列表展示打印条码

            addScanData("条码打印成功");
            BackgroundColor = ColorCllection[2];

            //清空界面
            this.mainPage.txt_barcode.Text = "";
            this.mainPage.txt_barcode.Focus();
            mainPage.CITEM_NO.Text = "";
            mainPage.txtBatch_Number.Text = "";
            mainPage.txtSumQty.Text = "";
            mainPage.txtSetYQty.Text = "";
            mainPage.txtBoxQty.Text = "";
            mainPage.CUSTOMER_TYPE.Text = "";
            mainPage.CCUSTOMER_MATERIAL.Text = "";
            mainPage.txtCycle.Text = "";
            mainPage.txtAllSumQty.Text = "";
            mainPage.txtPrintSumQty.Text = "";



        }


        public class Auto_Rule_Model
        {
            public long ruleID { get; set; }
            public Dictionary<string, string> dicParam { get; set; }
            public int qty { get; set; }
            public bool isUpdate { get; set; } = true;
        }


        //解绑
        private ICommand removeCommand;
        public ICommand RemoveCommand
        {
            get { return removeCommand ?? (removeCommand = new RelayCommand<object>(Remove, (object CommandParameter) => true)); }
        }
        protected virtual void Remove(object CommandParameter)
        {
            //var window = new EditWindow("", null, plugin.Framework, OpenWindowCategory.Update, null);
            //if (window.ShowDialog() == true)
            //{

            //}
        }

        protected virtual void Devanning(object CommandParameter)
        {
            //var window = new DevanningWindow("", null, plugin.Framework, OpenWindowCategory.Update, null);
            //if (window.ShowDialog() == true)
            //{

            //}
        }
        public void addScanData(object message)
        {
            //BackgroundColor = ColorCllection[1];
            ScanDatas.Insert(0, new ScanModel
            {
                CSCAN_TIME = DateTime.Now,
                CSCAN_INFO = message.ToString()
            });
        }

        public static string GetMD5Hash(string path)
        {
            using (var md5 = MD5.Create())
            {
                using (var stream = File.OpenRead(path))
                {
                    var hash = md5.ComputeHash(stream);
                    return BitConverter.ToString(hash).Replace("-", "").ToUpperInvariant();
                }
            }
        }

        public static bool CheckFileMD5(string filePath1, string filePath2)
        {
            string hash1 = GetMD5Hash(filePath1);
            string hash2 = GetMD5Hash(filePath2);
            return hash1 == hash2;
        }


        //public long GetRuleID(long itemId, long CITEM_RULE_TYPE)
        //{
        //    long Rule_ID = 0;
        //    var rulerst = "";

        //    try
        //    {
        //        string url = string.Format(@"/api/Package/PackagePrint/GetRule_Id?CITEM_ID={0}&CITEM_RULE_TYPE={1}", itemId, CITEM_RULE_TYPE);
        //        url = serverIP + url;
        //        rulerst = Program.GetRequest(url);
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBoxUtil.ShowErrorMessage(ex.Message);
        //        return 0;
        //    }

        //    if (rulerst == "无法连接到远程服务器")
        //    {
        //        MessageBoxUtil.ShowErrorMessage("无法连接到远程服务器");
        //        return 0;
        //    }

        //    JObject jo1 = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rulerst));
        //    string json2 = "";
        //    if (jo1 != null)
        //    {
        //        if (Convert.ToBoolean(jo1["data"]["Success"]) == false)
        //        {
        //            MessageBoxUtil.ShowErrorMessage(jo1["data"]["Content"].ToString());
        //            return 0;
        //        }

        //        json2 = jo1["data"]["Datas"].ToString();
        //        List<RuleModel> QModel = JsonConvert.DeserializeObject<List<RuleModel>>(json2);

        //        if (QModel.Count > 0)
        //        {
        //            Rule_ID = QModel[0].CRULE_ID;
        //        }
        //    }

        //    return Rule_ID;
        //}



        public string GetSFC_PACKAGE_RULENO(long itemId)
        {
            var rsts2 = "";
            //获取要打印的标签变量
            string variableUrl2 = string.Format(@"/api/Package/PackagePrint/GetSFC_PACKAGE_RULENO?itemId={0}", itemId);

            try
            {
                rsts2 = Program.GetRequest(serverIP + variableUrl2);
            }
            catch (Exception ex)
            {

                addScanData(ex.Message);
                return "";
            }

            if (rsts2 == "无法连接到远程服务器")
            {
                addScanData("无法连接到远程服务器");
                return "";
            }

            JObject json_Val2 = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rsts2));
            string jectjson2 = "";
            if (json_Val2 != null)
            {
                jectjson2 = json_Val2["data"]["Datas"].ToString();
            }

            return jectjson2;
        }


        public string GetSFC_PACKAGE_RULE(long ruleId,string orderNo,string cycle,string qty)
        {
            var rsts2 = "";
            //获取要打印的标签变量
            string variableUrl2 = string.Format(@"/api/Package/PackagePrint/GetSFC_PACKAGE_RULEJYDZ?ruleId={0}&orderNo={1}&cycle={2}&qty={3}", ruleId,orderNo,cycle,qty);

            try
            {
                rsts2 = Program.GetRequest(serverIP + variableUrl2);
            }
            catch (Exception ex)
            {

                addScanData(ex.Message);
                return "";
            }

            if (rsts2 == "无法连接到远程服务器")
            {
                addScanData("无法连接到远程服务器");
                return "";
            }

            JObject json_Val2 = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rsts2));
            string jectjson2 = "";
            if (json_Val2 != null)
            {
                jectjson2 = json_Val2["data"]["Datas"].ToString();
            }

            return jectjson2;
        }

        /// <summary>
        /// 获取编码规则
        /// </summary>
        /// <param name="RuleId"></param>
        /// <returns></returns>
        public string GetRuleString(long RuleId,string qty)
        {
            Dictionary<string, string> dicParam = new Dictionary<string, string>();

            List<Variable> Variable_list2 = JsonConvert.DeserializeObject<List<Variable>>(GetSFC_PACKAGE_RULE(RuleId, mainPage.txt_barcode.Text, mainPage.txtCycle.Text,qty));

            if (Variable_list2 != null)
            {
                foreach (var item in Variable_list2)
                {
                    dicParam.Add(item.CKEY,item.CVALUE);
                }
            }

            //dicParam.Add("CCUSTOMER_MATERIAL", mainPage.CCUSTOMER_MATERIAL.Text.Trim());//客户料号
            //dicParam.Add("CCYCLE", mainPage.txtCycle.Text);//周期

            Auto_Rule_Model wwmodel = new Auto_Rule_Model();
            wwmodel.ruleID = RuleId;
            wwmodel.qty = 1;
            wwmodel.dicParam = dicParam;

            string PostCation1 = JsonConvert.SerializeObject(wwmodel);

            string url1 = string.Format(@"/api/bd/RuleGenerator/GetCodeByRuleID");//获取流水号外箱
            string rst1 = Program.POSTRequest(serverIP + url1, PostCation1);

            JObject jo1 = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rst1));

            string RuleCode = Convert.ToString(jo1["data"]["Datas"][0]);

            return RuleCode;
        }


        ///// <summary>
        ///// 根据RUlEID获取流水号
        ///// </summary>
        ///// <param name="RuleId"></param>
        //public string GetRuleString(long RuleId)
        //{
        //    Auto_Rule_Model wwmodel = new Auto_Rule_Model();
        //    wwmodel.ruleID = RuleId;
        //    wwmodel.qty = 1;

        //    string PostCation1 = JsonConvert.SerializeObject(wwmodel);

        //    string url1 = string.Format(@"/api/bd/RuleGenerator/GetCodeByRuleID");//获取流水号外箱
        //    string rst1 = Program.POSTRequest(serverIP + url1, PostCation1);

        //    JObject jo1 = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rst1));

        //    string RuleCode = Convert.ToString(jo1["data"]["Datas"][0]);

        //    return RuleCode;
        //}




        private ObservableCollection<TBL_BD_ITEM_EXTEND_All> customerList;
        public ObservableCollection<TBL_BD_ITEM_EXTEND_All> CustomerList
        {
            get
            {
                if (customerList == null)
                {
                    customerList = new ObservableCollection<TBL_BD_ITEM_EXTEND_All>();
                }
                return customerList;
            }
            set
            {
                if (customerList != value)
                {
                    customerList = value;
                    OnPropertyChanged("CustomerList");
                }
            }
        }


        private ObservableCollection<TBL_BD_ITEM_EXTEND_All> printselect;
        public ObservableCollection<TBL_BD_ITEM_EXTEND_All> PrintSelect
        {
            get
            {
                if (printselect == null)
                {
                    printselect = new ObservableCollection<TBL_BD_ITEM_EXTEND_All>();

                    PrintSelect.Insert(0, new TBL_BD_ITEM_EXTEND_All { CUSTOMER_CODE = "1", CUSTOMER_ABBR = "是" });
                    PrintSelect.Insert(1, new TBL_BD_ITEM_EXTEND_All { CUSTOMER_CODE = "0", CUSTOMER_ABBR = "否" });
                }
                return printselect;
            }
            set
            {
                if (printselect != value)
                {
                    printselect = value;
                    OnPropertyChanged("PrintSelect");
                }
            }
        }


        public class SubmitModel
        {
            public string CORDER_NO { get; set; }

            public long CITEM_ID { get; set; }

            public string CIS_BILAYER { get; set; }

            public string SUM_QTY { get; set; }

            public string CQTY { get; set; }

            public string CBOX_QTY { get; set; }

            public string CCYCLE { get; set; }

            public string CBATCH_NUMBER { get; set; }

            public string CREMARK { get; set; }

            public string CMO_ID { get; set; }

            public string PrintUser { get; set; }

            public string CPARAM_VALUE { get; set; }

            public string XOUT { get; set; }

            public string EXPAND1 { get; set; }
        }


        public class RuleModel
        {
            public long CRULE_ID { get; set; }
        }


        public class PackModel
        {

            public long CID { get; set; }
            public string CBARCODE { get; set; }

            public long CITEM_ID { get; set; }

            public decimal CQTY { get; set; }

            public string CLEVEL { get; set; }

            public string CBATCH_NUMBER { get; set; }

            public string CREMARK { get; set; }

            public long CORDER_ID { get; set; }

        }


        public class QtyModel
        {
            public decimal CBOX_WEIGHT { get; set; }
            public string CMIN_QTY { get; set; }
            public string CMAX_QTY { get; set; }

            public string CIS_MULTI_X { get; set; }

            public string CLEN { get; set; }
            public string CWIDTH { get; set; }
            public string CHEIGHT { get; set; }
        }

        public class ItemUrl
        {
            public string CTEMPLATE_PATH { get; set; }
            public string CTEMPLATE_GROUP_NO { get; set; }
        }

        public class Variable
        {
            public string CKEY { get; set; }
            public string CVALUE { get; set; }
        }





    }
}
