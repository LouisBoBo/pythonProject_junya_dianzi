using CI.Server.Plugins.BY.Maintenance.Models;
using Elasticsearch.Net;
using Microsoft.Data.SqlClient;
using Nest;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Utilities;
using SqlSugar;
using System.Data;
using System.Text.RegularExpressions;
using WorkflowCore.Services;

namespace CI.Server.Plugins.BY.Maintenance.Bll
{
    public class FormatInspectReport
    {
        private SqlSugarClient _db;

        //非表格内数据
        private ReportBaseInfo _reportInfo;

        List<InpectItemDto> _inspectData = new List<InpectItemDto>();

        private string _shiftNo = "";// A:白班 B:晚班 为空，表示整天（不区分白晚班）



        public ReportBaseInfo ReportInfo { get { return _reportInfo; } }

        public List<InpectItemDto> InspectData { get { return _inspectData; } }

        /// <summary>
        /// 1:按通用模板导出 2：手动配置模板导出。两者区别是月频率点检项目的显示方式：前者显示本次点检时间，下次点检时间
        /// 后者不做特殊处理，跟每天执行点检的频率一样
        /// </summary>
        public int ShowKind { get; set; } = 1;

        private DataRow _inspectorRow1;
        private DataRow _inspectorRow2;
        private DataRow _checkerRow1;
        private DataRow _checkerRow2;

        private DataRow _ipqcCheckerRow1;
        private DataRow _ipqcCheckerRow2;

        private DataRow _memoRow1;
        private DataRow _memoRow2;

        private bool _addEmployee = true;


        public FormatInspectReport(SqlSugarClient db)
        {
            _db = db;
        }


        public async Task<DataTable> GetInspectReport(string templateNo, string yyyymm, long deviceId, string shiftNo)
        {
            _shiftNo = shiftNo;
            DateTime sDate = DateTime.Parse($"{yyyymm}-01");
            DateTime eDate = DateTime.Parse($"{yyyymm}-01").AddMonths(1);

            DateTime startDate = DateTime.Parse($"{yyyymm}-01");
            DateTime endDate = startDate.AddMonths(1).AddDays(-1);

            
            string sql = $"exec SP_EAM_BY_INSPECT_MONTH_REPORT '{templateNo}',{deviceId},'{sDate.ToString("yyyy-MM-dd 00:00")}','{eDate.ToString("yyyy-MM-dd 00:00")}'";

            List<InpectItemDto> list = await _db.SqlQueryable<InpectItemDto>(sql).ToListAsync();
            // 1.按项目分组
            // 2.逐个项目，输出每天的的点检数据

            //非表格内的参数
            _reportInfo = new ReportBaseInfo();

            //原始数据集
            _inspectData = list;

            _addEmployee = true;

            //创建表头
            DataTable dt = CreateDataTable();

            if (list.Count == 0)
                return dt;


            //// 按照保养频率分组，并按频率从小到大排序
            //var groupedAndOrdered = list
            //    //.GroupBy(n => n.CMAINTENANCE_FREQUENCY)
            //    .GroupBy(n => n.CMAINTENANCE_CYCLE_DAYS)
            //    .OrderBy(g => g.Key) // 按保养频率升序排序
            //    .Select(g => new
            //    {
            //        Frequency = g.Key, // 保养频率
            //        Count = g.Count() // 该组的个数
            //    })
            //.ToList();

            // 按照保养频率分组，并按频率从小到大排序
            var groupedAndOrdered = list
                //.GroupBy(n => n.CMAINTENANCE_FREQUENCY)
                .GroupBy(n => n.CMAINTENANCE_CYCLE_DAYS)
                .OrderBy(g => g.Key) // 按保养频率升序排序
                .ToList();

            foreach (var group in groupedAndOrdered)
            {
                //周期(天)
                int cycle = group.Key;
                // 获取当前组的字母标识（A, B, C...）
                char currentLetter = 'A';
                //char currentLetter = (char)('A' + (groupedAndOrdered[i].Frequency - 1)); // 自动按顺序生成字母
                if (group.Key == 90)
                {
                    currentLetter = 'C';
                }
                if (group.Key == 60)
                {
                    currentLetter = 'B';
                }
                    foreach (var item in group.OrderBy(e => e.CSEQ))
                    {
                        DataRow dr = CreateNewBYDataRow(dt, group.Count(), cycle, currentLetter.ToString(), item.CMAINTENANCE_TIME, item);
                        dt.Rows.Add(dr);
                    }
            }


            ////根据频率生成跨行的数据
            //for (int i = 0; i < groupedAndOrdered.Count; i++)
            //{
            //    //周期(天)
            //    int cycle = groupedAndOrdered[i].Frequency;
            //    // 获取当前组的字母标识（A, B, C...）
            //    char currentLetter = 'A';
            //    //char currentLetter = (char)('A' + (groupedAndOrdered[i].Frequency - 1)); // 自动按顺序生成字母
            //    if (groupedAndOrdered[i].Frequency==90)
            //    {
            //        currentLetter = 'C';
            //    }
            //    //创建表格总行数
            //    DataRow[] drs = new DataRow[list.Count];              
            //    //填充数据
            //    for (int j = 0; j < list.Count; j++)
            //    {
            //        if (list[j].CMAINTENANCE_CYCLE_DAYS == groupedAndOrdered[i].Frequency)
            //        {
            //            //drs[j] = CreateNewBYDataRow(dt, groupedAndOrdered[i].Count, cycle, currentLetter.ToString(), list[0].CMAINTENANCE_TIME, list[j]);
            //            drs[j] = CreateNewBYDataRow(dt, 1, cycle, currentLetter.ToString(), list[0].CMAINTENANCE_TIME, list[j]);
            //            dt.Rows.Add(drs[j]);
            //        }
            //    }
            //}
            //非表格内的参数
            string yyyyMMdd = "";
            var dateModel = list.FirstOrDefault(e => e.CINSPECTION_TIME.Year > 2000);
            if (dateModel!=null)
            {
                yyyyMMdd = dateModel.CINSPECTION_TIME.ToString("yyyy-MM-dd");
            }
            SetReportBaseInfo(list[0], yyyyMMdd, deviceId);
            return dt;
        }
        /// <summary>
        /// 创建表格行
        /// </summary>
        /// <param name="dt">初始化的表</param>
        /// <param name="spanRowCount">跨行数</param>
        /// <param name="spanRowCycle">周期</param>
        /// <param name="spanRowLevel">级别</param>
        /// <param name="spanRowTimes">保养时间</param>
        /// <param name="dto">数据详情</param>
        /// <returns></returns>
        private DataRow CreateNewBYDataRow(DataTable dt, int spanRowCount,int spanRowCycle, string spanRowLevel,int spanRowTimes, InpectItemDto dto)
        {
            DataRow dr = dt.NewRow();

            dr["Level"] = spanRowLevel;//级别
            dr["Cycle"] = spanRowCycle;//周期（天）
            dr["RowCount"] = spanRowCount;//跨行数

            dr["MaintenanceItems"]= dto.CITEM_NAME;//保养内容
            dr["Standard"] = dto.CSTANDARD_VALUE;//基准
            dr["Normal"] = dto.CINPUT_VALUE;//正常
            dr["Abnormal"] =dto.CABNORMITY;//异常
            dr["ReplacePart"] =dto.CSPARE_PART_SWAP;//更换配件
            dr["AccessoriesModel"] =dto.PART_MODEL;//配件型号

            dr["Times"] = spanRowTimes+"H";//保养时间


            dr["CSEQ"] = dto.CSEQ;//配件型号
            dr["CITEM_NAME"] = dto.CITEM_NAME;//
            dr["CITEM_DESC"] = dto.CITEM_DESC;//

            dr["CSTANDARD_VALUE"] = dto.CSTANDARD_VALUE;//
            dr["CABNORMITY"] = dto.CABNORMITY;//
            dr["CINPUT_VALUE"] = dto.CINPUT_VALUE;//

            dr["CREMARK"] = dto.CREMARK;//

            
            return dr;
        }
        /// <summary>
        /// 获取生产部点检保养数据
        /// </summary>
        /// <param name="templateNo">模板</param>
        /// <param name="yyyy">年</param>
        /// <param name="deviceId">设备ID</param>
        /// <returns></returns>
        public async Task<DataTable> GetProductionInspectReport(string tempNo, int yyyy, long deviceId)
        {
            //年份
            int startDate = yyyy;

            string sql = $"exec SP_EAM_INSPECT_YEAR_REPORT  @tempNo='{tempNo}',@deviceId ={deviceId},@year={startDate}";

            List<InpectItemDto> list = await _db.SqlQueryable<InpectItemDto>(sql).ToListAsync();


            // 1.按项目分组
            // 2.逐个项目，输出每天的的点检数据

            _reportInfo = new ReportBaseInfo();
            _inspectData = list;

            _addEmployee = true;

            DataTable dt = CreateDataTableByMonth();

            if (list.Count == 0)
                return dt;

            InpectItemDto groupItem = new InpectItemDto();

            var groupList = list.GroupBy(p => new
            {
                p.CWC_NAME,//设备名称
                p.CITEM_NAME,//项目名称
                p.CITEM_FREQ,//频次
                p.CFREQ_DESC,//频次描述
                p.CSTANDARD_VALUE,//标准值
                p.CSEQ//顺序
            }).OrderBy(g => g.Key.CSEQ);

            // 点检人数据行
            _inspectorRow1 = CreateEmployeeDataRow(dt, "操作员签名", "A");
            //_inspectorRow2 = CreateEmployeeDataRow(dt, "操作员签名", "B");

            // 核查人数据行
            _checkerRow1 = CreateEmployeeDataRow(dt, "确认人签名", "A");
            //_checkerRow2 = CreateEmployeeDataRow(dt, "确认人签名", "B");

            // 核查人数据行            
            _ipqcCheckerRow1 = CreateEmployeeDataRow(dt, "品质部签名", "A");
            //_ipqcCheckerRow2 = CreateEmployeeDataRow(dt, "品质部签名", "B");

            // 备注数据行            
            //_memoRow1 = CreateEmployeeDataRow(dt, "备注", "A");
            //_memoRow2 = CreateEmployeeDataRow(dt, "备注", "B");


            foreach (var group in groupList)
            {
                groupItem.CWC_NAME = group.Key.CWC_NAME;
                groupItem.CITEM_NAME = group.Key.CITEM_NAME;
                groupItem.CSTANDARD_VALUE = group.Key.CSTANDARD_VALUE;
                groupItem.CITEM_FREQ = group.Key.CITEM_FREQ;
                groupItem.CFREQ_DESC = group.Key.CFREQ_DESC;
                BuildProductionDataTable(dt, groupItem, group.OrderBy(p => p.CTASK_STATUS).ToList());
            }

            if (_shiftNo == "A" || string.IsNullOrEmpty(_shiftNo))
            {
                dt.Rows.Add(_inspectorRow1);
                dt.Rows.Add(_checkerRow1);
                if (list[0].CNEED_PZ_CONFIRM == 1)
                {
                    dt.Rows.Add(_ipqcCheckerRow1);
                }
                // 新增备注
                //dt.Rows.Add(_memoRow1);
            }

            SetReportBaseInfo(list[0], yyyy.ToString(), deviceId);
            return dt;
        }
        /// <summary>
        /// 获取最近一次点检
        /// </summary>
        /// <param name="templateNo"></param>
        /// <param name="deviceId"></param>
        /// <param name="itemName"></param>
        /// <param name="sDate"></param>
        /// <param name="eDate"></param>
        /// <returns></returns>
        private InpectItemDto GetLastInspectionData(string templateNo, long deviceId, string itemName, DateTime sDate, DateTime eDate, string CITEM_FREQ)
        {
            sDate = sDate.AddHours(8);
            eDate = eDate.AddDays(1).AddHours(8);
            //            string sql = $@"SELECT top 1 a.CDATETIME_CREATED,a2.CTEMP_NAME ,a.CINSTANCE_ID,c.CITEM_NAME ,c.CSTANDARD_VALUE ,c.CITEM_FREQ ,a.CEMPOLYEE_NAME ,
            //ISNULL(d.CDISPLAY_NAME,'') AS CCHECK_USER,
            //CASE WHEN a.CCHECK_TIME='1900-01-01' then ''
            //	when a.CCHECK_TIME is null then ''
            //	else convert(varchar(16),a.CCHECK_TIME,120) end as CCHECK_TIME,
            //a.CINSPECTION_TIME,b.CINPUT_VALUE,
            //c.CSEQ
            // FROM dbo.TBL_EAM_PM_INSPECTION_H a 
            // inner join TBL_EAM_PM_TEMPLATE a2 on a.CTEMP_NO=a2.CTEMP_NO
            //INNER JOIN dbo.TBL_EAM_PM_TEMPLATE_ITEMS c ON a2.CID=c.CTEMP_ID
            //inner JOIN dbo.TBL_EAM_PM_INSPECTION_D b ON a.CID=b.CHID and c.citem_no=b.citem_no
            //LEFT JOIN dbo.TBL_SYS_USER d ON a.CCHECK_USER=d.CUSER_NAME 
            //WHERE a.CTASK_STATUS=1 AND a.CTEMP_NO='{templateNo}'
            //and c.CITEM_NAME='{itemName}' and a.CTASK_STATUS=1
            //and c.CITEM_FREQ='{CITEM_FREQ}'
            //and a.CINSPECTION_TIME >='{sDate}' and a.CINSPECTION_TIME<'{eDate}'
            //AND a.CWC_ID={deviceId} order by a.cid desc";
            string sql = $@"
SELECT TOP 1 
    a.CDATETIME_CREATED,
    a2.CTEMP_NAME,
    a.CINSTANCE_ID,
    c.CITEM_NAME,
    c.CSTANDARD_VALUE,
    c.CITEM_FREQ,
    a.CEMPOLYEE_NAME,
    ISNULL(d.CDISPLAY_NAME, '') AS CCHECK_USER,
    CASE 
        WHEN a.CCHECK_TIME = '1900-01-01' THEN ''
        WHEN a.CCHECK_TIME IS NULL THEN ''
        ELSE CONVERT(VARCHAR(16), a.CCHECK_TIME, 120) 
    END AS CCHECK_TIME,
    a.CINSPECTION_TIME,
    b.CINPUT_VALUE,
    c.CSEQ
FROM 
    dbo.TBL_EAM_PM_INSPECTION_H a
    INNER JOIN TBL_EAM_PM_TEMPLATE a2 ON a.CTEMP_NO = a2.CTEMP_NO
    INNER JOIN dbo.TBL_EAM_PM_TEMPLATE_ITEMS c ON a2.CID = c.CTEMP_ID
    INNER JOIN dbo.TBL_EAM_PM_INSPECTION_D b ON a.CID = b.CHID AND c.citem_no = b.citem_no
    LEFT JOIN dbo.TBL_SYS_USER d ON a.CCHECK_USER = d.CUSER_NAME
WHERE 
    a.CTASK_STATUS = 1 
    AND a.CTEMP_NO = '{templateNo}'
    AND c.CITEM_NAME = '{itemName}' 
    AND a.CTASK_STATUS = 1
    AND c.CITEM_FREQ = '{CITEM_FREQ}'
    AND a.CINSPECTION_TIME >= '{sDate}' 
    AND a.CINSPECTION_TIME < '{eDate}'
    AND a.CWC_ID = {deviceId} 
ORDER BY 
    a.cid DESC";

            var data = _db.SqlQueryable<InpectItemDto>(sql).First();
            return data;
        }

        private void SetReportBaseInfo(InpectItemDto dto, string yyyymm, long deviceId)
        {
            string templateName = dto.CTEMP_NAME;

            int pot = templateName.IndexOf(" ");

            string templateNo = dto.CTEMP_NO;
            //string[] noArr = templateNo.Split(" ");
            //if (noArr.Length > 0)
            //{
            //    _reportInfo.TemplateNo = noArr[0];
            //}
            //else
            //{
            //    // 文控编号
            //    _reportInfo.TemplateNo = dto.CINSTANCE_ID;
            //}



            //if (string.IsNullOrEmpty(dto.CINSTANCE_ID) || dto.CINSTANCE_ID == "*")
            //{
            //    // 如果点检记录没有文控编号，取点检模板的文控编号
            //    _reportInfo.TemplateNo = dto.CTEMP_VERSION;
            //}

            pot = pot < 0 ? 0 : pot;
            _reportInfo.TemplateName = templateName.Substring(pot, templateName.Length - pot).Trim();//模板名称
            _reportInfo.ProcessName = dto.WORK_SHOP;//工序
            _reportInfo.DeviceNo = dto.CWC_NO;// 设备名称
            _reportInfo.DeviceName = dto.CWC_NAME;//设备编号
            _reportInfo.YYYYMMDD = yyyymm;//日期
            _reportInfo.CEMPOLYEE_NAME = dto.CEMPOLYEE_NAME;//保养人
            _reportInfo.CCHECK_USER = dto.CCHECK_USER;//生产确认人
            _reportInfo.CIPQC_CHECK_USER = dto.CIPQC_CHECK_USER;//品质确认人
            _reportInfo.CENGINEERING_CHECK_USER = dto.CENGINEERING_CHECK_USER;//工艺部确认人
        }

        private void MakeDataIntoTable(DataTable dt, InpectItemDto groupItem, List<InpectItemDto> dataList, DateTime sDate, DateTime eDate, long deviceId, string templateNo, int itemIndex)
        {

            int count = int.Parse(groupItem.CITEM_FREQ.Substring(0, 1));
            if (groupItem.CITEM_FREQ == "1次/班" || groupItem.CITEM_FREQ == "1班/次" || groupItem.CITEM_FREQ == "2次/天")
            {
                // 1天2次（分白晚班）
                MakeDataIntoTableByShift(dt, groupItem, dataList, sDate, eDate, _addEmployee, itemIndex);
                _addEmployee = false;
            }
            else if ((groupItem.CITEM_FREQ.Contains("次/天") || groupItem.CITEM_FREQ.Contains("次/班")) && count > 1)
            {
                // 1天多次（按间隔时间）
                MakeDataIntoTableByTimes(dt, groupItem, dataList, sDate, eDate, itemIndex);
            }
            else if (ShowKind == 1 && (groupItem.CITEM_FREQ.EndsWith("年") || groupItem.CITEM_FREQ.EndsWith("季") || groupItem.CITEM_FREQ.EndsWith("月") && count == 1))
            {
                // 按本次时间、下次时间显示
                MakeDataIntoTableByMonths(dt, groupItem, dataList, templateNo, deviceId, groupItem.CITEM_NAME, itemIndex, sDate, eDate);
            }
            else
            {
                // 按1天1次显示
                MakeDataIntoTableByShift(dt, groupItem, dataList, sDate, eDate, _addEmployee, itemIndex);
            }
        }
        /// <summary>
        /// 构建生产部设备点检保养报表
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="groupItem"></param>
        /// <param name="dataList"></param>
        private void BuildProductionDataTable(DataTable dt, InpectItemDto groupItem, List<InpectItemDto> dataList)
        {

            int count = int.Parse(groupItem.CITEM_FREQ.Substring(0, 1));
            if (groupItem.CITEM_FREQ.EndsWith("年") || groupItem.CITEM_FREQ.EndsWith("季") || groupItem.CITEM_FREQ.EndsWith("月") && count == 1)
            {
                //获取处理好的数据集
                BuildDataIntoTableByTimes(dt, groupItem, dataList, _addEmployee);
            }
        }
        /// <summary>
        /// 1天2次或1天1次的频率生成数据
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="groupItem"></param>
        /// <param name="dataList"></param>
        /// <param name="sDate"></param>
        /// <param name="eDate"></param>
        private void MakeDataIntoTableByShift(DataTable dt, InpectItemDto groupItem, List<InpectItemDto> dataList, DateTime sDate, DateTime eDate, bool addEmployee, int itemIndex)
        {
            int rowSpan = 2;

            if (!string.IsNullOrEmpty(_shiftNo))
            {
                // 区分白晚班
                rowSpan = 1;
            }

            DataRow dr1 = CreateNewDataRow(dt, groupItem, rowSpan, "A", dataList[0].CITEM_TAG, itemIndex);
            DataRow dr2 = CreateNewDataRow(dt, groupItem, rowSpan, "B", dataList[0].CITEM_TAG, itemIndex);
            DataRow dr3 = CreateNewDataRow(dt, groupItem, 1, "/", dataList[0].CITEM_TAG, itemIndex);

            int colStartIndex = 5; // 前5列是项目信息，从第6列开始，是每天的点检数据
            string inputValue = "";

            string[] tmpArr = new string[] { "", "", "", "" };



            // 生成每天的点检记录
            while (sDate <= eDate)
            {
                if (sDate > DateTime.Today)
                {
                    sDate = sDate.AddDays(1);
                    continue;
                }
                if (groupItem.CITEM_FREQ.Equals("1次/班"))
                {
                    // 分白晚班
                    if (_shiftNo == "A" || string.IsNullOrEmpty(_shiftNo))
                    {
                        inputValue = GetDataByDate(dataList, sDate, "A");
                        dr1[colStartIndex] = inputValue;
                    }
                    if (_shiftNo == "B" || string.IsNullOrEmpty(_shiftNo))
                    {
                        inputValue = GetDataByDate(dataList, sDate, "B");
                        dr2[colStartIndex] = inputValue;
                    }
                }
                else
                {
                    // 不区分白晚班
                    inputValue = GetDataByDate(dataList, sDate, "/");
                    dr3[colStartIndex] = inputValue;

                }

                if (addEmployee)
                {
                    // A班点检人、核查人、备注
                    if (_shiftNo == "A" || string.IsNullOrEmpty(_shiftNo))
                    {
                        tmpArr = GetEmployeeAndMemoByDate(dataList, sDate, "A");
                        _inspectorRow1[colStartIndex] = tmpArr[0];
                        _checkerRow1[colStartIndex] = tmpArr[1];
                        _ipqcCheckerRow1[colStartIndex] = tmpArr[2];
                        _memoRow1[colStartIndex] = tmpArr[3];
                    }

                    // B班点检人、核查人、备注
                    if (_shiftNo == "B" || string.IsNullOrEmpty(_shiftNo))
                    {
                        tmpArr = GetEmployeeAndMemoByDate(dataList, sDate, "B");
                        _inspectorRow2[colStartIndex] = tmpArr[0];
                        _checkerRow2[colStartIndex] = tmpArr[1];
                        _ipqcCheckerRow2[colStartIndex] = tmpArr[2];
                        _memoRow2[colStartIndex] = tmpArr[3];
                    }

                }

                colStartIndex++;
                sDate = sDate.AddDays(1);
            }

            if (groupItem.CITEM_FREQ == "1次/班")
            {
                if (_shiftNo == "A" || string.IsNullOrEmpty(_shiftNo))
                {
                    dt.Rows.Add(dr1);
                }
                if (_shiftNo == "B" || string.IsNullOrEmpty(_shiftNo))
                {
                    dt.Rows.Add(dr2);
                }
            }
            else
            {
                dt.Rows.Add(dr3);
            }
        }


        /// <summary>
        /// 1天多次（超过2次）的频率生成数据
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="groupItem"></param>
        /// <param name="dataList"></param>
        /// <param name="sDate"></param>
        /// <param name="eDate"></param>
        private void MakeDataIntoTableByTimes(DataTable dt, InpectItemDto groupItem, List<InpectItemDto> dataList, DateTime sDate, DateTime eDate, int itemIndex)
        {

            DateTime[] times = GetTimesByFreq(groupItem.CITEM_FREQ);

            DataRow[] drs = new DataRow[times.Length];

            for (int i = 0; i < times.Length; i++)
            {
                drs[i] = CreateNewDataRow(dt, groupItem, times.Length, times[i].ToString("HH:00"), dataList[0].CITEM_TAG, itemIndex);
            }

            int colStartIndex = 5; // 前5列是项目信息，从第6列开始，是每天的点检数据
            string inputValue = "";

            int speriodHour = 24 / times.Length;

            DateTime tmpDate = sDate;

            string[] tmpArr = new string[] { "", "" };

            // 生成每天的点检记录
            while (sDate <= eDate)
            {
                for (int i = 0; i < times.Length; i++)
                {
                    tmpDate = new DateTime(sDate.Year, sDate.Month, sDate.Day, times[i].Hour, 0, 0);
                    if (times[i].Hour < 8)
                    {
                        // 取下一天
                        tmpDate = tmpDate.AddDays(1);
                    }
                    inputValue = GetDataByDate(dataList, tmpDate, tmpDate.AddHours(speriodHour));
                    drs[i][colStartIndex] = inputValue;
                }

                colStartIndex++;
                sDate = sDate.AddDays(1);
            }

            foreach (DataRow dr in drs)
            {
                dt.Rows.Add(dr);
            }
        }
        /// <summary>
        /// 构建生成点检保养的数据表
        /// </summary>
        /// <param name="dt">新的DataTable</param>
        /// <param name="groupItem">分组的数据</param>
        /// <param name="dataList"></param>
        private void BuildDataIntoTableByTimes(DataTable dt, InpectItemDto groupItem, List<InpectItemDto> dataList, bool addEmployee)
        {
            DataRow dr = BuildNewDataRow(dt, groupItem, 1, dataList[0].CITEM_TAG);
            int colStartIndex = 6; // 前4列是项目信息，从第5列开始，是每天的点检数据
            string inputValue = "";//每个月份的结果值
            int sMonth = 1;//月份从1开始
            string[] tmpArr = new string[] { "", "" };

            // 生成每月的记录
            while (sMonth <= 12)
            {
                inputValue = GetProductionDataByDate(dataList, sMonth);
                dr[colStartIndex] = inputValue;


                if (addEmployee)
                {
                    tmpArr = GetProductionEmployeeDataByDate(dataList, sMonth);
                    _inspectorRow1[colStartIndex + 2] = tmpArr[0];
                    _checkerRow1[colStartIndex + 2] = tmpArr[1];
                    _ipqcCheckerRow1[colStartIndex + 1] = tmpArr[2];
                    // _memoRow1[colStartIndex] = tmpArr[3];                          
                }
                colStartIndex++;
                sMonth++;
            }
            //添加到表中
            dt.Rows.Add(dr);
        }
        /// <summary>
        /// 按多月一次的频率生成数据
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="groupItem"></param>
        /// <param name="dataList"></param>
        /// <param name="templateNo"></param>
        /// <param name="deviceId"></param>
        /// <param name="itemName"></param>
        /// <param name="itemIndex"></param>
        /// <param name="sDate">开始时间</param>
        /// <param name="eDate">结束时间</param>
        private void MakeDataIntoTableByMonths(DataTable dt, InpectItemDto groupItem, List<InpectItemDto> dataList, string templateNo, long deviceId, string itemName, int itemIndex, DateTime sDate, DateTime eDate)
        {

            DataRow dr1 = CreateNewDataRow(dt, groupItem, 1, "/", dataList[0].CITEM_TAG, itemIndex);

            int colStartIndex = 5; // 前5列是项目信息，从第6列开始，是每天的点检数据

            string[] tmpArr = new string[] { "", "" };

            // 生成最近一次点检时间
            InpectItemDto dto = GetLastInspectionData(templateNo, deviceId, itemName, sDate, eDate, groupItem.CITEM_FREQ);
            DateTime nextTime = DateTime.Now;

            if (dto != null)
            {
                dr1[colStartIndex] = dto.CINSPECTION_TIME.ToString("yyyy-MM-dd HH:mm");
                // 根据频率生成下一次点检时间(这里使用CFREQ_DESC，之前使用的CITEM_FREQ在处理年单位日期有问题)
                nextTime = GetNextTime(groupItem.CFREQ_DESC, dto.CINSPECTION_TIME);
                dr1[colStartIndex + 1] = nextTime.ToString("yyyy-MM-dd");
                dr1[colStartIndex + 2] = dto.CEMPOLYEE_NAME.ToString();
                dr1[colStartIndex + 3] = dto.CINPUT_VALUE;
            }
            else
            {
                dr1[colStartIndex] = "";
                nextTime = GetNextTime(groupItem.CFREQ_DESC, DateTime.Today);
                dr1[colStartIndex + 1] = "";
                dr1[colStartIndex + 2] = "";
                dr1[colStartIndex + 3] = "";
            }

            dt.Rows.Add(dr1);
        }



        private DataRow CreateNewDataRow(DataTable dt, InpectItemDto groupItem, int spanRowCount, string time, string itemTag, int itemIndex)
        {
            DataRow dr = dt.NewRow();

            dr["ItemName"] = groupItem.CITEM_NAME;
            dr["StandValue"] = groupItem.CSTANDARD_VALUE;
            //dr["Freq"] = groupItem.CITEM_FREQ;
            dr["Freq"] = groupItem.CFREQ_DESC;
            dr["ShiftNo"] = time == "/" ? "白班" : time;
            dr["RowCount"] = spanRowCount;
            dr["GroupName"] = itemTag;

            dr["Seq"] = itemIndex;
            return dr;
        }
        /// <summary>
        /// 构建新的DataTable数据DataRow（数据行）
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="groupItem"></param>
        /// <param name="spanRowCount"></param>
        /// <param name="itemTag"></param>
        /// <returns></returns>
        private DataRow BuildNewDataRow(DataTable dt, InpectItemDto groupItem, int spanRowCount, string itemTag)
        {
            DataRow dr = dt.NewRow();

            dr["CWCName"] = groupItem.CWC_NAME;//设备名称
            dr["ItemName"] = groupItem.CITEM_NAME;//保养项目
            dr["StandValue"] = groupItem.CSTANDARD_VALUE;//保养标准
            //dr["Freq"] = groupItem.CITEM_FREQ;
            dr["Freq"] = groupItem.CFREQ_DESC;//保养频率（频率的描述）
            //dr["ShiftNo"] = time == "/" ? "白班" : time;
            dr["RowCount"] = spanRowCount;//行数
            //dr["GroupName"] = itemTag;
            return dr;
        }
        private DataRow CreateEmployeeDataRow(DataTable dt, string itemName, string shiftNo)
        {
            DataRow dr = dt.NewRow();

            dr["ItemName"] = itemName;
            dr["StandValue"] = "";
            dr["Freq"] = "";
            dr["ShiftNo"] = shiftNo;
            dr["RowCount"] = string.IsNullOrEmpty(shiftNo) ? 2 : 1;
            dr["GroupName"] = "Employee";
            return dr;
        }

        private string GetDataByDate(List<InpectItemDto> dataList, DateTime date, string shiftNo)
        {
            //InpectItemDto data = CloneNewData();
            DateTime sDate = date;
            DateTime eDate = date;

            string inputValue = "";

            if (shiftNo == "A")
            {
                sDate = date.AddHours(8);
                eDate = date.AddHours(20);
            }
            else if (shiftNo == "B")
            {
                sDate = date.AddHours(20);
                eDate = date.AddDays(1).AddHours(8);
            }
            else
            {
                sDate = date.AddHours(8);
                eDate = date.AddDays(1).AddHours(8);

            }

            inputValue = GetDataByDate(dataList, sDate, eDate);
            return inputValue;
        }

        private string GetDataByDate(List<InpectItemDto> dataList, DateTime sDate, DateTime eDate)
        {

            if (sDate > DateTime.Now)
            {
                return "";
            }
            string inputValue = "";
            // 取白、晚班时段内的任意一条点检数据
            InpectItemDto data = dataList.Find(p => p.CDATETIME_CREATED >= sDate && p.CDATETIME_CREATED < eDate && (p.CTASK_STATUS == 1 || p.CTASK_STATUS == 4));
            if (data != null)
            {
                inputValue = data.CINPUT_VALUE ?? "";
            }
            else
            {
                // 是否做异常处理
                data = dataList.Find(p => p.CDATETIME_CREATED >= sDate && p.CDATETIME_CREATED < eDate && p.CTASK_STATUS == 3);
                if (data != null)
                {
                    inputValue = "△";
                }
            }


            return inputValue;
        }
        /// <summary>
        /// 判断和获取每个月的点检结果值
        /// </summary>
        /// <param name="dataList">分组的数据集</param>
        /// <param name="month">月</param>
        /// <returns></returns>
        public string GetProductionDataByDate(List<InpectItemDto> dataList, int month)
        {
            string inputValue = "";
            //查找这个保养项目的月份检验值进行判断
            InpectItemDto data = dataList.Find(p => p.MONTHS == month && (p.CTASK_STATUS == 1 || p.CTASK_STATUS == 4));
            if (data != null)
            {
                inputValue = data.CINPUT_VALUE ?? "";
            }
            else
            {
                // 是否做异常处理
                data = dataList.Find(p => p.MONTHS == month && p.CTASK_STATUS == 3);
                if (data != null)
                {
                    inputValue = "△";
                }
            }
            return inputValue;
        }
        /// <summary>
        /// 判断和获取每个月的点检人、操作人
        /// </summary>
        /// <param name="dataList">分组的数据集</param>
        /// <param name="month">月</param>
        /// <returns></returns>
        public string[] GetProductionEmployeeDataByDate(List<InpectItemDto> dataList, int month)
        {
            //InpectItemDto data = CloneNewData();


            string[] tmpArr = new string[4] { "", "", "", "" };
            // 取白、晚班时段内的任意一条点检数据
            InpectItemDto data = dataList.Find(p => p.MONTHS == month);
            if (data != null)
            {
                if (data.CTASK_STATUS == 1 || data.CTASK_STATUS == 4)
                {
                    tmpArr[0] = string.IsNullOrEmpty(data.CEMPOLYEE_NAME) ? "" : data.CEMPOLYEE_NAME;
                }
                else if (data.CTASK_STATUS == 2)
                {
                    tmpArr[0] = "超时";
                }
                else if (data.CTASK_STATUS == 3)
                {
                    tmpArr[0] = "△";
                }
                tmpArr[1] = string.IsNullOrEmpty(data.CCHECK_USER) ? "" : data.CCHECK_USER;
                tmpArr[2] = string.IsNullOrEmpty(data.CIPQC_CHECK_USER) ? "" : data.CIPQC_CHECK_USER;
                //tmpArr[3] = data.CREMARK;
                tmpArr[3] = "";// 默认为空
            }


            return tmpArr;
        }
        private string[] GetEmployeeAndMemoByDate(List<InpectItemDto> dataList, DateTime date, string shiftNo)
        {
            //InpectItemDto data = CloneNewData();
            DateTime sDate = date;
            DateTime eDate = date;

            string[] tmpArr = new string[4] { "", "", "", "" };



            if (shiftNo == "A")
            {
                sDate = date.AddHours(8);
                eDate = date.AddHours(20);
            }
            else if (shiftNo == "B")
            {
                sDate = date.AddHours(20);
                eDate = date.AddDays(1).AddHours(8);
            }
            else
            {
                sDate = date.AddHours(8);
                eDate = date.AddDays(1).AddHours(8);

            }

            if (sDate > DateTime.Now)
            {
                // tmpArr[0] = "";
                //tmpArr[1] = "";
                //tmpArr[2] = "";
                return tmpArr;
            }
            // 取白、晚班时段内的任意一条点检数据
            InpectItemDto data = dataList.Find(p => p.CDATETIME_CREATED >= sDate && p.CDATETIME_CREATED < eDate);
            if (data != null)
            {
                if (data.CTASK_STATUS == 1 || data.CTASK_STATUS == 4)
                {
                    tmpArr[0] = string.IsNullOrEmpty(data.CEMPOLYEE_NAME) ? "" : data.CEMPOLYEE_NAME;
                }
                else if (data.CTASK_STATUS == 2)
                {
                    tmpArr[0] = "超时";
                }
                else if (data.CTASK_STATUS == 3)
                {
                    tmpArr[0] = "△";
                }
                tmpArr[1] = string.IsNullOrEmpty(data.CCHECK_USER) ? "" : data.CCHECK_USER;
                tmpArr[2] = string.IsNullOrEmpty(data.CIPQC_CHECK_USER) ? "" : data.CIPQC_CHECK_USER;
                //tmpArr[3] = data.CREMARK;
                tmpArr[3] = "";// 默认为空
            }


            return tmpArr;
        }

        private InpectItemDto CloneNewData(InpectItemDto dto, DateTime day, string shiftNo)
        {
            InpectItemDto data = new InpectItemDto
            {
                CCHECK_TIME = dto.CCHECK_TIME,
                CCHECK_USER = dto.CCHECK_USER,
                CDAY = day.Day,
                CEMPOLYEE_NAME = dto.CEMPOLYEE_NAME,
                CINPUT_VALUE = dto.CINPUT_VALUE,
                CITEM_FREQ = dto.CITEM_FREQ,
                CITEM_NAME = dto.CITEM_NAME,
                CSHIFT_DATE = day,
                CSHIFT_NO = shiftNo,
                CSTANDARD_VALUE = dto.CSTANDARD_VALUE,
                CTEMP_NAME = dto.CTEMP_NAME,
                CTEMP_NO = dto.CTEMP_NO
            };
            return data;
        }


        /// <summary>
        /// 表头
        /// </summary>
        /// <returns></returns>
        private DataTable CreateDataTable()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("Level");//级别
            dt.Columns.Add("Cycle");//周期（天）
            dt.Columns.Add("RowCount");//跨行数
            dt.Columns.Add("MaintenanceItems");//保养内容
            dt.Columns.Add("Standard");//基准
            dt.Columns.Add("Normal");//正常
            dt.Columns.Add("Abnormal");//异常
            dt.Columns.Add("ReplacePart");//更换配件
            dt.Columns.Add("AccessoriesModel");//配件型号
            dt.Columns.Add("Times");//保养时间

            dt.Columns.Add("CSEQ");//
            dt.Columns.Add("CITEM_NAME");//
            dt.Columns.Add("CITEM_DESC");//

            dt.Columns.Add("CSTANDARD_VALUE");//
            dt.Columns.Add("CABNORMITY");//
            dt.Columns.Add("CINPUT_VALUE");//

            dt.Columns.Add("CREMARK");//

            return dt;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private DataTable CreateDataTableByMonth()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("CWCName");
            dt.Columns.Add("ItemName");
            dt.Columns.Add("StandValue");
            dt.Columns.Add("Freq");
            dt.Columns.Add("ShiftNo");
            dt.Columns.Add("RowCount");


            for (int i = 1; i <= 12; i++)
            {
                dt.Columns.Add($"Month-{i}");
            }

            dt.Columns.Add("GroupName");
            dt.Columns.Add("Seq");

            return dt;
        }
        private DateTime[] GetTimesByFreq(string freq)
        {
            int count = int.Parse(freq.Substring(0, 1));
            string unit = freq.Substring(freq.Length - 1);

            if (unit == "班")
            {
                count = count * 2;
            }

            //DateTime[] times = new DateTime[count];
            List<DateTime> times = new List<DateTime>();
            DateTime sDate = DateTime.Today.AddHours(8);
            DateTime eDate = DateTime.Today.AddDays(1).AddHours(8);

            if (_shiftNo == "A")
            {
                eDate = DateTime.Today.AddHours(20);
            }

            if (_shiftNo == "B")
            {
                sDate = DateTime.Today.AddHours(20);
            }


            int hours = 24 / count;

            //int index = 0;
            while (sDate < eDate)
            {
                times.Add(sDate);
                sDate = sDate.AddHours(hours);

                //if (index >= count)
                //{
                //    break;
                //}
            }

            return times.ToArray();
        }

        private DateTime GetNextTime(string freq, DateTime thisTime)
        {
            System.Text.RegularExpressions.Match match = Regex.Match(freq, @"(\d+)次/(\d*)(\p{L}+)");
            int count = int.Parse(freq.Substring(0, 1));
            string unit = freq.Substring(freq.Length - 1);
            if (match.Success)
            {
                unit = match.Groups[3].Value;  // "月"、"年"

                // 如果第二个数字存在，则解析赋值
                if (!string.IsNullOrEmpty(match.Groups[2].Value))
                {
                    count = int.Parse(match.Groups[2].Value);
                }


            }


            //string unit = freq.Substring(freq.Length - 1);
            //int count = int.Parse(freq.Substring(0, 1));

            DateTime nextTime = DateTime.Today;

            // int month = thisTime.Month;
            int months = 3;
            if (unit == "年")
            {
                // 只能配置频率为1次/年、2次/年
                if (count == 1)
                {
                    //nextTime = new DateTime(thisTime.Year + 1, 1, 1);
                    months = 12;
                }
                else
                {
                    //nextTime = thisTime.AddMonths(6);
                    //if (nextTime.Month > 6)
                    //{
                    //    nextTime = new DateTime(thisTime.Year + 1, 6, 1);
                    //}
                    //else
                    //{
                    //    nextTime = new DateTime(thisTime.Year + 1, 1, 1);
                    //}
                    months = 6;
                }
                nextTime = thisTime.AddMonths(months);

            }
            else if (unit == "月")
            {


                nextTime = thisTime.AddMonths(count).AddDays(1);


            }
            else
            {
                nextTime = thisTime.AddMonths(3);

            }
            nextTime = nextTime.AddDays(-1);
            nextTime = new DateTime(nextTime.Year, nextTime.Month, nextTime.Day);


            return nextTime;

        }

    }
}
