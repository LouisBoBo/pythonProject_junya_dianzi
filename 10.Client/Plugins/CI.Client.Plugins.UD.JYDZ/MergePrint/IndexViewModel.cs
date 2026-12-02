using CI.Base.MVVM;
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
using CI.Client.Common.Model;
using System.Windows.Forms;

namespace CI.Client.Plugins.UD.JY.FP.Package.MergePrint
{
    public class IndexViewModel : PageViewModelBase
    {
        IndexPage mainPage;
        string serverIP = "";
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


        private ObservableCollection<TBL_SFC_PACKAGE> datasTmp;
        public ObservableCollection<TBL_SFC_PACKAGE> DatasTmp
        {
            get
            {
                if (datasTmp == null)
                {
                    datasTmp = new ObservableCollection<TBL_SFC_PACKAGE>();
                }
                return datasTmp;
            }
            set
            {
                if (datasTmp != value)
                {
                    datasTmp = value;
                    OnPropertyChanged("DatasTmp");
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

        private string searchDtlContent = "";
        public string SearchDtlContent
        {
            get { return searchDtlContent; }
            set
            {
                if (searchDtlContent != value)
                {

                    searchDtlContent = value;
                    OnPropertyChanged("SearchDtlContent");
                }
            }
        }

        /// <summary>
        /// 叠加数据源
        /// </summary>
        private ObservableCollection<SubmitModel> scanDatas;
        public ObservableCollection<SubmitModel> ScanDatas
        {
            get
            {
                if (scanDatas == null)
                {
                    scanDatas = new ObservableCollection<SubmitModel>();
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



        protected override void Loaded(object CommandParameter)
        {
            if (IsLoad) return;
            base.PageSize = 20;
            IsLoad = true;
            serverIP = plugin.Framework.Context.ServiceAddress;
        }
        protected override void Export(object CommandParameter)
        {

        }




        protected void SearchAction(object CommandParameter)
        {

        }
        public void GetDtl(string id)
        {

        }
        private ICommand searchDtlCommand;
        public ICommand SearchDtlCommand
        {
            get { return searchDtlCommand ?? (searchDtlCommand = new RelayCommand<object>(SearchDtl, (object CommandParameter) => true)); }
        }


        private ICommand resetCommand;
        public ICommand ResetCommand
        {
            get { return resetCommand ?? (resetCommand = new RelayCommand<object>(Reset, (object CommandParameter) => true)); }
        }

        private ICommand printPackageCommand;
        public ICommand PrintPackageCommand
        {
            get { return printPackageCommand ?? (printPackageCommand = new RelayCommand<object>(PackPrint, (object CommandParameter) => true)); }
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
            public string DAY_TIME { get; set; }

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


        public void addScanData(SubmitModel model)
        {
            //BackgroundColor = ColorCllection[1];

            bool isflag = false;
            bool isflag2 = false;
            if (ScanDatas.Count > 0)
            {
                for (int i = 0; i < ScanDatas.Count; i++)
                {
                    if (model.CBARCODE == scanDatas[i].CBARCODE)
                    {
                        isflag = true;
                    }

                    if (model.CITEM_CODE != ScanDatas[i].CITEM_CODE)
                    {
                        isflag2 = true;
                    }
                }

                if (isflag)
                {
                    MessageBoxUtil.ShowErrorMessage("不允许多次扫描同一个条码!");
                    return;
                }

                if (isflag2)
                {
                    MessageBoxUtil.ShowErrorMessage("不同料号不能合箱!");
                    return;
                }
            }

            ScanDatas.Insert(0, new SubmitModel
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
                CCUSTOMER_MATERIAL=model.CCUSTOMER_MATERIAL,
                CCUSTOMER_MODEL=model.CCUSTOMER_MODEL,
                CEND_CUSTOMER=model.CEND_CUSTOMER,
                CPARAM_VALUE=model.CPARAM_VALUE
            });
        }

        string rst = "";
       // string serverIP = @"http://localhost:6008";//本地环境
        //string serverIP = @"http://218.95.67.64:6682";//中络环境

        //string CBARCODE = "";
        //int CQTY = 0;
        //string CORDER_NO = "";
        //string CITEM_NO = "";
        //string CCYLE = "";
        //string CMO_LOT = "";

        decimal CITEM_Weight = 0;//产品重量
        decimal Nweight = 0;//隔板重量

        SubmitModel model = new SubmitModel();

        /// <summary>
        /// 扫描内箱条码
        /// </summary>
        /// <param name="CommandParameter"></param>
        protected virtual void SearchDtl(object CommandParameter)
        {
            var scanCode = SearchDtlContent.ToString();
            if (string.IsNullOrEmpty(scanCode))
            {
                MessageBoxUtil.ShowErrorMessage("扫入了空的条码，请重试！");
                return;
            }

            //根据工单查询信息
            try
            {
                string url = string.Format(@"/api/Package/PackagePrint/GetBarcode_N?Barcode={0}", scanCode);
                url = serverIP + url;
                rst = Program.GetRequest(url);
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
            string json = "";
            if (jo != null)
            {
                if (Convert.ToBoolean(jo["data"]["Success"]) == false)
                {
                    MessageBoxUtil.ShowErrorMessage(jo["data"]["Content"].ToString());
                    return;
                }

                json = jo["data"]["Datas"].ToString();


                List<SubmitModel> QModel = JsonConvert.DeserializeObject<List<SubmitModel>>(json);


                CITEM_Weight = QModel[0].CITEM_Weight;//物料重量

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
                }
                else
                {
                    MessageBoxUtil.ShowErrorMessage("无数据");
                    return;
                }

            }
            else
            {
                MessageBoxUtil.ShowErrorMessage("信息获取失败");
                return;
            }

            addScanData(model);

            mainPage.txt_barcode.Text = "";
        }

        /// <summary>
        /// 重置
        /// </summary>
        /// <param name="CommandParameter"></param>
        protected virtual void Reset(object CommandParameter)
        {
            ScanDatas.Clear();
        }

        protected virtual void PackPrint(object CommandParameter)
        {
            if (ScanDatas.Count > 0)
            {
                List<SubmitModel> listModel = new List<SubmitModel>();

                foreach (var item in ScanDatas)
                {
                    SubmitModel model = new SubmitModel();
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
                    model.CREMARK = mainPage.txt_Cycle.Text;
                    model.CUSER_CREATED = CurUser.UserName;
                    model.CPARAM_VALUE = item.CPARAM_VALUE;

                    listModel.Add(model);
                }
                string PostCation = JsonConvert.SerializeObject(listModel);

                try
                {
                    string url = string.Format(@"/api/Package/PackagePrint/OuterBoxPrintAll");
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

                //根据物料查询物料配置的信息
                long CITEM_ID = scanDatas[0].CITEM_ID;
             
                JObject jo = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rst));//返回的外箱信息
                string json = jo["data"]["Datas"].ToString();



                #region 循环打印内箱
                //开始打印
                BarTender.Application btApp;
                BarTender.Format bFormat;

                string N_PackUrl = AppDomain.CurrentDomain.BaseDirectory + @"Template\Print\9912外标(1).btw";//内箱模板名称
                string W_PackUrl = AppDomain.CurrentDomain.BaseDirectory + @"Template\Print\9912外标(1).btw";//外箱模板名称

                //根据料号获取模板并下载
                string citem_No = ScanDatas[0].CITEM_CODE;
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
                else
                {
                    MessageBoxUtil.ShowErrorMessage("无操作数据");
                    return;
                }


                //Label路径位置
                string strPath = "";

                long packageOutId = 0;//外箱ID
                long orderId = 0;
                long itemId = 0;
                string cycle = "";
                string lotNo = "";
                string packageDate = "";
                string remark = "";

                btApp = new BarTender.Application();

                itemId= scanDatas[0].CITEM_ID;


                //循环打印内箱
                foreach (var item in ScanDatas)
                {
                    strPath = N_PackUrl;//内箱模板
                    bFormat = btApp.Formats.Open(strPath, false, "");
                    bFormat.Printer = PRINT_NAME;
                    bFormat.IdenticalCopiesOfLabel = 1;

                    var rsts = "";
                    //获取要打印的标签变量
                    int CQTY = Convert.ToInt32(Convert.ToDecimal(item.CQTY));
                     cycle = item.CCYCLE;
                    string variableUrl = string.Format(@"/api/Package/PackagePrint/GetPACKAGE_VARIABLE?packageOutId={0}&orderId={1}&itemId={2}&cycle={3}&lotNo={4}&packageDate={5}&remark={6}&cqty={7}&cbarcode={8}&Batch_Number={9}&xout={10}", packageOutId, orderId, itemId, cycle, lotNo, packageDate, remark, CQTY, item.CBARCODE,"","");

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
                            catch (Exception)
                            {
                                continue;
                            }



                            bFormat.SetNamedSubStringValue(item2.CKEY, item2.CVALUE);
                        }


                    }

                    //获取流水号字段
                    List<Variable> Variable_list3 = JsonConvert.DeserializeObject<List<Variable>>(GetSFC_PACKAGE_RULENO(itemId));

                    if (Variable_list3 != null)
                    {
                        foreach (var item3 in Variable_list3)
                        {
                            try
                            {
                                var tt = bFormat.GetNamedSubStringValue(item3.CKEY);
                            }
                            catch (Exception)
                            {
                                continue;
                            }

                            if (item3.CKEY == "A36条码")
                            {
                                bFormat.SetNamedSubStringValue(item3.CKEY, item.CBARCODE);
                            }
                            else
                            {
                                bFormat.SetNamedSubStringValue(item3.CKEY, GetRuleString(Convert.ToInt64(item3.CVALUE)));
                            }
                        }

                    }

                    bFormat.PrintOut(false, false);
                    bFormat.Close(BarTender.BtSaveOptions.btDoNotSaveChanges); //退出时是否保存标签
                }
                #endregion

                #region 生成外箱


                itemId = scanDatas[0].CITEM_ID;

                //打印外箱
                string W_Json = json;

                TBL_SFC_PACKAGE packModel = JsonConvert.DeserializeObject<TBL_SFC_PACKAGE>(json);

                BarTender.Application btApp2;
                BarTender.Format bFormat2;

                //string W_PackUrl = AppDomain.CurrentDomain.BaseDirectory + @"Template\Print\1006外标.btw";//外箱模板名称


              
                //Label路径位置
                string strPath2 = "";

                btApp2 = new BarTender.Application();



                strPath2 = W_PackUrl;//外箱模板
                bFormat2 = btApp2.Formats.Open(strPath2, false, "");
                bFormat2.Printer = PRINT_NAME_W;
                bFormat2.IdenticalCopiesOfLabel = 1;


                var rsts2 = "";
                //获取要打印的标签变量
                int CQTY2 = Convert.ToInt32(packModel.CQTY);//外箱数量
                cycle = mainPage.txt_Cycle.Text;
                string variableUrl2 = string.Format(@"/api/Package/PackagePrint/GetPACKAGE_VARIABLE?packageOutId={0}&orderId={1}&itemId={2}&cycle={3}&lotNo={4}&packageDate={5}&remark={6}&cqty={7}&cbarcode={8}&Batch_Number={9}&xout={10}", packageOutId, orderId, itemId, cycle, lotNo, packageDate, remark, CQTY2,packModel.CBARCODE,"","");

                try
                {
                    rsts2 = Program.GetRequest(serverIP + variableUrl2);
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

                JObject json_Val2 = (JObject)JsonConvert.DeserializeObject(Convert.ToString(rsts2));

                List<Variable> Variable_list2 = null;
                if (json_Val2 != null)
                {
                    string jectjson = json_Val2["data"]["Datas"].ToString();
                    Variable_list2 = JsonConvert.DeserializeObject<List<Variable>>(jectjson);
                }

                if (Variable_list2 != null)
                {
                    foreach (var item2 in Variable_list2)
                    {

                        try
                        {
                            var tt = bFormat2.GetNamedSubStringValue(item2.CKEY);
                        }
                        catch (Exception ex)
                        {

                            continue;
                        }

                        bFormat2.SetNamedSubStringValue(item2.CKEY, item2.CVALUE);
                    }


                }

                //获取流水号字段
                List<Variable> Variable_list4 = JsonConvert.DeserializeObject<List<Variable>>(GetSFC_PACKAGE_RULENO(itemId));

                if (Variable_list4 != null)
                {
                    foreach (var item3 in Variable_list4)
                    {
                        try
                        {
                            var tt = bFormat2.GetNamedSubStringValue(item3.CKEY);
                        }
                        catch (Exception)
                        {
                            continue;
                        }

                        if (item3.CKEY == "A36条码")
                        {
                            bFormat2.SetNamedSubStringValue(item3.CKEY, packModel.CBARCODE);
                        }
                        else
                        {

                            bFormat2.SetNamedSubStringValue(item3.CKEY, GetRuleString(Convert.ToInt64(item3.CVALUE)));
                        }
                    }

                }

                #endregion




                bFormat2.PrintOut(false, false);
                bFormat2.Close(BarTender.BtSaveOptions.btDoNotSaveChanges); //退出时是否保存标签



                MessageBoxUtil.ShowMessage("关箱打印成功!");
                ScanDatas.Clear();
                mainPage.txt_barcode.Text = "";
                mainPage.txt_Cycle.Text = "";

            }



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
