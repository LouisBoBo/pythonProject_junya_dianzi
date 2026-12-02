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

using CI.Client.Plugins.UD.JY.FP.Package.Model;
using CI.Client.Common.Model;
using CI.Base.MVVM;
using System.IO;
using System.Net;

namespace CI.Client.Plugins.UD.JY.FP.Package
{
    public class ScanSetBarcodePkgModel : PageViewModelBase
    {
        OpenWindowCategory opType = OpenWindowCategory.Add;
        ScanSetBarcodePkg mainPage;


        

        ScanSetBarcodeDto _scanInPkgDto = new ScanSetBarcodeDto();

        string serverIP = "";

        private Dictionary<string, string> _customerDict = new Dictionary<string, string>();
        public ScanSetBarcodePkgModel(IPagePlugin plugin) : base(plugin)
        {
            IsShowRight = true;
            ToolbarRightShowHide = GetResource("CN_GL_HIDE").ToString();
            this.mainPage = plugin as ScanSetBarcodePkg;
            ViewPage = mainPage;
            Framework = mainPage.Framework;
            Children = this;

            if (ColorCllection.Count == 0)
            {
                ColorCllection.Add("#808000");//浅绿
                ColorCllection.Add("#8B0000");//红色
                ColorCllection.Add("#008000");//绿色
                //ColorCllection.Add("#000080");//蓝色
            }

            _customerDict.Add("264", "CL000019");
            _customerDict.Add("398", "CL000071");
            _customerDict.Add("175", "CL000100");
            _customerDict.Add("259", "CL000099");
            _customerDict.Add("382", "CL000102");
            _customerDict.Add("360", "CL000103");
            _customerDict.Add("278", "CL000098");
            _customerDict.Add("487", "CL000090");
            _customerDict.Add("472", "CL000089");
            _customerDict.Add("134", "CL000131");
            _customerDict.Add("308", "CL000139");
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
        private ObservableCollection<TBL_SFC_PACKAGE_SET> attrDatas;
        public ObservableCollection<TBL_SFC_PACKAGE_SET> AttrDatas
        {
            get
            {
                if (attrDatas == null)
                {
                    attrDatas = new ObservableCollection<TBL_SFC_PACKAGE_SET>();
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
        private TBL_SFC_PACKAGE_SET packageInfo;
        public TBL_SFC_PACKAGE_SET PackageInfo
        {
            get
            {
                if (packageInfo == null)
                {
                    packageInfo = new TBL_SFC_PACKAGE_SET();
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
            ScanDatas.Clear();
            AttrDatas.Clear();
            serverIP = plugin.Framework.Context.ServiceAddress;
            this.mainPage.txt_barcode.Focus();
            mainPage.txtBatchNo.Text = DateTime.Today.ToString("yyMMdd");
        }
        protected override void Refresh(object CommandParameter)
        {
            SCAN_TXT = "";
            this.mainPage.txt_barcode.Text = "";
            PackageInfo = new TBL_SFC_PACKAGE_SET();
            ScanDatas.Clear();
            AttrDatas.Clear();
            this.mainPage.txt_barcode.Focus();
        }
        private ICommand commandEnterDown;
        public ICommand CommandEnterDown
        {
            get { return commandEnterDown ?? (commandEnterDown = new RelayCommand<object>(EnterDown, (object CommandParameter) => true)); }
        }
        public void EnterDown(object CommandParameter)
        {
            string newBarcode = this.mainPage.txt_barcode.Text.ToString().Trim();
            if (CommandParameter != null && CommandParameter.ToString() == "ENTER" && newBarcode != "")
            {
                string oldBarcode = "";
                if (AttrDatas.Count > 0)
                {
                    if (AttrDatas.Where(a => a.CBARCODE == newBarcode).Any())
                    {
                        //判断是否重复扫描
                        TBL_SFC_PACKAGE_SET en = AttrDatas.Where(a => a.CBARCODE == newBarcode).First();
                        if (en != null)
                        {
                            // addScanData(en.CBARCODE + "：条码已扫描，不能重复扫描");
                            MessageBoxUtil.ShowErrorMessage(en.CBARCODE + "：条码已扫描，不能重复扫描");
                            this.mainPage.txt_barcode.Text = "";
                            return;
                        }
                    }
                    oldBarcode = AttrDatas[0].CBARCODE;
                }
                
                if (attrDatas.Count > 0)
                {
                    _scanInPkgDto.FirstSetInfo = attrDatas[attrDatas.Count - 1];
                }
                else
                {
                    // 第一个内包，重新初始化
                    _scanInPkgDto = new ScanSetBarcodeDto();
                }

                _scanInPkgDto.Barcode = newBarcode;

                var rst = PostData(PluginConsts.PluginName, Services.ScanSetBarcode, _scanInPkgDto);
                if (rst.data == null)
                {
                    MessageBoxUtil.ShowMessage("服务不存在，请联系管理员");
                    return;
                }
                if (rst.data.Success == "false")
                {
                    // addScanData(rst.data.Content);
                    MessageBoxUtil.ShowErrorMessage(rst.data.Content.ToString());
                }
                else
                {

                    //decimal pcsQty = 0;
                    //if (PackageInfo != null)
                    //{
                    //    pcsQty = (decimal)PackageInfo.CQTY;
                    //}
                    //PackageInfo = rst.GetData<VM_PACKAGE>();
                    //PackageInfo.SUM_QTY = (decimal)PackageInfo.CQTY + pcsQty;

                    //PackageInfo.CSEQ = AttrDatas.Count + 1;

                   

                    _scanInPkgDto = rst.GetData<ScanSetBarcodeDto>();

                    this.AttrDatas.Insert(0, _scanInPkgDto.ThisSetInfo);

                    int idx = 1;
                    for (int seq = attrDatas.Count - 1; seq >= 0; seq--)
                    {
                        AttrDatas[seq].CSEQ = idx;
                        idx++;
                    }

                    //addScanData(PackageInfo.CPLAIN_CODE + "：扫描成功");
                    BackgroundColor = ColorCllection[2];

                    if (attrDatas.Count == 1)
                    {
                        ShowPkgRule();
                    }

                    //if (AttrDatas.Count >= _scanInPkgDto.PkgRuleInfo.CQTY_OUT)
                    //{
                    //    //自动关箱打印
                    //    ClosePrint(null);
                    //}
                }
                this.mainPage.txt_barcode.Text = "";
            }
        }


        private void ShowPkgRule()
        {
           

            mainPage.lblQtyIn.Content = _scanInPkgDto.PkgRuleInfo.CQTY_IN.ToString();
            mainPage.lblMuxItem.Content = _scanInPkgDto.PkgRuleInfo.CIS_MULTI_ITEM == "N" ? "否" : "是";
            mainPage.lblMuxLot.Content = _scanInPkgDto.PkgRuleInfo.CIS_MULTI_ORDER == "N" ? "否" : "是";
            mainPage.lblMuxLotNo.Content = _scanInPkgDto.PkgRuleInfo.CIS_MULTI_LOT == "N" ? "否" : "是";
            mainPage.lblMuxCycle.Content = _scanInPkgDto.PkgRuleInfo.CIS_MULTI_CYCLE == "N" ? "否" : "是";

            if (_scanInPkgDto.OrderList.Count > 0)
            {
                mainPage.lblPcsPerSet.Content = _scanInPkgDto.OrderList[0].PCS_PER_SET.ToString();
                mainPage.lblPoNumber.Content = _scanInPkgDto.OrderList[0].PO_NUMBER;
                mainPage.lblCustItemNo.Content = _scanInPkgDto.OrderList[0].CUSTOMER_MATL_DESC;
            }
            else
            {
                mainPage.lblPcsPerSet.Content = _scanInPkgDto.PkgRuleInfo.CPCS_PER_SET.ToString();
            }

            // mainPage.lblIsVerifyWeight.Content =_scanInPkgDto.PkgRuleInfo.CISVERIFY_WEIGHT == 1?"是":"否";

            //if (_scanInPkgDto.PkgRuleInfo.CISVERIFY_WEIGHT == 1)
            //{
            //    mainPage.lblPkgWeight.Content = _scanInPkgDto.PkgRuleInfo.CPKG_WEIGHT.ToString();
            //    if (_scanInPkgDto.PkgRuleInfo.CDEVIATION > 0)
            //    {
            //        mainPage.lblPkgWeight.Content = $"{_scanInPkgDto.PkgRuleInfo.CPKG_WEIGHT.ToString()}(±{_scanInPkgDto.PkgRuleInfo.CDEVIATION})" ;
            //    }
            //}
            //else
            //{
            //    mainPage.lblPkgWeight.Content = "/";
            //}


        }

        private ICommand closePrintCommand;
        public ICommand ClosePrintCommand
        {
            get { return closePrintCommand ?? (closePrintCommand = new RelayCommand<object>(ClosePrint, (object CommandParameter) => true)); }
        }
        //关箱并打印
        protected virtual void ClosePrint(object CommandParameter)
        {
            if (AttrDatas.Count == 0)
            {
                MessageBoxUtil.ShowMessage("请先扫描条码");
                return;
            }

            PkgInfo396 pkgInfo = new PkgInfo396();
            
            int backLog = 0;

            if (_scanInPkgDto.BalanceInfo[0].QTY_BACKLOG != null)
            {
                backLog = (int)_scanInPkgDto.BalanceInfo[0].QTY_BACKLOG;
            }
            

            //if (pkgInfo.Qty > _scanInPkgDto.BalanceInfo[0].QTY_BACKLOG)
            //{
            //    MessageBoxHelper.ShowMessage($"装包数量不能大于当前结存数量：{_scanInPkgDto.BalanceInfo[0].QTY_BACKLOG}");
            //    return;
            //}

            pkgInfo.Qty = attrDatas.Count ;
            if (attrDatas[0].CTYPE == "SET")
            {
                pkgInfo.Qty = attrDatas.Count * int.Parse(mainPage.lblPcsPerSet.Content.ToString());
            }

            pkgInfo.BalanceInPkg = backLog;
            pkgInfo.SetList = attrDatas.ToList();

            pkgInfo.CustCode = attrDatas[0].CCUST_CODE;
            pkgInfo.CustomerMatlNo = _scanInPkgDto.OrderList[0].CUSTOMER_MATL_DESC;
            pkgInfo.CustomerModel = _scanInPkgDto.OrderList[0].CUSTOMER_PART_DESC;
            pkgInfo.Cycle = attrDatas[0].CCYCLE_CODE.Trim();

            if (pkgInfo.CustCode == "396")
            {
                if (attrDatas[0].CCYCLE_CODE.Trim().Length == 4)
                {
                    pkgInfo.Cycle = $"20{attrDatas[0].CCYCLE_CODE.Trim()}";
                }
            }
            else
            {
                pkgInfo.Cycle = attrDatas[0].CCYCLE_CODE.Trim();
            }
            pkgInfo.ItemNo = attrDatas[0].CITEM_NO;
            pkgInfo.ItemVersion = attrDatas[0].CITEM_VERSION;
            pkgInfo.LotNo = mainPage.txtBatchNo.Text.Trim();
            pkgInfo.PkgRuleInfo = _scanInPkgDto.PkgRuleInfo;
            pkgInfo.PkgType = 1;
            pkgInfo.PONumber = _scanInPkgDto.OrderList[0].PO_NUMBER;
            pkgInfo.PrintTime = DateTime.Now;
            pkgInfo.SaleOrderNo = _scanInPkgDto.OrderList[0].SALES_ORDER;
            pkgInfo.WorkFlowId = 0;
            pkgInfo.WorkFlowNo = attrDatas[0].CLOT_ID;
            pkgInfo.ChannelNo = "0";
            pkgInfo.OpUser = CurUser.UserName;
            pkgInfo.PcsPerSet = int.Parse( mainPage.lblPcsPerSet.Content.ToString());

            string api = $"api/Package/Package/SaveScanSetInPackage";
            string apiUrl = $"{serverIP}/{api}";

            //MessageBoxHelper.ShowMessage(apiUrl);
            string data = JSONHelper.SerializeJSON<PkgInfo396>(pkgInfo);
            var result = HttpWebRequestHelper.Post<ResponseMessage<List<TemplateTagDto>>>(apiUrl, data);

            if (!result.data.Success)
            {
                MessageBoxHelper.ShowMessage(result.data.Content);
                return;
            }
            List<TemplateTagDto> tagList = result.data.Datas;

            PrintPkgLabel(tagList);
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
            this.mainPage.txt_barcode.Text = "";
            AttrDatas.Clear();
            
            //PackageInfo = new TBL_SFC_PACKAGE();
            //addScanData(model.CBARCODE + "：打印成功");
            BackgroundColor = ColorCllection[2];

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
        private void Print(TBL_SFC_PACKAGE model)
        {
            long templateId = 0;
            //获取标签变量信息
            string barcode = Uri.EscapeDataString(model.CBARCODE);
            var rst = GetData(PluginConsts.PluginName, string.Format(Services.GetAllTagData, templateId, barcode));
            if (rst.data == null)
            {
                MessageBoxUtil.ShowMessage("服务不存在，请联系管理员");
                return;
            }
            if (rst.data.Success == "false")
            {
                addScanData(rst.data.Content);
                return;
            }
            ObservableCollection<TBL_BD_TAG> tag_list = rst.GetObservableCollection<TBL_BD_TAG>();
            //变量赋值
            Dictionary<string, string> dic = new Dictionary<string, string>();
            foreach (var item in tag_list)
            {
                dic.Add(item.CTAG_NAME, item.CTAG_DATA);
            }

            //bartender11打印
            BarTender.Application btApp;
            BarTender.Format bFormat;
            //Label路径位置
            string strPath = AppDomain.CurrentDomain.BaseDirectory + tag_list[0].CTEMPLATE_PATH;
            // Create a new instance of BarTender
            btApp = new BarTender.Application();
            //打开label
            bFormat = btApp.Formats.Open(strPath, false, "");
            //传入打印机名称
            //bFormat.Printer = PRINT_NAME;
            // 将对应变量赋值
            foreach (var item in dic)
            {
                bFormat.SetNamedSubStringValue(item.Key, item.Value);
            }


            //打印张数
            //bool isNewSunwoda = CheckIsNewSunwoda(model.CCUSTOMER_ID);
            //if (isNewSunwoda)
            //{
            //    bFormat.IdenticalCopiesOfLabel = 1;
            //}
            //else
            //{
            //    bFormat.IdenticalCopiesOfLabel = 2;
            //}


            // 全部打印2张
            // bFormat.IdenticalCopiesOfLabel = 2;

            //打印张数
            

            bFormat.IdenticalCopiesOfLabel = 1;
            bFormat.PrintOut(false, false);
            bFormat.Close(BarTender.BtSaveOptions.btDoNotSaveChanges); //退出时是否保存标签
            btApp.Quit(BarTender.BtSaveOptions.btDoNotSaveChanges);

            //打印
            //string printResult = LabelPrint.Print(AppDomain.CurrentDomain.BaseDirectory + tag_list[0].CTEMPLATE_PATH, 1, dic).ToUpper();
            //清空数据
            this.mainPage.txt_barcode.Text = "";
            AttrDatas.Clear();
            //PackageInfo = new TBL_SFC_PACKAGE();
            //addScanData(model.CBARCODE + "：打印成功");
            BackgroundColor = ColorCllection[2];
        }

        private bool CheckIsNewSunwoda(string customerId)
        {
            if (customerId == "278" || customerId == "259" || customerId == "360"
                            || customerId == _customerDict["278"]
                            || customerId == _customerDict["259"]
                            || customerId == _customerDict["360"])
            {
                return true;
            }
            return false;
        }
        //解绑
        private ICommand removeCommand;
        public ICommand RemoveCommand
        {
            get { return removeCommand ?? (removeCommand = new RelayCommand<object>(Remove, (object CommandParameter) => true)); }
        }
        protected virtual void Remove(object CommandParameter)
        {
            //var window = new EditWindow("", null, plugin.Framework, OpenWindowCategory.Update, SelectData);
            //if (window.ShowDialog() == true)
            //{

            //}
        }
        //拆箱
        private ICommand devanningCommand;
        public ICommand DevanningCommand
        {
            get { return devanningCommand ?? (devanningCommand = new RelayCommand<object>(Devanning, (object CommandParameter) => true)); }
        }
        protected virtual void Devanning(object CommandParameter)
        {
            //var window = new DevanningWindow("", null, plugin.Framework, OpenWindowCategory.Update, SelectData);
            //if (window.ShowDialog() == true)
            //{

            //}
        }
        public void addScanData(object message)
        {
            BackgroundColor = ColorCllection[1];
            ScanDatas.Insert(0, new ScanModel
            {
                CSCAN_TIME = DateTime.Now,
                CSCAN_INFO = message.ToString()
            });
        }
    }
}
