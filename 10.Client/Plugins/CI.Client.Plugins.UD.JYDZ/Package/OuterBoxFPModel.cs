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
using CI.Client.Plugins.UD.JY.FP.Package.Package;
using System.Globalization;
using System.Windows.Controls;
using System.Text.RegularExpressions;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using DevExpress.Office.Utils;
using SqlSugar;

namespace CI.Client.Plugins.UD.JY.FP.Package
{
    public class OuterBoxFPModel : PageViewModelBase
    {
        OpenWindowCategory opType = OpenWindowCategory.Add;
        OuterBoxFP mainPage;



        
        ScanInPkgDto _scanInPkgDto = new ScanInPkgDto();

        string serverIP = "";//本地环境;

        private Dictionary<string, string> _customerDict = new Dictionary<string, string>();
        public OuterBoxFPModel(IPagePlugin plugin) : base(plugin)
        {
            IsShowRight = true;
            ToolbarRightShowHide = GetResource("CN_GL_HIDE").ToString();
            this.mainPage = plugin as OuterBoxFP;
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
        private ObservableCollection<VM_PACKAGE> attrDatas;
        public ObservableCollection<VM_PACKAGE> AttrDatas
        {
            get
            {
                if (attrDatas == null)
                {
                    attrDatas = new ObservableCollection<VM_PACKAGE>();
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
        private VM_PACKAGE packageInfo;
        public VM_PACKAGE PackageInfo
        {
            get
            {
                if (packageInfo == null)
                {
                    packageInfo = new VM_PACKAGE();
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
        private TBL_SFC_PACKAGE_RULE packageRule;
        public TBL_SFC_PACKAGE_RULE PackageRule
        {
            get
            {
                if (packageRule == null)
                {
                    packageRule = new TBL_SFC_PACKAGE_RULE();
                }
                return packageRule;
            }
            set
            {
                // 先取消旧对象的监听（如果有）
                if (packageRule != null)
                {
                    packageRule.PropertyChanged -= OnPackageRulePropertyChanged;
                }
                    

                packageRule = value;
                if (packageRule != null)
                {
                    packageRule.PropertyChanged += OnPackageRulePropertyChanged;
                    OnPropertyChanged(nameof(PackageRule));
                    // 通知所有依赖 PackageRule 的属性
                    OnPropertyChanged(nameof(IsProductMixed));
                    OnPropertyChanged(nameof(IslblMuxLot));
                    OnPropertyChanged(nameof(IslblMuxLotNo));
                    OnPropertyChanged(nameof(IslblMuxCycle));
                    OnPropertyChanged(nameof(IslblIsVerifyWeight));
                }
            }
        }
        // 当 PackageRule 内部属性变化时，触发 UI 更新
        private void OnPackageRulePropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case nameof(TBL_SFC_PACKAGE_RULE.CIS_MULTI_ITEM):
                    OnPropertyChanged(nameof(IsProductMixed));
                    break;
                case nameof(TBL_SFC_PACKAGE_RULE.CIS_MULTI_ORDER):
                    OnPropertyChanged(nameof(IslblMuxLot));
                    break;
                case nameof(TBL_SFC_PACKAGE_RULE.CIS_MULTI_LOT):
                    OnPropertyChanged(nameof(IslblMuxLotNo));
                    break;
                case nameof(TBL_SFC_PACKAGE_RULE.CIS_MULTI_CYCLE):
                    OnPropertyChanged(nameof(IslblMuxCycle));
                    break;
                case nameof(TBL_SFC_PACKAGE_RULE.CISVERIFY_WEIGHT):
                    OnPropertyChanged(nameof(IslblIsVerifyWeight));
                    break;
            }
        }
        // 是否混产品
        public bool IsProductMixed
        {
            get {
              return PackageRule.CIS_MULTI_ITEM == "N" ? false : true;
            } 
            set
            {
                
                PackageRule.CIS_MULTI_ITEM = value ? "Y" : "N";
                    OnPropertyChanged(nameof(IsProductMixed));
                    OnPropertyChanged(nameof(PackageRule)); // 通知模型更新
                    mainPage.lblMuxItem.Content = PackageRule.CIS_MULTI_ITEM == "N" ? "否" : "是";
                
            }
        }
        //是否混工单
        public bool IslblMuxLot
        {
            get => PackageRule?.CIS_MULTI_ORDER != "N";
            set
            {
                if (PackageRule != null)
                {
                    PackageRule.CIS_MULTI_ORDER = value ? "Y" : "N";
                    OnPropertyChanged(nameof(IslblMuxLot));
                    OnPropertyChanged(nameof(PackageRule)); // 通知模型更新
                    mainPage.lblMuxLot.Content = PackageRule.CIS_MULTI_ORDER == "N" ? "否" : "是";
                }
            }
        }
        //是否混批次
        public bool IslblMuxLotNo
        {
            get => PackageRule?.CIS_MULTI_LOT != "N";
            set
            {
                if (PackageRule != null)
                {
                    PackageRule.CIS_MULTI_LOT = value ? "Y" : "N";
                    OnPropertyChanged(nameof(IslblMuxLotNo));
                    OnPropertyChanged(nameof(PackageRule)); // 通知模型更新
                    mainPage.lblMuxLotNo.Content = PackageRule.CIS_MULTI_LOT == "N" ? "否" : "是";
                }
            }
        }
        private bool _IslblMuxCycle;
        //是否混周期
        public bool IslblMuxCycle
        {
            get => _IslblMuxCycle= PackageRule?.CIS_MULTI_CYCLE != "N";// PackageRule?.CIS_MULTI_CYCLE != "N";
            set
            {

                if (PackageRule != null)
                {
                    PackageRule.CIS_MULTI_CYCLE = value ? "Y" : "N";
                    OnPropertyChanged(nameof(IslblMuxCycle));
                    OnPropertyChanged(nameof(PackageRule)); // 通知模型更新
                    mainPage.lblMuxCycle.Content = PackageRule.CIS_MULTI_CYCLE == "N" ? "否" : "是";
                }
            }
        }
        //是否验证重量
        public bool IslblIsVerifyWeight
        {
            get =>PackageRule?.CISVERIFY_WEIGHT != 0;
            set
            {
                if (PackageRule != null)
                {
                    PackageRule.CISVERIFY_WEIGHT = value ? 1 : 0;
                    OnPropertyChanged(nameof(IslblIsVerifyWeight));
                    OnPropertyChanged(nameof(PackageRule)); // 通知模型更新
                    mainPage.lblIsVerifyWeight.Content = PackageRule.CISVERIFY_WEIGHT == 0 ? "否" : "是";
                }
            }
        }
        //多少每外包
        private string _inputQtyOut;
        public string InputQtyOut
        {
            get => _inputQtyOut;
            set
            {
                int numbers = 0;
                if (int.TryParse(value,out numbers))
                {
                    PackageRule.CQTY_OUT = numbers;
                    //MessageBox.Show(PackageRule.CQTY_OUT.ToString());
                    _inputQtyOut = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(PackageRule)); // 通知模型更新
                }
                else
                {
                    _inputQtyOut = value;
                    OnPropertyChanged();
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
            //serverIP = @"http://localhost:6683";//本地环境
            this.mainPage.txt_barcode.Focus();
        }
        protected override void Refresh(object CommandParameter)
        {
            SCAN_TXT = "";
            this.mainPage.txt_barcode.Text = "";
            PackageInfo = new VM_PACKAGE();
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
                        VM_PACKAGE en = AttrDatas.Where(a => a.CBARCODE == newBarcode).First();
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
                    _scanInPkgDto.FirstPkgInfo = attrDatas[attrDatas.Count - 1];
                    _scanInPkgDto.PkgRuleInfo = PackageRule;//更新包装规则，再请求下一条数据
                }
                else
                {
                    // 第一个内包，重新初始化，获取首包
                    _scanInPkgDto = new ScanInPkgDto();
                }

                _scanInPkgDto.Barcode = newBarcode;

                var rst = PostData(PluginConsts.PluginName, Services.ScanInPkgBarcode, _scanInPkgDto);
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



                    _scanInPkgDto = rst.GetData<ScanInPkgDto>();

                    this.AttrDatas.Insert(0, _scanInPkgDto.ThisPkgInfo);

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
                        PackageRule = _scanInPkgDto.PkgRuleInfo;
                        ShowPkgRule();
                    }

                    if (AttrDatas.Count >= PackageRule.CQTY_OUT)
                    {
                        //自动关箱打印
                        ClosePrint(null);
                    }
                }
                this.mainPage.txt_barcode.Text = "";
            }
        }
       

        
     
        public string Error => null;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private void ShowPkgRule()
        {
            PackageRule = _scanInPkgDto.PkgRuleInfo; // 更新 PackageRule

            mainPage.lblQtyOut.Text = _scanInPkgDto.PkgRuleInfo.CQTY_OUT.ToString();
            mainPage.lblMuxItem.Content = _scanInPkgDto.PkgRuleInfo.CIS_MULTI_ITEM == "N" ? "否" : "是";
            mainPage.lblMuxLot.Content = _scanInPkgDto.PkgRuleInfo.CIS_MULTI_ORDER == "N" ? "否" : "是";
            mainPage.lblMuxLotNo.Content = _scanInPkgDto.PkgRuleInfo.CIS_MULTI_LOT == "N" ? "否" : "是";
            mainPage.lblMuxCycle.Content = _scanInPkgDto.PkgRuleInfo.CIS_MULTI_CYCLE == "N" ? "否" : "是";
            mainPage.lblIsVerifyWeight.Content = _scanInPkgDto.PkgRuleInfo.CISVERIFY_WEIGHT == 1 ? "是" : "否";

            //勾选初始化状态
            mainPage.lblMuxLotNoC.IsChecked= _scanInPkgDto.PkgRuleInfo.CIS_MULTI_LOT == "N" ? false : true;
            mainPage.lblMuxItemC.IsChecked = _scanInPkgDto.PkgRuleInfo.CIS_MULTI_ITEM == "N" ? false : true;
            mainPage.lblMuxLotC.IsChecked= _scanInPkgDto.PkgRuleInfo.CIS_MULTI_ORDER == "N" ? false : true;
            mainPage.lblMuxCycleC.IsChecked = _scanInPkgDto.PkgRuleInfo.CIS_MULTI_CYCLE == "N" ? false : true;
            mainPage.lblIsVerifyWeightC.IsChecked = _scanInPkgDto.PkgRuleInfo.CISVERIFY_WEIGHT == 1 ? true : false;



            if (_scanInPkgDto.PkgRuleInfo.CISVERIFY_WEIGHT == 1)
            {
                mainPage.lblPkgWeight.Content = _scanInPkgDto.PkgRuleInfo.CPKG_WEIGHT.ToString();
                if (_scanInPkgDto.PkgRuleInfo.CDEVIATION > 0)
                {
                    mainPage.lblPkgWeight.Content = $"{_scanInPkgDto.PkgRuleInfo.CPKG_WEIGHT.ToString()}(±{_scanInPkgDto.PkgRuleInfo.CDEVIATION})";
                }
            }
            else
            {
                mainPage.lblPkgWeight.Content = "/";
            }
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

            //弹框输入重量
            string Weight = "0";
            if (PackageRule?.CISVERIFY_WEIGHT==1)
            {
                var window = new SelectWeightWindow(mainPage.txt_barcode.Text, null, plugin.Framework, OpenWindowCategory.Update, null);
                if (window.ShowDialog() == true)
                {
                    Weight = window.VM.Weight;
                }
                else
                {
                    return;
                }
                string VerifyWeight = mainPage.lblIsVerifyWeight.Content.ToString();//是否校验中
                string Weight_BZ = mainPage.lblPkgWeight.Content.ToString();//标准重量
                decimal CDEVIATION = _scanInPkgDto.PkgRuleInfo.CDEVIATION;//误差

                if (VerifyWeight == "是" && Weight_BZ != "/")//校验重量
                {
                    if (Convert.ToDecimal(Weight_BZ) - Convert.ToDecimal(Weight) > CDEVIATION || Convert.ToDecimal(Weight_BZ) - Convert.ToDecimal(Weight) < CDEVIATION)
                    {
                        MessageBoxUtil.ShowMessage("重量不合格,请重试");
                        return;
                    }
                }
            }
            

            PkgInfo396 pkg = new PkgInfo396();
            pkg.PkgRuleInfo = PackageRule;
            pkg.PkgType = 2;
            pkg.InPkgList = attrDatas.ToList();
            pkg.OpUser = CurUser.UserName;
            pkg.CWEIGHT = Convert.ToDecimal(Weight);
            pkg.FirstPkgInfo = _scanInPkgDto.FirstPkgInfo;//首包数据
            pkg.CROHS = (bool)mainPage.chkRohs.IsChecked ? 1 : 0;

            var result = plugin.Framework.PostData(PluginConsts.PluginName, Services.SaveScanInPkgBarcode, pkg);
            if (!MessageBoxUtil.ShowResponseResult(result))
            {
                return;
            }
            List<TemplateTagDto> tagList = result.GetData<List<TemplateTagDto>>();
            PrintPkgLabel(tagList);
        }
        
        private void PrintPkgLabel(List<TemplateTagDto> tagList)
        {

            //开始打印
            BarTender.Application btApp;
            BarTender.Format bFormat;

			DownloadAllTemplate(tagList);

			btApp = new BarTender.Application();

            string templatePath = "";
            foreach (var tag in tagList)//循环打印
            {
				templatePath = GetTemplate(tag.TempatePath);
				//btApp = new BarTender.Application();
				bFormat = btApp.Formats.Open(templatePath, false, "");


                bFormat.Printer = PRINT_NAME;
                bFormat.IdenticalCopiesOfLabel = 1;// 打印份数

                // 导入测点到模板
                foreach (var item in tag.TagList)
                {
                    try
                    {
                        var tt = bFormat.GetNamedSubStringValue(item.Key);
                    }
                    catch (Exception ex)
                    {
                        continue;
                    }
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

		private string GetTemplate(string path)
		{
			//下载模板
			string url = path;
			int lastIndex = url.LastIndexOf('/');

			string filePath = AppDomain.CurrentDomain.BaseDirectory + @"Template\Print\" + url.Substring(lastIndex + 1);


			return filePath;
		}

		private void DownloadAllTemplate(List<TemplateTagDto> tagList)
		{

			var list = tagList.GroupBy(p => p.TempatePath).ToList();
			//下载模板
			string url = "";
			int lastIndex = 0;
			string filePath = "";

			foreach (var item in list)
			{
				url = item.Key.ToString();
				lastIndex = url.LastIndexOf('/');

				filePath = AppDomain.CurrentDomain.BaseDirectory + @"Template\Print\" + url.Substring(lastIndex + 1);

				if (File.Exists(filePath))
				{
					File.Delete(filePath);
				}

				// 下载文件
				using (WebClient client = new WebClient())
				{
					client.DownloadFile(serverIP + url, filePath);
				}
			}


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
