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
using DevExpress.XtraPrinting;
using System.Globalization;
using System.ComponentModel;
using System.Collections.Specialized;
using DevExpress.Xpf.Grid;
using System.Text.RegularExpressions;

namespace CI.Client.Plugins.UD.JY.FP.Package.OffPackage
{
    public class InventoryPackLotModelNew : PageViewModelBase
    {
        string itemId = "";
        string LotNO = "";
        string serverIP = "";

        string N_PackUrl = "";
        string W_PackUrl = "";

        public static IDBContext DB = new DBContext();

        //string serverIP = @"http://localhost:6008";//本地环境
        // string serverIP = @"http://218.95.67.64:6682";//中络环境

        InventoryPackLotNew mainPage;

        CommonPkgInitDto _pkgInitDto = new CommonPkgInitDto();
        public InventoryPackLotModelNew(IPagePlugin plugin) : base(plugin)
        {
            IsShowRight = true;
            ToolbarRightShowHide = GetResource("CN_GL_HIDE").ToString();
            this.mainPage = plugin as InventoryPackLotNew;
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


        private ObservableCollection<TemplateTagDto> attrDatas;
        public ObservableCollection<TemplateTagDto> AttrDatas
        {
            get
            {
                if (attrDatas == null)
                {
                    attrDatas = new ObservableCollection<TemplateTagDto>();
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


        private ObservableCollection<KeyValueDto> attrDatas2;
        public ObservableCollection<KeyValueDto> AttrDatas2
        {
            get
            {
                if (attrDatas2 == null)
                {
                    attrDatas2 = new ObservableCollection<KeyValueDto>();
                   
                }
                return attrDatas2;
            }
            set
            {
                if (attrDatas2 != value)
                {
                    attrDatas2 = value;
                    OnPropertyChanged(nameof(AttrDatas2));
                }
            }
        }
        
        
        private TemplateTagDto packageInfo;
        public TemplateTagDto PackageInfo
        {
            get
            {
                if (packageInfo == null)
                {
                    packageInfo = new TemplateTagDto();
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

		//打印标签的类型
		string _PKG_PRINT_TYPE = "";

		public string PKG_PRINT_TYPE
		{
			get
			{
				return _PKG_PRINT_TYPE;
			}
			set
			{
				_PKG_PRINT_TYPE = value;
				OnPropertyChanged("PKG_PRINT_TYPE");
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

        //产品编号
        string _Item_NO = "";

        public string Item_No
        {
            get
            {
                return _Item_NO;
            }
            set
            {
                _Item_NO = value;
                OnPropertyChanged("Item_No");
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
            if (string.IsNullOrEmpty(mainPage.txtItemNo.Text))
            {
                MessageBoxHelper.ShowMessage("产品编号不能为空");
                return;
            }

            // 1. 先查询接口，判断是否多客户
            string api = $"api/Package/Common/GetCommonPkgInitInfoByItemNo?itemNo={mainPage.txtItemNo.Text}";
            string apiUrl = $"{serverIP}/{api}";
            //string apiUrl = $"http://localhost:6683/{api}";
            var result = HttpWebRequestHelper.Get<ResponseMessage<CommonPkgInitDto>>(apiUrl);

            if (!result.data.Success)
            {
                MessageBoxHelper.ShowMessage(result.data.Content);
                return;
            }

            // 2. 判断多个客户 → 打开弹窗前立即提示
            var allCustCodes = result.data.Datas.BaseInfoList
                .Select(x => x.CUST_CODE)
                .Distinct()
                .ToList();

            if (allCustCodes.Count > 1)
            {
                MessageBoxHelper.ShowMessage("多个客户编号使用该产品型号，请注意选择对应的数据列！");
            }

            // 3. 再打开选择弹窗
            var window = new SelectCustomerPOWindow(mainPage.txtItemNo.Text, null, plugin.Framework, OpenWindowCategory.Update, null);
            if (window.ShowDialog() == true)
            {
                //基础信息赋值
                Item_No = window.VM.SelectData.ITEM_NO;//产品编号

                mainPage.lblFullItem.Content = Item_No;
                mainPage.lblCustomerCode.Content = window.VM.SelectData.CUST_CODE;//客户编码
                mainPage.lblPoNumber.Content = window.VM.SelectData.PO_NUMBER;//客户订单
                mainPage.lblCustItemNo.Content = window.VM.SelectData.CUSTOMER_MATL_DESC;//客户料号
                string jixing = window.VM.SelectData.ORDER_MEMO;
                string cjx = "";
                if (jixing.Contains("机型"))
                {
                    // 使用正则表达式精确匹配模式
                    string pattern = @"机型：([^\s]+)";
                    System.Text.RegularExpressions.Match match = Regex.Match(jixing, pattern);

                    if (match.Success)
                    {
                        string model = match.Groups[1].Value;
                        cjx = model;
                    }
                }
                _pkgInitDto = result.data.Datas;
                List<KeyValueDto> InputTagList = new List<KeyValueDto>();
                foreach (var item in _pkgInitDto.InputTagList)
                {
                    if (item.Name == "标签_客户料号")
                    {
                        item.Value = mainPage.lblCustItemNo.Content.ToString();
                    }
                    if (item.Name == "客户订单号")
                    {
                        item.Value = mainPage.lblPoNumber.Content.ToString();
                    }
                    if (item.Name == "机型")
                    {
                        item.Value = cjx;
                    }
                }

                // 👇 你要的这三段代码 100% 保留，原样不动！
                // 绑定要手工输入数据的标签
                AttrDatas2 = new ObservableCollection<KeyValueDto>(_pkgInitDto.InputTagList);

                ShowPkgRule();
                BackgroundColor = ColorCllection[0];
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

		public List<TBL_SYS_DICTIONARY> PrintTypeList
		{
			get
			{
				List<TBL_SYS_DICTIONARY> list = new List<TBL_SYS_DICTIONARY>();
                //list.Add(new TBL_SYS_DICTIONARY
                //{
                //    CDIC_CODE = "",
                //    CDIC_NAME = "请选择"
                //});

				list.Add(new TBL_SYS_DICTIONARY
				{
					CDIC_CODE = "All",
					CDIC_NAME = "内外包"
				});
				list.Add(new TBL_SYS_DICTIONARY
				{
					CDIC_CODE = "OnlyInner",
					CDIC_NAME = "只打内包"
				});
				return list;
			}
			set
			{
				OnPropertyChanged("PrintTypeList");
			}
		}

		protected override void Loaded(object CommandParameter)
        {
            if (IsLoad) return;
            IsLoad = true;
            ScanDatas.Clear();
            AttrDatas2.Clear();
            this.mainPage.txt_barcode.Focus();
            base.PageSize = 20;
            
            serverIP =plugin.Framework.Context.ServiceAddress;
             //serverIP = @"http://localhost:6008";
            
        }
        protected override void Refresh(object CommandParameter)
        {
            //SCAN_TXT = "";
            //itemId = "";
            //this.mainPage.txt_barcode.Text = "";
            //PackageInfo = new TemplateTagDto();
            ////ScanDatas.Clear();
            //AttrDatas2.Clear();
            //mainPage.AttrGrid.ItemsSource = null;
            //HideControls();//隐藏控件
            //this.mainPage.txt_barcode.Focus();
            //清空界面
            ClearTxt();


            _pkgInitDto.PkgRuleInfo = new TBL_SFC_PACKAGE_RULE();
            AttrDatas2.Clear();

            mainPage.txtPkgQty.Text = "0";
        }
        private ICommand commandEnterDown;
        public ICommand CommandEnterDown
        {
            get { return commandEnterDown ?? (commandEnterDown = new RelayCommand<object>(EnterDown, (object CommandParameter) => true)); }
        }

        public void EnterDown(object CommandParameter)
        {
            string lotNo = this.mainPage.txt_barcode.Text.ToString().Trim();
            LotNO = lotNo;//扫描的工单
            if (CommandParameter != null && CommandParameter.ToString() == "ENTER" && lotNo != "")
            {
                PackageInfo = new  TemplateTagDto();
                AttrDatas = new ObservableCollection<TemplateTagDto>();//清空内箱条码列表
                HideControls();//隐藏控件

                string api = $"api/Package/Common/GetCommonPkgInitInfoByOrderNo?orderNo={LotNO}";
                string apiUrl = $"{serverIP}/{api}";

                var result = HttpWebRequestHelper.Get<ResponseMessage<CommonPkgInitDto>>(apiUrl);

                if (!result.data.Success)
                {
                    //Refresh(null);
                    BackgroundColor = ColorCllection[1];
                    MessageBoxHelper.ShowMessage(result.data.Content);
                    return;
                }


                _pkgInitDto = result.data.Datas;

                // 绑定要手工输入数据的标签
                AttrDatas = new ObservableCollection<TemplateTagDto>(_pkgInitDto.InPkgTagList);

                AttrDatas2 = new ObservableCollection<KeyValueDto>(_pkgInitDto.InputTagList);

                // 显示包装规则和基本信息
                ShowPkgRule();
                BackgroundColor = ColorCllection[0];
            }
        }


        private ICommand cellEditEndedCommand;
        public ICommand CellEditEndedCommand
        {
            get
            {
                return cellEditEndedCommand ?? (cellEditEndedCommand = new RelayCommand<CellValueChangedEventArgs>(
                    args => HandleEnterDown(args),
                    args => true // 总是可执行
                ));
            }
        }
        /// <summary>
        /// 更改周期自动生成填入周期日期
        /// </summary>
        /// <param name="args"></param>
        private void HandleEnterDown(CellValueChangedEventArgs args)
        {
            if (args.Column.FieldName == "Value" && args.Row is KeyValueDto item)
            {
                // 处理"周期"字段变更
                if (item.Key == "CCYCLE" && item.Value?.Length == 4)
                {
                    CheckAndUpdateCycleDate();
                }
                //处理修改的LOT/DC自动计算保质期
                if (item.Name.Contains("LOT/DC") || item.Key == "CCYCLE_DATE")
                {
                    AutoCalcBaoZhiQiByLotDC();
                }
                //处理修改的客户型号
                if (item.Key== "CCUSTOMER_MODEL")
                {
                    _pkgInitDto.BaseInfoList[0].CUSTOMER_PART_DESC = item.Value;
                }

            }              
        }
        // 检查并更新周期日期的方法
        private void CheckAndUpdateCycleDate()
        {
            if (AttrDatas2 == null) return;

            // 查找包含"周期"的项
            var cycleItem = AttrDatas2.FirstOrDefault(x => x.Key== "CCYCLE");
            if (cycleItem != null && cycleItem.Value.Length == 4)
            {
                // 尝试解析为年份和周数
                if (int.TryParse(cycleItem.Value.Substring(0, 2), out var yearPart) &&
                    int.TryParse(cycleItem.Value.Substring(2, 2), out var weekNumber))
                {
                    int year = 2000 + yearPart;
                    var date = FirstDateOfWeekISO(year, weekNumber);

                    // 查找"L/N(周期的日期)"项并更新值
                    var dateItem = AttrDatas2.FirstOrDefault(x => x.Key== "CCYCLE_DATE");
                    //查找保质期，有保质期根据海康的要求更新值
                    var baozhi = AttrDatas2.FirstOrDefault(x => x.Key == "CBAOZHIQI");
                    if (dateItem != null)
                    {
                        dateItem.Value = date.ToString("yyyy-MM-dd");
                        OnPropertyChanged("AttrDatas2"); // 通知UI更新
                    }
                    //海康需要算保质期
                    if (baozhi!=null)
                    {
                        var thursday = date.AddDays(3);
                        var types= AttrDatas2.FirstOrDefault(x => x.Key == "CFULL_ITEM");
                        if (types !=null)
                        {
                            string fourthCharAsString = types.Value.Length >= 4 ? types.Value.Substring(3, 1) : "";
                            if (fourthCharAsString!="F")
                            {
                                baozhi.Value = thursday.AddMonths(6).ToString("yyyy.MM.dd");
                            }
                            else
                            {
                                baozhi.Value = thursday.AddYears(1).ToString("yyyy.MM.dd");
                            }
                            OnPropertyChanged("AttrDatas2"); // 通知UI更新
                        }                        
                    }
                }
                else
                {
                    MessageBoxHelper.ShowMessage("输入的周期有误，请输入四位正整数！");
                }
            }
        }
        private void ShowPkgRule()
        {
            //mainPage.lblCustomerCode.Content = _pkgInitDto.BaseInfoList[0].CUST_CODE;

            //基本信息
            mainPage.lblFullItem.Content = _pkgInitDto.BaseInfoList[0].ITEM_NO;//产品型号
            mainPage.lblCustomerCode.Content = _pkgInitDto.BaseInfoList[0].CUST_CODE;//客户代码
            mainPage.lblPoNumber.Content = _pkgInitDto.BaseInfoList[0].PO_NUMBER;//客户订单
            mainPage.lblCustItemNo.Content = _pkgInitDto.BaseInfoList[0].CUSTOMER_MATL_DESC;//客户型号
            mainPage.lblBalance.Content = _pkgInitDto.BalanceQty;//结存


			// mainPage.lblQtyIn.Content = _pkgInitDto.PkgRuleInfo.CQTY_IN.ToString();
			// mainPage.lblQtyOut.Content = _pkgInitDto.PkgRuleInfo.CQTY_OUT.ToString();

			mainPage.txtQtyIn.Text = _pkgInitDto.PkgRuleInfo.CQTY_IN.ToString();
			mainPage.txtQtyOut.Text = _pkgInitDto.PkgRuleInfo.CQTY_OUT.ToString();


			mainPage.lblMuxItem.Content = _pkgInitDto.PkgRuleInfo.CIS_MULTI_ITEM == "N" ? "否" : "是";
            mainPage.lblMuxLot.Content = _pkgInitDto.PkgRuleInfo.CIS_MULTI_ORDER == "N" ? "否" : "是";
            mainPage.lblMuxLotNo.Content = _pkgInitDto.PkgRuleInfo.CIS_MULTI_LOT == "N" ? "否" : "是";
            mainPage.lblMuxCycle.Content = _pkgInitDto.PkgRuleInfo.CIS_MULTI_CYCLE == "N" ? "否" : "是";
            mainPage.lblIsVerifyWeight.Content = _pkgInitDto.PkgRuleInfo.CISVERIFY_WEIGHT == 1 ? "是" : "否";

            mainPage.lblBalance.Content = _pkgInitDto.BalanceQty.ToString();
            mainPage.txtPkgQty.Text = _pkgInitDto.BalanceQty.ToString();

            if (_pkgInitDto.PkgRuleInfo.CISVERIFY_WEIGHT == 1)
            {
                mainPage.lblPkgWeight.Content = _pkgInitDto.PkgRuleInfo.CPKG_WEIGHT.ToString();
                if (_pkgInitDto.PkgRuleInfo.CDEVIATION > 0)
                {
                    mainPage.lblPkgWeight.Content = $"{_pkgInitDto.PkgRuleInfo.CPKG_WEIGHT.ToString()}(±{_pkgInitDto.PkgRuleInfo.CDEVIATION})";
                }
            }
            else
            {
                mainPage.lblPkgWeight.Content = "/";
            }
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
            //非空判断
            if (string.IsNullOrEmpty(mainPage.txt_barcode.Text) && string.IsNullOrEmpty(mainPage.txtItemNo.Text))
            {
                MessageBoxHelper.ShowMessage("请扫描工单或录入产品型号!");
                return;
            }

            if (string.IsNullOrEmpty(mainPage.txtPkgQty.Text))
            {
                MessageBoxHelper.ShowMessage("请输入包装pcs数!");
                return;
            }

			if (string.IsNullOrEmpty(PKG_PRINT_TYPE))
			{
				MessageBoxHelper.ShowMessage("请选择要打印的标签!");
				return;
			}

			if (!StringHelper.IsPositiveInt(mainPage.txtPkgQty.Text.Trim()))
            {
                MessageBoxHelper.ShowMessage("包装pcs数必须为大于0的整数!");
                return;
            }

			if (string.IsNullOrEmpty(mainPage.txtQtyIn.Text))
			{
				MessageBoxHelper.ShowMessage("请输入内包数量!");
				return;
			}

			if (!StringHelper.IsPositiveInt(mainPage.txtQtyIn.Text.Trim()))
			{
				MessageBoxHelper.ShowMessage("内包数必须为大于0的整数!");
				return;
			}

			if (string.IsNullOrEmpty(mainPage.txtQtyOut.Text))
			{
				MessageBoxHelper.ShowMessage("请输入外包数量!");
				return;
			}

			if (!StringHelper.IsPositiveInt(mainPage.txtQtyOut.Text.Trim()))
			{
				MessageBoxHelper.ShowMessage("外包数必须为大于0的整数!");
				return;
			}

            if (mainPage.lblIsVerifyWeight.Content.ToString() == "是")
            {
                if (string.IsNullOrEmpty(mainPage.txtEndBoxWeight.Text))
                {
                    MessageBoxHelper.ShowMessage("必须输入尾数箱重量!");
                    return;
                }

                if (!StringHelper.IsPositiveDouble(mainPage.txtQtyOut.Text.Trim()))
                {
                    MessageBoxHelper.ShowMessage("尾数箱重量必须为数值型!");
                    return;
                }
            }

            foreach (var item in attrDatas2)
            {
                if ((_pkgInitDto.InPkgTagList[0].TemplateNo.Contains("通用")&&item.Key.Equals("CCUSTOMER_ITEM_NO")) || item.Key.Equals("HFJ_SEQ"))
                {
                    continue;
                }
                if (item.Key.Equals("CPN") || item.Name.Equals("UL认证型号"))
                {
                    continue;
                }
                if (string.IsNullOrEmpty(item.Value))
                {
                    if (item.Name.Contains("尾数箱"))
                    {
                        continue;
                    }
                    if (item.Name.Contains("ROHS"))
                    {
                        continue;
                    }
                    MessageBoxHelper.ShowMessage($"标签：{item.Name}不能为空");
                    return;
                }
              

            }
            
			

			_pkgInitDto.OpUser = CurUser.UserName;
            _pkgInitDto.PkgQty = int.Parse(mainPage.txtPkgQty.Text.Trim());
            // _pkgInitDto.InPkgTagList = attrDatas.ToList();
            _pkgInitDto.InputTagList = attrDatas2.ToList();

            _pkgInitDto.ItemNo = _pkgInitDto.BaseInfoList[0].ITEM_NO;
            _pkgInitDto.ItemVersion = _pkgInitDto.BaseInfoList[0].ITEM_VERSION;
            _pkgInitDto.OrderNo= _pkgInitDto.BaseInfoList[0].WORK_ORDER_NUMBER;

            _pkgInitDto.OrderInfo = new SALES_ORDER_INFO();

            _pkgInitDto.OrderInfo.WORK_ORDER_NUMBER = _pkgInitDto.OrderNo;
            _pkgInitDto.OrderInfo.CUST_CODE = _pkgInitDto.BaseInfoList[0].CUST_CODE;
            _pkgInitDto.OrderInfo.CUSTOMER_MATL_DESC= _pkgInitDto.BaseInfoList[0].CUSTOMER_MATL_DESC;
            _pkgInitDto.OrderInfo.CUSTOMER_PART_DESC = _pkgInitDto.BaseInfoList[0].CUSTOMER_PART_DESC;
            _pkgInitDto.OrderInfo.SALES_ORDER= _pkgInitDto.BaseInfoList[0].SALES_ORDER;
            _pkgInitDto.OrderInfo.ITEM_NO = _pkgInitDto.BaseInfoList[0].ITEM_NO;
            _pkgInitDto.OrderInfo.ITEM_VERSION= _pkgInitDto.BaseInfoList[0].ITEM_VERSION;
            _pkgInitDto.OrderInfo.PO_NUMBER= _pkgInitDto.BaseInfoList[0].PO_NUMBER;
            _pkgInitDto.OrderInfo.PN = _pkgInitDto.BaseInfoList[0].PN;
            _pkgInitDto.OrderInfo.ORDER_MEMO = _pkgInitDto.BaseInfoList[0].ORDER_MEMO;
            _pkgInitDto.OrderInfo.REFERENCE_NUMBER= _pkgInitDto.BaseInfoList[0].REFERENCE_NUMBER;

            _pkgInitDto.PkgRuleInfo.CQTY_IN = int.Parse(mainPage.txtQtyIn.Text.Trim());
			_pkgInitDto.PkgRuleInfo.CQTY_OUT = int.Parse(mainPage.txtQtyOut.Text.Trim());
            _pkgInitDto.CEND_BOX_WEIGHT = double.Parse(mainPage.txtEndBoxWeight.Text.Trim());

            // 要打印的标签
            _pkgInitDto.PrintPkgType = PKG_PRINT_TYPE;

			//_pkgInitDto.Rohs = mainPage.chkRohs.IsChecked;
			if (mainPage.chkRohs.IsChecked == true)
            {
                _pkgInitDto.Rohs = 1;
            }
            else
            {
                _pkgInitDto.Rohs = 0;
            }


            string api = $"api/Package/Package/SaveCommonPackage";
           // string apiUrl = $"http://localhost:6683/{api}";
            string apiUrl = $"http://192.168.64.84:6682/{api}";

            string data = JSONHelper.SerializeJSON<CommonPkgInitDto>(_pkgInitDto);
            var result = HttpWebRequestHelper.Post<ResponseMessage<List<TemplateTagDto>>>(apiUrl, data);

            if (!result.data.Success)
            {
                BackgroundColor = ColorCllection[1];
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

            //DownloadAllTemplate(tagList);暂时注释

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
            ClearTxt();


            _pkgInitDto.PkgRuleInfo = new TBL_SFC_PACKAGE_RULE();
            AttrDatas2.Clear();

            mainPage.txtPkgQty.Text = "0";
        }

        /// <summary>
        /// 清空
        /// </summary>
        private void ClearTxt()
        {
            mainPage.txt_barcode.Text = "";
            mainPage.txtItemNo.Text = "";
            mainPage.lblFullItem.Content = "";
            mainPage.lblCustomerCode.Content = "";
            mainPage.lblBalance.Content = "";
            mainPage.txtPkgQty.Text = "";
            mainPage.txtQtyIn.Text = "";
            mainPage.txtQtyOut.Text = "";
            mainPage.lblMuxItem.Content = "";
            mainPage.lblMuxLot.Content = "";
            mainPage.lblMuxLotNo.Content = "";
            mainPage.lblMuxCycle.Content = "";
            mainPage.lblPoNumber.Content = "";
            mainPage.lblCustItemNo.Content = "";
            mainPage.lblPcsPerSet.Content = "";
            mainPage.lblIsVerifyWeight.Content = "";
            mainPage.lblPkgWeight.Content = "";
            mainPage.txtEndBoxWeight.Text = "0";

            PKG_PRINT_TYPE = "All";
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
            //Dictionary<string, string> dicParam = new Dictionary<string, string>();

            //List<Variable> Variable_list2 = JsonConvert.DeserializeObject<List<Variable>>(GetSFC_PACKAGE_RULE(RuleId, mainPage.txt_barcode.Text, mainPage.txtCycle.Text,qty));

            //if (Variable_list2 != null)
            //{
            //    foreach (var item in Variable_list2)
            //    {
            //        dicParam.Add(item.CKEY,item.CVALUE);
            //    }
            //}

            ////dicParam.Add("CCUSTOMER_MATERIAL", mainPage.CCUSTOMER_MATERIAL.Text.Trim());//客户料号
            ////dicParam.Add("CCYCLE", mainPage.txtCycle.Text);//周期

            //Auto_Rule_Model wwmodel = new Auto_Rule_Model();
            //wwmodel.ruleID = RuleId;
            //wwmodel.qty = 1;
            //wwmodel.dicParam = dicParam;

            //string PostCation1 = JsonConvert.SerializeObject(wwmodel);

            //string url1 = string.Format(@"/api/bd/RuleGenerator/GetCodeByRuleID");//获取流水号外箱
            //string rst1 = Program.POSTRequest(serverIP + url1, PostCation1);

            //JObject jo1 = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rst1));

            //string RuleCode = Convert.ToString(jo1["data"]["Datas"][0]);

            //return RuleCode;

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
        /// <summary>
        /// 按照ISO标准，某年第1周必须包含该年的第一个星期四，
        /// 根据年份和周数计算该周第一天的日期（星期一）【小米要求】
        /// </summary>
        /// <param name="year">年</param>
        /// <param name="weekNumber">周</param>
        /// <returns></returns>
        public static DateTime FirstDateOfWeekISO(int year, int weekNumber)
        {
            DateTime jan1 = new DateTime(year, 1, 1);
            DayOfWeek jan1DayOfWeek = jan1.DayOfWeek;

            // 计算该年的第一个星期四
            DateTime firstThursday = jan1.AddDays((DayOfWeek.Thursday - jan1DayOfWeek + 7) % 7);

            // 第1周的星期一是第一个星期四的前3天
            DateTime firstMonday = firstThursday.AddDays(-3);

            // 计算目标周的星期一
            return firstMonday.AddDays((weekNumber - 1) * 7);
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


        /// <summary>
        /// 输入6位LOT/DC（yyMMdd）后，自动按规则生成保质期（yyMMdd）
        /// 规则：型号第4位为I → +1年-1天；其他 → +6个月-1天
        /// </summary>
        private void AutoCalcBaoZhiQiByLotDC()
        {
            try
            {
                // 1. 找到LOT/DC和本型号字段
                var lotItem = AttrDatas2.FirstOrDefault(x => x.Name.Contains("LOT/DC") || x.Key == "CCYCLE_DATE");
                var fullItem = AttrDatas2.FirstOrDefault(x => x.Key == "CFULL_ITEM");
                var baozhiItem = AttrDatas2.FirstOrDefault(x => x.Key == "CBAOZHIQI");

                if (lotItem == null || baozhiItem == null || string.IsNullOrEmpty(lotItem.Value))
                    return;

                // 2. 解析6位LOT/DC为日期
                string lotValue = lotItem.Value.Trim();
                if (lotValue.Length != 6 || !DateTime.TryParseExact(lotValue, "yyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime lotDate))
                    return;

                // 3. 根据型号第4位判断保质期规则
                DateTime expiryDate;
                if (fullItem != null && fullItem.Value?.Length >= 4 && fullItem.Value[3] == 'I')
                {
                    // 第4位为I → +1年-1天
                    expiryDate = lotDate.AddYears(1).AddDays(-1);
                }
                else
                {
                    // 其他情况 → +6个月-1天
                    expiryDate = lotDate.AddMonths(6).AddDays(-1);
                }

                // 4. 按yyMMdd格式赋值
                baozhiItem.Value = expiryDate.ToString("yyMMdd");
                OnPropertyChanged(nameof(AttrDatas2));
            }
            catch
            {
                // 解析失败不抛出异常，不影响主流程
            }
        }


    }
}
