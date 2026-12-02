using CI.Base.MVVM;
using CI.Client.Common.Model;
using CI.Client.Controls;
using CI.Client.Infrastructure;
using CI.Client.Infrastructure.MVVM;
using CI.Client.Plugins.UD.JY.FP.Package.Model;
using CI.Common;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing.Printing;
using System.Linq;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Input;
using static CI.Client.Plugins.UD.JY.FP.Package.OffPackage.InventoryPackLotModel;
using System.Net;
using CI.Client.WorkBench;
using System.Windows.Controls;
using CI.Controls.Extensions;
using DevExpress.XtraPrinting;
using System.IO;
using CI.Server.Plugins.PCB.Package.JYDZ.Dto;
using SqlSugar;

namespace CI.Client.Plugins.UD.JY.FP.Package.GetPackage
{
    public class IndexViewModel : PageViewModelBase
    {
        string serverIP = "";
        IndexPage mainPage;
        // private List<TBL_SFC_PACKAGE_TMP_INSTANCE> _tagInstanceList;
        public IndexViewModel(IPagePlugin plugin) : base(plugin)
        {
            // _tagInstanceList = new List<TBL_SFC_PACKAGE_TMP_INSTANCE>();
            IsShowRight = true;
            ToolbarRightShowHide = GetResource("CN_GL_HIDE").ToString();
            this.mainPage = plugin as IndexPage;
            ViewPage = mainPage;
            Framework = mainPage.Framework;
            Children = this;
        }


        //List<TBL_SFC_PACKAGE_Model> Model = null;




        private List<TBL_SFC_PACKAGE_Model> brokenList1;//= new ObservableCollection<TBL_TEMP_EQUIPMENT_DIA>();
        public List<TBL_SFC_PACKAGE_Model> BrokenList1
        {
            get
            {
                if (brokenList1 == null)
                {
                    brokenList1 = new List<TBL_SFC_PACKAGE_Model>();
                }
                return brokenList1;
            }
            set
            {
                if (brokenList1 != value)
                {
                    brokenList1 = value;
                    OnPropertyChanged("BrokenList1");
                }
            }
        }

        private ObservableCollection<TBL_SFC_PACKAGE_Model> datas;
        public ObservableCollection<TBL_SFC_PACKAGE_Model> Datas
        {
            get
            {
                if (datas == null)
                {
                    datas = new ObservableCollection<TBL_SFC_PACKAGE_Model>();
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

        //private bool _isselectedall = false;
        //public bool IsSelectedAll
        //{
        //    get
        //    {
        //        return _isselectedall;
        //    }
        //    set
        //    {
        //        _isselectedall = value;
        //        foreach (var model in brokenList1)
        //        {
        //            if (value == true)
        //                model.IsChecked = "Y";
        //            else
        //                model.IsChecked = "N";

        //        }
        //        OnPropertyChanged("IsSelectedAll");
        //    }
        //}


        private TBL_SFC_PACKAGE selectDataTmp;
        public TBL_SFC_PACKAGE SelectDataTmp
        {
            get
            {
                if (selectDataTmp == null)
                {
                    selectDataTmp = new TBL_SFC_PACKAGE();
                }
                return selectDataDtl;
            }
            set
            {
                if (selectDataTmp != value)
                {
                    selectDataTmp = value;
                    OnPropertyChanged("SelectDataTmp");
                }
            }
        }
        private ObservableCollection<TBL_SFC_PACKAGE> datasDtl;
        public ObservableCollection<TBL_SFC_PACKAGE> DatasDtl
        {
            get
            {
                if (datasDtl == null)
                {
                    datasDtl = new ObservableCollection<TBL_SFC_PACKAGE>();
                }
                return datasDtl;
            }
            set
            {
                if (datasDtl != value)
                {
                    datasDtl = value;
                    OnPropertyChanged("DatasDtl");
                }
            }
        }


        private TBL_SFC_PACKAGE selectDataDtl;
        public TBL_SFC_PACKAGE SelectDataDtl
        {
            get
            {
                if (selectDataDtl == null)
                {
                    selectDataDtl = new TBL_SFC_PACKAGE();
                }
                return selectDataDtl;
            }
            set
            {
                if (selectDataDtl != value)
                {
                    selectDataDtl = value;
                    OnPropertyChanged("SelectDataDtl");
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


        DateTime _START_DATE = DateTime.Now.AddDays(-1);
        public DateTime START_DATE
        {
            get
            {
                return _START_DATE;
            }
            set
            {
                _START_DATE = value;
                OnPropertyChanged("START_DATE");
            }
        }

        DateTime _END_DATE = DateTime.Now;
        public DateTime END_DATE
        {
            get
            {
                return _END_DATE;
            }
            set
            {
                _END_DATE = value;
                OnPropertyChanged("END_DATE");
            }
        }

        private bool allChecked = false;
        public bool AllChecked
        {
            get { return allChecked; }
            set
            {
                allChecked = value;
                SetChecked(value);
                OnPropertyChanged("AllChecked");
            }
        }

        private void SetChecked(bool isChecked)
        {
            foreach (var item in BrokenList1)
            {
                item.IsChecked = isChecked;

            }

            mainPage.gridBrokenList.ItemsSource = BrokenList1;

        }



        protected override void Loaded(object CommandParameter)
        {
            if (IsLoad) return;
            base.PageSize = 20;
            serverIP = plugin.Framework.Context.ServiceAddress;
            //获取数据源

            //ResponseResult rst11 = GetData(PluginConsts.PluginName, string.Format(Services.GetAllWare, "成"));
            //ObservableCollection<GetAllWare> list = rst11.GetObservableCollection<GetAllWare>();
            //Templelist = new List<ListType>();
            //foreach (GetAllWare item in list)
            //{
            //    Templelist.Add(new ListType { TYPE_NAME = $"{item.StockId}-{item.PosId}-{item.CPost} {item.Name}", TYPE_VALUE = $"{item.StockId}-{item.PosId}-{item.CPost}" });
            //}


            //var rst = GetData(PluginConsts.PluginName, string.Format(Services.GetBarcode_N, SearchContent));
            //if (!MessageBoxUtil.ShowResponseResult(rst))
            //{
            //    return;
            //}
            //Datas = rst.GetObservableCollection<TBL_SFC_PACKAGE>();




            IsLoad = true;
        }
        protected override void Export(object CommandParameter)
        {

        }


        public class TBL_SFC_PACKAGE_Model
        {
            public long CID { get; set; }
            public DateTime? CPACKING_TIME { get; set; }
            /// <summary>
            /// 内箱条码
            /// </summary>
            public string INNER_BOX { get; set; }
            /// <summary>
            /// 外箱条码
            /// </summary>
            public string OUTER_BOX { get; set; }
            public decimal CQTY { get; set; }

            public decimal? OUTER_QTY { get; set; }
            public string CITEM_NO { get; set; }
            public string CORDER_NO { get; set; }
            public string CCYCLE { get; set; }
            public string CBATCH_NUMBER { get; set; }
            public string CCUSTOMER_CODE { get; set; }

            public bool IsChecked { get; set; }

            //条码
            public string CCUSTOMER_MODEL { get; set; }
            public string CCUSTOMER_MATERIAL { get; set; }

            public string CREMARK { get; set; }
            /// <summary>
            /// 1：内包 2：外箱
            /// </summary>
            public int? CLEVEL { get; set; }



        }

        public class TBL_SFC_PACKAGE_Submit
        { 
          public long? CID { get; set; }
          public string CSTATUS { get; set; }
           public string ScrapUser { get; set; }//报废人
           public string ScrapDateTime { get; set; }//报废时间

        }
        //重置
        private ICommand clearQStrCommand;
        public ICommand ClearQStrCommand
        {
            get { return clearQStrCommand ?? (clearQStrCommand = new RelayCommand<object>(ClearQStr, (object CommandParameter) => true)); }
        }


        //补打内箱
        private ICommand print_NCommand;
        public ICommand Print_NCommand
        {
            get { return print_NCommand ?? (print_NCommand = new RelayCommand<object>(Print_N, (object CommandParameter) => true)); }
        }

        //补打外箱
        private ICommand print_WCommand;
        public ICommand Print_WCommand
        {
            get { return print_WCommand ?? (print_WCommand = new RelayCommand<object>(Print_W, (object CommandParameter) => true)); }
        }

        //报废
        private ICommand print_BFommand;
        public ICommand Print_BFommand
        {
            get { return print_BFommand ?? (print_BFommand = new RelayCommand<object>(Print_Scrap, (object CommandParameter) => true)); }
        }



        //string serverIP = @"http://localhost:6008";//本地环境
       //string serverIP = @"http://218.95.67.64:6682";//中络环境



        protected override void Query(object CommandParameter)
        {
            LoadData();
        }

        public void LoadData()
        {
            string rst = "";
            string orderNo = mainPage.txt_orderNO.Text;
            string moLot = "";
            string itemNo = mainPage.txt_ItemNO.Text;
            string outerBox = mainPage.txt_barcode_W.Text;
            string innerBox = mainPage.txt_barcode_N.Text;
            string START_DATE_S = START_DATE.ToString("yyyy-MM-dd") + " 0:00:00";
            string END_DATE_E = END_DATE.ToString("yyyy-MM-dd") + " 20:00:00";
            //END_DATE;
            //int pageIndex = PageIndex;
            //int pageSize = PageSize;

            try
            {
                string url = string.Format
               (@"/api/Package/Report/GetAllDatas_WPF?orderNo={0}&moLot={1}&itemNo={2}&outerBox={3}&innerBox={4}&startTime={5}&endTime={6}&pageIndex={7}&pageSize={8}",
               orderNo, moLot, itemNo, outerBox, innerBox, START_DATE_S, END_DATE_E, PageIndex, PageSize);

                rst = Program.GetRequest(serverIP + url);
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

            JObject jo = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rst));

            string json = jo["data"]["Datas"].ToString();

            TotalRows = Convert.ToInt32(jo["data"]["TotalRows"]);//总条数

            BrokenList1 = JsonConvert.DeserializeObject<List<TBL_SFC_PACKAGE_Model>>(json);

            mainPage.gridBrokenList.ItemsSource = BrokenList1;
            mainPage.gridBrokenList.RefreshData();


            //   mainPage.gridBoxList.ItemsSource = Model;
        }


       
        /// <summary>
        /// 重置
        /// </summary>
        /// <param name="CommandParameter"></param>
        protected virtual void ClearQStr(object CommandParameter)
        {
         mainPage.txt_orderNO.Text="";
         mainPage.txt_ItemNO.Text="";
         mainPage.txt_barcode_W.Text="";
         mainPage.txt_barcode_N.Text="";
        }

        string firstItemNo = "";
        string LotNO = "";
        string Barcode_W = "";



        bool isFlag = false;

        long CITEM_ID = 0;
        //string CPARAM_VALUE = "";
        //decimal CITEM_Weight = 0;//产品重量
        //decimal Nweight = 0;//隔板重量

        //string CLEN = "0";
        //string CWIDTH = "0";
        //string CHEIGHT = "0";

        //string CUSTOMER_CODE = "";
        //string CEND_CUSTOMER = "";
        ////string CCYLE = "";
        //string CITEM_SPEC = "";

        //string CCUSTOMER_MODEL = "";
        //string CCUSTOMER_MATERIAL = "";


        /// <summary>
        /// 内箱补打
        /// </summary>
        /// <param name="CommandParameter"></param>
        protected virtual void Print_N(object CommandParameter)
        {
            //保存需要补打的条码
            List<string> listBarcode = new List<string>();
            //打印校验 必须同一个料号
            foreach (var item in BrokenList1)
            {
                if (item.IsChecked)
                {
                    firstItemNo = item.CITEM_NO;//第一个勾选的料号
                    LotNO = item.CORDER_NO;
                }
            }


            foreach (var item in BrokenList1)
            {
                if (item.IsChecked)
                {
                    if (item.CITEM_NO != firstItemNo)
                    {
                        isFlag = true;
                    }
                    if (item.INNER_BOX != null && item.INNER_BOX != "")
                    {
                        listBarcode.Add(item.INNER_BOX);
                    }
                }
            }
            if (listBarcode.Count < 1)
            {
                MessageBoxUtil.ShowErrorMessage("所选择打印的数据没有内包条码！");
                return;
            }
            if (isFlag)
            {
                MessageBoxUtil.ShowErrorMessage("产品型号不一致");
                return;
            }
            else
            {
                PrintOuterOrInnerDTO dTO = new PrintOuterOrInnerDTO();
                dTO.barCode = listBarcode;
                dTO.printPkgType = "OnlyInner";//只打印内包
                //获取打印的模板字段和对应的打印数据
                var result = plugin.Framework.PostData(PluginConsts.PluginName, Services.GetOuterOrInnerPacketList_WPF, dTO);
                if (!MessageBoxUtil.ShowResponseResult(result))
                {
                    return;
                }
                List<TemplateTagDto> tagList = result.GetData<List<TemplateTagDto>>();

                //去除数量的小数位
                foreach (var tagDto in tagList)
                {
                    var cqtyTag = tagDto.TagList.FirstOrDefault(n => n.Key == "CQTY");

                    if (cqtyTag != null)
                    {
                        // 确保 Value 是 string 类型（如 "100.00"）
                        string stringValue = cqtyTag.Value as string;

                        if (!string.IsNullOrEmpty(stringValue))
                        {
                            // 解析字符串（支持 "100.00"、"100" 等格式）
                            if (decimal.TryParse(stringValue, out decimal decimalValue))
                            {
                                // 取整数部分（不四舍五入，直接截断）
                                cqtyTag.Value = ((int)decimalValue).ToString();
                            }
                            else
                            {
                                // 如果解析失败（如 "ABC"），可以设置默认值（如 0）
                                cqtyTag.Value = "";
                            }
                        }
                        else
                        {
                            // 如果 Value 是 null 或空字符串，设置默认值
                            cqtyTag.Value = "";
                        }
                    }
                }
                //打印
                Print(tagList);
            }
        }

        /// <summary>
        /// 外箱补打
        /// </summary>
        /// <param name="CommandParameter"></param>
        protected virtual void Print_W(object CommandParameter)
        {
            //保存需要补打的条码
            List<string> listBarcode = new List<string>();
            //打印校验 必须同一个料号
            foreach (var item in BrokenList1)
            {
                if (item.IsChecked)
                {
                    firstItemNo = item.CITEM_NO;//第一个勾选的料号
                    LotNO = item.CORDER_NO;
                    Barcode_W = item.OUTER_BOX;
                }
            }

            foreach (var item in BrokenList1)
            {
                if (item.IsChecked)
                {
                    if (item.CITEM_NO != firstItemNo)
                    {
                        isFlag = true;
                    }
                    if (item.OUTER_BOX != null&& item.OUTER_BOX != "")
                    {
                        listBarcode.Add(item.OUTER_BOX);
                    }
                    
                }
            }
            if (listBarcode.Count<1)
            {
                MessageBoxUtil.ShowErrorMessage("所选择打印的数据没有外箱条码！");
                return;
            }

            if (isFlag)
            {
                MessageBoxUtil.ShowErrorMessage("产品型号不一致");
                return;
            }
            else
            {
                PrintOuterOrInnerDTO dTO = new PrintOuterOrInnerDTO();
                dTO.barCode = listBarcode;
                dTO.printPkgType = "OnlyOutter";//只打印外箱
                //获取打印的模板字段和对应的打印数据
                var result = plugin.Framework.PostData(PluginConsts.PluginName, Services.GetOuterOrInnerPacketList_WPF, dTO);
                if (!MessageBoxUtil.ShowResponseResult(result))
                {
                    return;
                }
                List<TemplateTagDto> tagList = result.GetData<List<TemplateTagDto>>();

                //去除数量的小数位
                foreach (var tagDto in tagList)
                {
                    var cqtyTag = tagDto.TagList.FirstOrDefault(n => n.Key == "CQTY");

                    if (cqtyTag != null)
                    {
                        // 确保 Value 是 string 类型（如 "100.00"）
                        string stringValue = cqtyTag.Value as string;

                        if (!string.IsNullOrEmpty(stringValue))
                        {
                            // 解析字符串（支持 "100.00"、"100" 等格式）
                            if (decimal.TryParse(stringValue, out decimal decimalValue))
                            {
                                // 取整数部分（不四舍五入，直接截断）
                                cqtyTag.Value = ((int)decimalValue).ToString();
                            }
                            else
                            {
                                // 如果解析失败（如 "ABC"），可以设置默认值（如 0）
                                cqtyTag.Value = "";
                            }
                        }
                        else
                        {
                            // 如果 Value 是 null 或空字符串，设置默认值
                            cqtyTag.Value = "";
                        }
                    }
                }
                //打印
                Print(tagList);
            }
        }


        long packageOutId = 0;//外箱ID
        long orderId = 0;
        long itemId = 0;
        string cycle = "";
        string lotNo = "";
        string packageDate = "";
        string remark = "";


        public void Print(List<TemplateTagDto> tagList)
        {

            //开始打印
            BarTender.Application btApp;
            BarTender.Format bFormat;
            //下载模板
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

            MessageBoxUtil.ShowOKCancelMessage("补打成功!");

            btApp.Quit(BarTender.BtSaveOptions.btDoNotSaveChanges);
            
        }
        /// <summary>
        /// 获取打印模板
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        private string GetTemplate(string path)
        {
            //下载模板
            string url = path;
            int lastIndex = url.LastIndexOf('/');

            string filePath = AppDomain.CurrentDomain.BaseDirectory + @"Template\Print\" + url.Substring(lastIndex + 1);


            return filePath;
        }
        /// <summary>
        /// 下载模板
        /// </summary>
        /// <param name="tagList"></param>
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
        public void Print_NX(string CITEM_NO,string LotNO)
        {
            string rst = "";

            //开始打印
            BarTender.Application btApp;
            BarTender.Format bFormat;

            string N_PackUrl = AppDomain.CurrentDomain.BaseDirectory + @"Template\Print\9912外标(1).btw";//内箱模板名称
            string W_PackUrl = AppDomain.CurrentDomain.BaseDirectory + @"Template\Print\9912外标(1).btw";//外箱模板名称

            //根据料号获取模板并下载
            string citem_No = CITEM_NO;
            string Serverurl = string.Format(@"/api/Package/LabelTemplate/TemplateUrl?CITEM_NO={0}", citem_No);

            try
            {
                rst = Program.GetRequest(serverIP + Serverurl);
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

            JObject ject = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rst));

            if (ject != null)
            {
                if (Convert.ToBoolean(ject["data"]["Success"]) == false)
                {
                    MessageBoxUtil.ShowErrorMessage(ject["data"]["Content"].ToString());
                    return;
                }
                string jectjson = ject["data"]["Datas"].ToString();
                List<ItemUrl> ItemUrl_MO = JsonConvert.DeserializeObject<List<ItemUrl>>(jectjson);


                if (ItemUrl_MO.Count == 0)
                {
                    MessageBoxUtil.ShowErrorMessage("未配置打印模板");
                    return;
                }

                if (ItemUrl_MO.Count == 1)
                {

                    if (ItemUrl_MO[0].CTEMPLATE_PATH == "")
                    {
                        MessageBoxUtil.ShowErrorMessage("还未配置打印模板");
                        return;
                    }
                }

                if (ItemUrl_MO.Count == 2)
                {

                    if (ItemUrl_MO[0].CTEMPLATE_PATH == "")
                    {
                        MessageBoxUtil.ShowErrorMessage("还未配置打印模板");
                        return;
                    }
                    if (ItemUrl_MO[1].CTEMPLATE_PATH == "")
                    {
                        MessageBoxUtil.ShowErrorMessage("还未配置打印模板");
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


                    using (WebClient client = new WebClient())
                    {
                        client.DownloadFile(url, filePath);
                    }

                }
            }


            //Label路径位置
            string strPath = "";

            itemId = GetItemId();

            btApp = new BarTender.Application();
                foreach (var model2 in BrokenList1)//循环打印
                {
                    //传入打印机名称
                    if (model2.IsChecked)//外箱
                    {
                        strPath = N_PackUrl;//内箱模板
                        bFormat = btApp.Formats.Open(strPath, false, "");
                        bFormat.Printer = PRINT_NAME;
                        bFormat.IdenticalCopiesOfLabel = 1;

                    var rsts = "";
                  
                    int CQTY =Convert.ToInt32(model2.CQTY);
                    cycle = model2.CCYCLE;
                    //获取要打印的标签变量
                    string variableUrl = string.Format(@"/api/Package/PackagePrint/GetPACKAGE_VARIABLE?packageOutId={0}&orderId={1}&itemId={2}&cycle={3}&lotNo={4}&packageDate={5}&remark={6}&cqty={7}&cbarcode={8}&Batch_Number={9}&xout={10}", packageOutId, orderId, itemId, cycle, lotNo, packageDate, remark, CQTY,model2.INNER_BOX,"","");

                    try
                    {
                        rsts = Program.GetRequest(serverIP + variableUrl);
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

                    JObject json_Val = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rsts));

                    List<Variable> Variable_list = null;
                    if (json_Val != null)
                    {
                        string jectjson = json_Val["data"]["Datas"].ToString();
                        Variable_list = JsonConvert.DeserializeObject<List<Variable>>(jectjson);
                    }

                    if (Variable_list != null)
                    {
                        foreach (var item2 in Variable_list)
                        {
                            try
                            {
                                var tt = bFormat.GetNamedSubStringValue(item2.CKEY);
                            }
                            catch (Exception ex)
                            {

                                continue;
                            }

                            bFormat.SetNamedSubStringValue(item2.CKEY, item2.CVALUE);

                            //if (item2.CKEY == "周期")
                            //{
                            //    bFormat.SetNamedSubStringValue(item2.CKEY, model2.CCYCLE);
                            //}
                            //else if (item2.CKEY == "数量")
                            //{
                            //    bFormat.SetNamedSubStringValue(item2.CKEY, model2.CQTY.ToString());
                            //}
                            //else
                            //{


                            //}

                        }


                    }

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

                            //if (item.CKEY == "A36条码")
                            //{
                            //    bFormat.SetNamedSubStringValue(item.CKEY, model2.INNER_BOX);
                            //}
                            //else
                            //{

                                bFormat.SetNamedSubStringValue(item.CKEY, GetRuleString(Convert.ToInt64(item.CVALUE)));
                            //}
                        }

                    }



                    bFormat.PrintOut(false, false);
                    bFormat.Close(BarTender.BtSaveOptions.btDoNotSaveChanges); //退出时是否保存标签

                    }

                }
            MessageBoxUtil.ShowMessage("补打内箱成功!");
            btApp.Quit(BarTender.BtSaveOptions.btDoNotSaveChanges);
           
        }

        protected virtual void Print_Scrap(object CommandParameter)
        {

            if (MessageBoxUtil.ShowOKCancelMessage("确认报废吗?") == MessageBoxResult.Cancel)
                return;

            List<TBL_SFC_PACKAGE_Submit> packList = new List<TBL_SFC_PACKAGE_Submit>();
            foreach (var item in BrokenList1)
            {
                TBL_SFC_PACKAGE_Submit packModel = new TBL_SFC_PACKAGE_Submit();
                if (item.IsChecked)
                {
                    packModel.CID = item.CID;
                    packModel.ScrapUser = CurUser.UserName;
                    packModel.ScrapDateTime = DateTime.Now.ToString();
                    //packModel.CSTATUS = "PACKAGE_BARCODE_STATUS_9";
                    packList.Add(packModel);
                }   
            }

            string PostCation = JsonConvert.SerializeObject(packList);

            string url = string.Format(@"/api/Package/PackagePrint/ScrapBox");
            var rst = Program.POSTRequest(serverIP + url, PostCation);

            JObject jo = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rst));

            string Content = jo["data"]["Content"].ToString();

            MessageBoxUtil.ShowMessage(Content);
            LoadData();
        }


        public long GetItemId()
        {
            var rst2 = "";
            //根据工单查询信息
            try
            {
                string url = string.Format(@"/api/Package/PackagePrint/GetInfo?orderNo={0}&itemId={1}", LotNO, 0);
                url = serverIP + url;
                rst2 = Program.GetRequest(url);
            }
            catch (Exception ex)
            {
                MessageBoxUtil.ShowErrorMessage(ex.Message);
                return 0;
            }

            if (rst2 == "无法连接到远程服务器")
            {
                MessageBoxUtil.ShowErrorMessage("无法连接到远程服务器");
                return 0;
            }

            if (rst2 == "无法连接到远程服务器")
            {
                MessageBoxUtil.ShowErrorMessage("无法连接到远程服务器");
                return 0;
            }

            JObject jo = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rst2));

            if (jo != null)
            {
                if (Convert.ToBoolean(jo["data"]["Success"]) == false)
                {
                    MessageBoxUtil.ShowErrorMessage(jo["data"]["Content"].ToString());
                    return 0;
                }

               // CPARAM_VALUE = Convert.ToString(jo["data"]["Datas"]["CPARAM_VALUE"]);//板厚

                CITEM_ID = Convert.ToInt64(jo["data"]["Datas"]["CITEM_ID"]);
            }

            return CITEM_ID;
        }

        public long GetRuleID(long itemId, long CITEM_RULE_TYPE)
        {
            long Rule_ID = 0;
            var rulerst = "";

            try
            {
                string url = string.Format(@"/api/Package/PackagePrint/GetRule_Id?CITEM_ID={0}&CITEM_RULE_TYPE={1}", itemId, CITEM_RULE_TYPE);
                url = serverIP + url;
                rulerst = Program.GetRequest(url);
            }
            catch (Exception ex)
            {
                MessageBoxUtil.ShowErrorMessage(ex.Message);
                return 0;
            }

            if (rulerst == "无法连接到远程服务器")
            {
                MessageBoxUtil.ShowErrorMessage("无法连接到远程服务器");
                return 0;
            }

            JObject jo1 = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rulerst));
            string json2 = "";
            if (jo1 != null)
            {
                if (Convert.ToBoolean(jo1["data"]["Success"]) == false)
                {
                    MessageBoxUtil.ShowErrorMessage(jo1["data"]["Content"].ToString());
                    return 0;
                }

                json2 = jo1["data"]["Datas"].ToString();
                List<RuleModel> QModel = JsonConvert.DeserializeObject<List<RuleModel>>(json2);

                if (QModel.Count > 0)
                {
                    Rule_ID = QModel[0].CRULE_ID;
                }
            }

            return Rule_ID;
        }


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

                MessageBoxUtil.ShowMessage(ex.Message);
                return "";
            }

            if (rsts2 == "无法连接到远程服务器")
            {
                MessageBoxUtil.ShowMessage("无法连接到远程服务器");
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
        /// 根据RUlEID获取流水号
        /// </summary>
        /// <param name="RuleId"></param>
        public string GetRuleString(long RuleId)
        {
            Auto_Rule_Model wwmodel = new Auto_Rule_Model();
            wwmodel.ruleID = RuleId;
            wwmodel.qty = 1;

            string PostCation1 = JsonConvert.SerializeObject(wwmodel);

            string url1 = string.Format(@"/api/bd/RuleGenerator/GetCodeByRuleID");//获取流水号外箱
            string rst1 = Program.POSTRequest(serverIP + url1, PostCation1);

            JObject jo1 = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rst1));

            string RuleCode = Convert.ToString(jo1["data"]["Datas"][0]);

            return RuleCode;
        }

    }



}
