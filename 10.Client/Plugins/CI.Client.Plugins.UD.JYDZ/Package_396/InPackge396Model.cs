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

namespace CI.Client.Plugins.UD.JY.FP.Package.Package_396
{
    public class InPackge396Model : PageViewModelBase
    {
        string serverIP = "";


        public static IDBContext DB = new DBContext();

        //string serverIP = @"http://localhost:6008";//本地环境
        // string serverIP = @"http://218.95.67.64:6682";//中络环境

        InPackge396 mainPage;

        InPkgInitDto _pkgInitDto = new InPkgInitDto();
        public InPackge396Model(IPagePlugin plugin) : base(plugin)
        {
            IsShowRight = true;
            ToolbarRightShowHide = GetResource("CN_GL_HIDE").ToString();
            this.mainPage = plugin as InPackge396;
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


        private ObservableCollection<SALES_ORDER_INFO> attrDatas;
        public ObservableCollection<SALES_ORDER_INFO> AttrDatas
        {
            get
            {
                if (attrDatas == null)
                {
                    attrDatas = new ObservableCollection<SALES_ORDER_INFO>();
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


        private SALES_ORDER_INFO selOrderInfo;
        public SALES_ORDER_INFO SelOrderInfo
        {
            get
            {
                if (selOrderInfo == null)
                {
                    selOrderInfo = new SALES_ORDER_INFO();
                }
                return selOrderInfo;
            }
            set
            {
                if (selOrderInfo != value)
                {
                    selOrderInfo = value;
                    OnPropertyChanged("SelOrderInfo");
                }
            }
        }

        private TBL_SFC_PACKAGE_RULE packageRuleInfo;
        public TBL_SFC_PACKAGE_RULE PackageRuleInfo
        {
            get
            {
                if (packageRuleInfo == null)
                {
                    packageRuleInfo = new TBL_SFC_PACKAGE_RULE();
                }
                return packageRuleInfo;
            }
            set
            {
                if (packageRuleInfo != value)
                {
                    packageRuleInfo = value;
                    OnPropertyChanged("PackageRuleInfo");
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

        private string itemNo="";

        public string ItemNo
        {
            get { return itemNo; }
            set { itemNo= value; OnPropertyChanged("ItemNo"); }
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
            //var window = new SelectCustomerPOWindow("", null, plugin.Framework, OpenWindowCategory.Update, null);
            //if (window.ShowDialog() == true)
            //{
            //    CUSTNAME_PO = window.VM.SelectData.PO_NUMBER;//客户PO
            //    Customer_Desc = window.VM.SelectData.CUSTOMER_DESC;//客户物料
            //    Customer_Part = window.VM.SelectData.CUSTOMER_PART;//客户型号
            //    Customer_PartCP = window.VM.SelectData.CUSTOMER_PARTCP;//厂内型号
            //}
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


        private void ShowPkgRule()
        {
            if (_pkgInitDto.OrderList.Count > 0)
            {
                mainPage.lblPcsPerSet.Content = Convert.ToInt64( _pkgInitDto.OrderList[0].PCS_PER_SET).ToString();
            }
            else
            {
                mainPage.lblPcsPerSet.Content = _pkgInitDto.PkgRuleInfo.CPCS_PER_SET.ToString();
            }
            if (_pkgInitDto.BalanceInfo != null && _pkgInitDto.BalanceInfo.Count > 0)
            {
                mainPage.lblBalance.Content = _pkgInitDto.BalanceInfo[0].QTY_BACKLOG.ToString();
            }

            mainPage.lblWeightPerSet.Content = _pkgInitDto.PkgRuleInfo.CWEIGHT_PER_SET.ToString();
            mainPage.lblQtyIn.Content = _pkgInitDto.PkgRuleInfo.CQTY_IN.ToString();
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
            this.mainPage.txtItemNo.Focus();
            base.PageSize = 20;

            serverIP =plugin.Framework.Context.ServiceAddress;
            //serverIP = @"http://localhost:6008";

            mainPage.txtBatchNo.Text = DateTime.Today.ToString("yyMMdd");

            
        }
        protected override void Refresh(object CommandParameter)
        {
            SCAN_TXT = "";
            this.mainPage.txtItemNo.Text = "";
            SelOrderInfo = new SALES_ORDER_INFO(); 
            ScanDatas.Clear();
            AttrDatas.Clear();
            mainPage.gridOrder.ItemsSource = null;
            mainPage.txtBatchNo.Text = DateTime.Today.ToString("yyMMdd");
            HideControls();//隐藏控件
            this.mainPage.txtItemNo.Focus();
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
            ItemNo = this.mainPage.txtItemNo.Text.ToString().Trim();

            if (string.IsNullOrEmpty(ItemNo))
            {
                MessageBoxHelper.ShowMessage("产品编号不能为空");
                return;
            }

            SearchData();
        }

        private void SearchData()
        {
            string api = $"api/Package/Common/GetInPkgInitInfo?itemNo={ItemNo}";
            string apiUrl = $"{serverIP}/{api}";

            var result = HttpWebRequestHelper.Get<ResponseMessage<InPkgInitDto>>(apiUrl);

            if (!result.data.Success)
            {
                Refresh(null);
                MessageBoxHelper.ShowMessage(result.data.Content);
                return;
            }


            _pkgInitDto = result.data.Datas;

            AttrDatas = new ObservableCollection<SALES_ORDER_INFO>(_pkgInitDto.OrderList);

            if (_pkgInitDto.BalanceInfo[0].QTY_BACKLOG == null)
            {
                MessageBoxHelper.ShowMessage("该产品编号在包装工序没有结存");
                return;
            }

            mainPage.txtPcsQty.Text = ((int)_pkgInitDto.BalanceInfo[0].QTY_BACKLOG).ToString();

            ShowPkgRule();
        }
        public void HideControls()
        {
            //mainPage.lab_so.Visibility = Visibility.Collapsed;
            //mainPage.txt_so.Visibility = Visibility.Collapsed;
            //mainPage.lab_cust_order.Visibility = Visibility.Collapsed;
            //mainPage.txt_cust_order.Visibility = Visibility.Collapsed;
            //mainPage.lab_cust_cust_no.Visibility = Visibility.Collapsed;
            //mainPage.txt_cust_cust_no.Visibility = Visibility.Collapsed;
            //mainPage.lab_lot.Visibility = Visibility.Collapsed;
            //mainPage.txt_lot.Visibility = Visibility.Collapsed;
            //mainPage.lab_address.Visibility = Visibility.Collapsed;
            //mainPage.cbx_address.Visibility = Visibility.Collapsed;
            //mainPage.lab_remark.Visibility = Visibility.Hidden;
            //mainPage.txt_remark.Visibility = Visibility.Hidden;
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
            if (string.IsNullOrEmpty(SelOrderInfo.SALES_ORDER))
            {
                MessageBoxHelper.ShowMessage("请选择销售单");
                return;
            }

            //非空判断
            if (string.IsNullOrEmpty(mainPage.txtCycle.Text.Trim()))
            {
                MessageBoxHelper.ShowMessage("周期不能为空");
                return;
            }

            if (mainPage.txtCycle.Text.Trim().Length !=6)
            {
                MessageBoxHelper.ShowMessage($"周期{mainPage.txtCycle.Text.Trim()}错误，格式如：yyMMdd");
                return;
            }

            if (string.IsNullOrEmpty(mainPage.txtCycle.Text.Trim()))
            {
                MessageBoxHelper.ShowMessage("周期不能为空");
                return;
            }

            if (mainPage.txtBatchNo.Text.Trim().Length != 6)
            {
                throw new Exception($"批次号{mainPage.txtBatchNo.Text.Trim()}错误，格式如：yyMMdd");
            }

            //var flag = DateTime.TryParse("20" + mainPage.txtBatchNo.Text.Trim(), out DateTime tmpDate);
            //if (!flag)
            //{
            //    throw new Exception($"批次号{mainPage.txtBatchNo.Text.Trim()}错误，格式如：yyMMdd");
            //}

            if (string.IsNullOrEmpty(mainPage.txtPcsQty.Text.Trim()))
            {
                MessageBoxHelper.ShowMessage("装包数量不能为空");
                return;
            }

            var flag = int.TryParse(mainPage.txtPcsQty.Text.Trim(), out int pcsQty);
            if (!flag)
            {
                MessageBoxHelper.ShowMessage("装包数量必须为整型");
                return;
            }

            PkgInfo396 pkgInfo = new PkgInfo396();
            pkgInfo.Qty = int.Parse(mainPage.txtPcsQty.Text.Trim());

            int backLog = 0;

            if (_pkgInitDto.BalanceInfo[0].QTY_BACKLOG != null)
            {
                backLog = (int)_pkgInitDto.BalanceInfo[0].QTY_BACKLOG;
            }
            else
            {
                MessageBoxHelper.ShowMessage($"该产品：{_pkgInitDto.BalanceInfo[0].QTY_BACKLOG}");
                return;
            }

            if (pkgInfo.Qty > backLog)
            {
                MessageBoxHelper.ShowMessage($"装包数量不能大于当前结存数量：{_pkgInitDto.BalanceInfo[0].QTY_BACKLOG}");
                return;
            }

            pkgInfo.BalanceInPkg = (int)_pkgInitDto.BalanceInfo[0].QTY_BACKLOG;
            pkgInfo.CustCode = selOrderInfo.CUST_CODE;
            pkgInfo.CustomerMatlNo = selOrderInfo.CUSTOMER_MATL_DESC;
            pkgInfo.CustomerModel = selOrderInfo.CUSTOMER_PART_DESC;
            pkgInfo.Cycle = mainPage.txtCycle.Text.Trim();
            pkgInfo.ItemNo = selOrderInfo.ITEM_NO;
            pkgInfo.ItemVersion = selOrderInfo.ITEM_VERSION;
            pkgInfo.LotNo = mainPage.txtBatchNo.Text.Trim();
            pkgInfo.PkgRuleInfo = _pkgInitDto.PkgRuleInfo;
            pkgInfo.PkgType = 1;
            pkgInfo.PONumber = selOrderInfo.PO_NUMBER;
            pkgInfo.PrintTime = DateTime.Now;
            pkgInfo.SaleOrderNo = selOrderInfo.SALES_ORDER;
            pkgInfo.WorkFlowId = 0;
            pkgInfo.WorkFlowNo = "";
            pkgInfo.ChannelNo = "0";
            pkgInfo.OpUser = CurUser.UserName;

            string api = $"api/Package/Package/Save396InPackage";
            string apiUrl = $"{serverIP}/{api}";

            //MessageBoxHelper.ShowMessage(apiUrl);
            string data = JSONHelper.SerializeJSON<PkgInfo396>(pkgInfo);
            var result = HttpWebRequestHelper.Post<ResponseMessage<List<TemplateTagDto>>>(apiUrl,data);

            if (!result.data.Success)
            {
                MessageBoxHelper.ShowMessage(result.data.Content);
                return;
            }

            PrintPkgLabel(result.data.Datas);
        }


        private void PrintPkgLabel(List<TemplateTagDto> tagList)
        {

            //开始打印
            BarTender.Application btApp;
            BarTender.Format bFormat;

            btApp = new BarTender.Application();

            string templatePath = "";
            foreach (var tag in tagList)//循环打印
            {
                templatePath = DownloadTemplate(tag.TempatePath);
                //btApp = new BarTender.Application();
                bFormat = btApp.Formats.Open(templatePath, false, "");

              
                bFormat.Printer = PRINT_NAME;
                bFormat.IdenticalCopiesOfLabel = 1;// 打印份数

                // 导入测点到模板
                foreach (var item in tag.TagList)
                {
                    bFormat.SetNamedSubStringValue(item.Key, item.Value);
                }

                bFormat.PrintOut(false, false);
                bFormat.Close(BarTender.BtSaveOptions.btDoNotSaveChanges); //退出时是否保存标签

            }

            btApp.Quit(BarTender.BtSaveOptions.btDoNotSaveChanges);

            BackgroundColor = ColorCllection[2];

            //清空界面
            this.mainPage.txtItemNo.Text = "";
            this.mainPage.txtItemNo.Focus();
            SelOrderInfo = new SALES_ORDER_INFO();
            _pkgInitDto.BalanceInfo.Clear();
            _pkgInitDto.OrderList.Clear();
            _pkgInitDto.PkgRuleInfo = new TBL_SFC_PACKAGE_RULE();
            AttrDatas.Clear();

            mainPage.txtPcsQty.Text = "";

            mainPage.txtCycle.Text = "";

        }

        private string DownloadTemplate(string path)
        {
            //下载模板
            string url = path;
            int lastIndex = url.LastIndexOf('/');

            string filePath = AppDomain.CurrentDomain.BaseDirectory + @"Template\Print\" + url.Substring(lastIndex + 1);

            if (!File.Exists(filePath))
            {
                // 下载文件

                using (WebClient client = new WebClient())
                {
                    client.DownloadFile(serverIP + url, filePath);
                }
            }

            return filePath;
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

            return "";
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
