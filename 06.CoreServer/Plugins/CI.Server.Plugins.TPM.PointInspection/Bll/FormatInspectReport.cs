using Elasticsearch.Net;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using Nest;
using NPOI.SS.Formula.Functions;
using SqlSugar;
using System.Data;
using System.Text.RegularExpressions;
using WorkflowCore.Services;

namespace CI.Server.Plugins.TPM.PointInspection
{
    public class FormatInspectReport
    {
        private SqlSugarClient _db;

        private ReportBaseInfo _reportInfo;

        private List<InpectItemDto> _inspectData = new List<InpectItemDto>();

        private string _shiftNo = "";// A:白班 B:晚班 为空，表示整天（不区分白晚班）

        public ReportBaseInfo ReportInfo
        { get { return _reportInfo; } }

        public List<InpectItemDto> InspectData
        { get { return _inspectData; } }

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

        //工艺确认
        private DataRow _gyCheckerRow1;

        private DataRow _gyCheckerRow2;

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
            DateTime sDate = DateTime.Parse($"{yyyymm}-01").AddHours(8);
            DateTime eDate = DateTime.Parse($"{yyyymm}-01").AddMonths(1).AddHours(8);

            DateTime startDate = DateTime.Parse($"{yyyymm}-01");
            DateTime endDate = startDate.AddMonths(1).AddDays(-1);

            //string sql = $@"SELECT DISTINCT a.CTASK_STAND_TIME_S as CDATETIME_CREATED,a2.CTEMP_NAME,a2.CNEED_PZ_CONFIRM ,a.CINSTANCE_ID
            //,c.CITEM_NAME ,c.CSTANDARD_VALUE,c.CITEM_FREQ ,a.CEMPOLYEE_NAME ,a.CTASK_STATUS,
            //ISNULL(d.CDISPLAY_NAME,'') AS CCHECK_USER,
            //ISNULL(f.CDISPLAY_NAME,'') AS CIPQC_CHECK_USER,
            //isnull(a2.CTEMP_VERSION,'') AS CTEMP_VERSION,
            //isnull(a.CREMARK,'') AS CREMARK,

            //CASE WHEN a.CCHECK_TIME='1900-01-01' then ''
            //	when a.CCHECK_TIME is null then ''
            //	else convert(varchar(16),a.CCHECK_TIME,120) end as CCHECK_TIME,
            //CASE WHEN e.CDATETIME_MODIFIED is null then ''
            //	else convert(varchar(16),e.CDATETIME_MODIFIED,120) end as CIPQC_CHECK_TIME,
            //a.CINSPECTION_TIME,b.CINPUT_VALUE,c.CSEQ
            // FROM dbo.TBL_EAM_PM_INSPECTION_H a
            //inner join TBL_EAM_PM_TEMPLATE a2 on a.CTEMP_NO=a2.CTEMP_NO
            //inner join dbo.TBL_EAM_PM_TEMPLATE_ITEMS c on a2.cid=c.ctemp_id
            //inner JOIN dbo.TBL_EAM_PM_INSPECTION_D b ON a.CID=b.CHID and c.citem_no=b.citem_no
            //LEFT JOIN dbo.TBL_SYS_USER d ON a.CCHECK_USER=d.CUSER_NAME
            //LEFT JOIN TBL_EAM_PM_INSPECTION_H_CHECK e on a.CID=e.CTASK_ID
            //LEFT JOIN dbo.TBL_SYS_USER f ON e.CUSER_MODIFIED=f.CUSER_NAME
            //WHERE a.CTEMP_NO='{templateNo}'
            //AND a.CTASK_STAND_TIME_S>='{sDate.ToString("yyyy-MM-dd HH:00")}'
            //AND a.CTASK_STAND_TIME_S<'{eDate.ToString("yyyy-MM-dd HH:00")}'
            //AND a.CWC_ID={deviceId}
            //order by c.CSEQ
            //";   //a.CTASK_STATUS !=0 AND

            string sql = $"exec SP_EAM_INSPECT_MONTH_REPORT '{templateNo}',{deviceId},'{sDate.ToString("yyyy-MM-dd HH:00")}','{eDate.ToString("yyyy-MM-dd HH:00")}'";

            List<InpectItemDto> list = await _db.SqlQueryable<InpectItemDto>(sql).ToListAsync();

            // 1.按项目分组
            // 2.逐个项目，输出每天的的点检数据

            _reportInfo = new ReportBaseInfo();
            _inspectData = list;

            _addEmployee = true;

            DataTable dt = CreateDataTable();

            if (list.Count == 0)
                return dt;

            InpectItemDto groupItem = new InpectItemDto();

            var groupList = list.GroupBy(p => new
            {
                p.CITEM_NAME,
                p.CITEM_FREQ,
                p.CFREQ_DESC,
                p.CSTANDARD_VALUE,
                p.CSEQ
            }).OrderBy(g => g.Key.CSEQ);

            // 点检人数据行
            _inspectorRow1 = CreateEmployeeDataRow(dt, "操作员签名", "A");
            _inspectorRow2 = CreateEmployeeDataRow(dt, "操作员签名", "B");

            // 核查人数据行
            _checkerRow1 = CreateEmployeeDataRow(dt, "确认人签名", "A");
            _checkerRow2 = CreateEmployeeDataRow(dt, "确认人签名", "B");

            // 核查人数据行
            _ipqcCheckerRow1 = CreateEmployeeDataRow(dt, "品质部签名", "A");
            _ipqcCheckerRow2 = CreateEmployeeDataRow(dt, "品质部签名", "B");

            // 核查人数据行
            _gyCheckerRow1 = CreateEmployeeDataRow(dt, "工艺部签名", "A");
            _gyCheckerRow2 = CreateEmployeeDataRow(dt, "工艺部签名", "B");

            // 备注数据行
            _memoRow1 = CreateEmployeeDataRow(dt, "备注", "A");
            _memoRow2 = CreateEmployeeDataRow(dt, "备注", "B");

            // 项目序号
            int itemIndex = 1;

            foreach (var group in groupList)
            {
                groupItem.CITEM_NAME = group.Key.CITEM_NAME;
                groupItem.CSTANDARD_VALUE = group.Key.CSTANDARD_VALUE;
                groupItem.CITEM_FREQ = group.Key.CITEM_FREQ;
                groupItem.CFREQ_DESC = group.Key.CFREQ_DESC;
                MakeDataIntoTable(dt, groupItem, group.OrderBy(p => p.CTASK_STATUS).ToList(), startDate, endDate, deviceId, templateNo, itemIndex);
                itemIndex++;
            }

            if (_shiftNo == "A" || string.IsNullOrEmpty(_shiftNo))
            {
                dt.Rows.Add(_inspectorRow1);
                dt.Rows.Add(_checkerRow1);
                if (list[0].CNEED_PZ_CONFIRM == 1)
                {
                    dt.Rows.Add(_ipqcCheckerRow1);
                }
                //新增工艺
                if (list[0].CNEED_GY_CONFIRM == 1)
                {
                    dt.Rows.Add(_gyCheckerRow1);
                }
                // 新增备注
                dt.Rows.Add(_memoRow1);
            }
            if (_shiftNo == "B" || string.IsNullOrEmpty(_shiftNo))
            {
                dt.Rows.Add(_inspectorRow2);

                dt.Rows.Add(_checkerRow2);
                if (list[0].CNEED_PZ_CONFIRM == 1)
                {
                    dt.Rows.Add(_ipqcCheckerRow2);
                }
                //新增工艺
                if (list[0].CNEED_GY_CONFIRM == 1)
                {
                    dt.Rows.Add(_gyCheckerRow2);
                }
                // 新增备注
                dt.Rows.Add(_memoRow2);
            }

            SetReportBaseInfo(list[0], yyyymm, deviceId);
            return dt;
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
                p.WORK_SHOP,
                p.CWC_NO,
                p.CLINE_NO,
                p.CSEQ//顺序
            }).OrderBy(g => g.Key.CSEQ);

            // 点检人数据行
            _inspectorRow1 = CreateBaseDataRow(dt, "操作员签名", "A", list[0], yyyy.ToString());
            //_inspectorRow2 = CreateEmployeeDataRow(dt, "操作员签名", "B");

            // 核查人数据行
            _checkerRow1 = CreateBaseDataRow(dt, "确认人签名", "A", list[0], yyyy.ToString());
            //_checkerRow2 = CreateEmployeeDataRow(dt, "确认人签名", "B");

            // 核查人数据行
            _ipqcCheckerRow1 = CreateBaseDataRow(dt, "品质部签名", "A", list[0], yyyy.ToString());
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
                groupItem.WORK_SHOP = group.Key.WORK_SHOP;
                groupItem.CWC_NO = group.Key.CWC_NO;
                groupItem.CLINE_NO = group.Key.CLINE_NO;
                BuildProductionDataTable(dt, groupItem, group.OrderBy(p => p.CTASK_STATUS).ToList(), yyyy.ToString());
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

            // SetReportBaseInfo(list[0], yyyy.ToString(), deviceId);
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

            //通过时间的限制没有找到数据时，去掉时间限制进行查询
            if (data == null)
            {
                string sql2 = $@"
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
    AND a.CINSPECTION_TIME < '{eDate}'
    AND a.CWC_ID = {deviceId}
ORDER BY
    a.cid DESC";
                var data2 = _db.SqlQueryable<InpectItemDto>(sql2).First();
                return data2;
            }
            else
            {
                return data;
            }
        }

        private void SetReportBaseInfo(InpectItemDto dto, string yyyymm, long deviceId)
        {
            string templateName = dto.CTEMP_NAME;

            int pot = templateName.IndexOf(" ");

            //string templateNo= dto.CINSTANCE_ID;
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
            _reportInfo.TemplateNo = dto.CTEMP_VERSION;//有下角的模板版本号
            pot = pot < 0 ? 0 : pot;
            _reportInfo.TemplateName = templateName.Substring(pot, templateName.Length - pot).Trim();
            _reportInfo.ProcessName = dto.WORK_SHOP;
            _reportInfo.DeviceNo = dto.CLINE_NO;// 线别
            _reportInfo.DeviceName = dto.CWC_NAME;
            _reportInfo.YYYYMM = yyyymm;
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
            else if (groupItem.CITEM_FREQ == "10次/月")
            {
                MakeDataIntoTableMoonTurningDay(dt, groupItem, dataList, sDate, eDate, _addEmployee, itemIndex);
            }
            else if (ShowKind == 1 && (groupItem.CITEM_FREQ.EndsWith("年") || groupItem.CITEM_FREQ.EndsWith("季") || (groupItem.CITEM_FREQ.EndsWith("月") && count == 1)))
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
        /// 构建生产部设备点检月保养报表
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="groupItem"></param>
        /// <param name="dataList"></param>
        /// <param name="yyyy">年</param>
        private void BuildProductionDataTable(DataTable dt, InpectItemDto groupItem, List<InpectItemDto> dataList, string yyyy)
        {
            int count = int.Parse(groupItem.CITEM_FREQ.Substring(0, 1));
            if (groupItem.CITEM_FREQ.EndsWith("年") || groupItem.CITEM_FREQ.EndsWith("季") || (groupItem.CITEM_FREQ.EndsWith("月") && count == 1))
            {
                //获取处理好的数据集
                BuildDataIntoTableByTimes(dt, groupItem, dataList, _addEmployee, yyyy);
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

            string[] tmpArr = new string[] { "", "", "", "", "" };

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
                    if (groupItem.CITEM_FREQ.Contains("次/月") || groupItem.CITEM_FREQ.Contains("次/周"))
                    {
                        // 不区分白晚班(按点检时间进行筛选处理)
                        inputValue = GetDataByDate(dataList, sDate, "/", true);
                    }
                    else
                    {
                        // 不区分白晚班
                        inputValue = GetDataByDate(dataList, sDate, "/", false);
                    }

                    dr3[colStartIndex] = inputValue;
                }

                if (addEmployee)
                {
                    // A班点检人、核查人、备注
                    if (_shiftNo == "A" || string.IsNullOrEmpty(_shiftNo))
                    {
                        tmpArr = GetEmployeeAndMemoByDate(dataList, sDate, "A");
                        _inspectorRow1[colStartIndex] = string.IsNullOrEmpty(_inspectorRow1[colStartIndex].ToString()) ? tmpArr[0] : _inspectorRow1[colStartIndex].ToString();
                        _checkerRow1[colStartIndex] = string.IsNullOrEmpty(_checkerRow1[colStartIndex].ToString()) ? tmpArr[1] : _checkerRow1[colStartIndex].ToString();
                        _ipqcCheckerRow1[colStartIndex] = string.IsNullOrEmpty(_ipqcCheckerRow1[colStartIndex].ToString()) ? tmpArr[2] : _ipqcCheckerRow1[colStartIndex].ToString();
                        _memoRow1[colStartIndex] = string.IsNullOrEmpty(_memoRow1[colStartIndex].ToString()) ? tmpArr[3] : _memoRow1[colStartIndex].ToString();
                        _gyCheckerRow1[colStartIndex] = string.IsNullOrEmpty(_gyCheckerRow1[colStartIndex].ToString()) ? tmpArr[4] : _gyCheckerRow1[colStartIndex].ToString();
                    }

                    // B班点检人、核查人、备注
                    if (_shiftNo == "B" || string.IsNullOrEmpty(_shiftNo))
                    {
                        tmpArr = GetEmployeeAndMemoByDate(dataList, sDate, "B");
                        _inspectorRow2[colStartIndex] = string.IsNullOrEmpty(_inspectorRow2[colStartIndex].ToString()) ? tmpArr[0] : _inspectorRow2[colStartIndex].ToString();
                        _checkerRow2[colStartIndex] = string.IsNullOrEmpty(_checkerRow2[colStartIndex].ToString()) ? tmpArr[1] : _checkerRow2[colStartIndex].ToString();
                        _ipqcCheckerRow2[colStartIndex] = string.IsNullOrEmpty(_ipqcCheckerRow2[colStartIndex].ToString()) ? tmpArr[2] : _ipqcCheckerRow2[colStartIndex].ToString();
                        _memoRow2[colStartIndex] = string.IsNullOrEmpty(_memoRow2[colStartIndex].ToString()) ? tmpArr[3] : _memoRow2[colStartIndex].ToString();
                        _gyCheckerRow2[colStartIndex] = string.IsNullOrEmpty(_gyCheckerRow2[colStartIndex].ToString()) ? tmpArr[4] : _gyCheckerRow2[colStartIndex].ToString();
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
        /// 1次N天的频率生成数据
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="groupItem"></param>
        /// <param name="dataList"></param>
        /// <param name="sDate"></param>
        /// <param name="eDate"></param>
        /// <param name="addEmployee"></param>
        /// <param name="itemIndex">间隔天数</param>
        private void MakeDataIntoTableMoonTurningDay(DataTable dt, InpectItemDto groupItem, List<InpectItemDto> dataList, DateTime sDate, DateTime eDate, bool addEmployee, int itemIndex)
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
            string[] tmpArr = new string[] { "", "", "", "", "" };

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
                    inputValue = GetDataByDate(dataList, sDate, "/", true);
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
                        _gyCheckerRow1[colStartIndex] = tmpArr[4];
                    }

                    // B班点检人、核查人、备注
                    if (_shiftNo == "B" || string.IsNullOrEmpty(_shiftNo))
                    {
                        tmpArr = GetEmployeeAndMemoByDate(dataList, sDate, "B");
                        _inspectorRow2[colStartIndex] = tmpArr[0];
                        _checkerRow2[colStartIndex] = tmpArr[1];
                        _ipqcCheckerRow2[colStartIndex] = tmpArr[2];
                        _memoRow2[colStartIndex] = tmpArr[3];
                        _gyCheckerRow2[colStartIndex] = tmpArr[4];
                    }
                }
                colStartIndex += 1;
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

            int speriodHour = (int)(24 / times.Length);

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

                    //一班多次的任务，最后一次任务检索的时间范围要固定规定的H，
                    //例如：1次/4H常规的计算时间跨度最后一次任务检索时间跨度不能为计算得出的，必须为1次/4H中的4，否则会取错值，会取到下一天的点检任务数据
                    if (groupItem.CFREQ_DESC == "1次/4H" && i == 2)
                    {
                        speriodHour = 4;
                    }
                    if (groupItem.CFREQ_DESC == "1次/6H" && i == 1)
                    {
                        speriodHour = 6;
                    }
                    if (groupItem.CFREQ_DESC == "1次/2H" && i == 5)
                    {
                        speriodHour = 2;
                    }
                    inputValue = GetDataByDate(dataList, tmpDate, tmpDate.AddHours(speriodHour), false);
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
        /// 构建生成点检月保养的数据表
        /// </summary>
        /// <param name="dt">新的DataTable</param>
        /// <param name="groupItem">分组的数据</param>
        /// <param name="dataList"></param>
        private void BuildDataIntoTableByTimes(DataTable dt, InpectItemDto groupItem, List<InpectItemDto> dataList, bool addEmployee, string yyyy)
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
                    if (!tmpArr[0].IsNullOrEmpty())
                    {
                        _inspectorRow1[colStartIndex] = tmpArr[0];
                    }

                    _checkerRow1[colStartIndex] = string.IsNullOrEmpty(_checkerRow1[colStartIndex].ToString()) ? tmpArr[1] : _checkerRow1[colStartIndex].ToString();
                    _ipqcCheckerRow1[colStartIndex] = string.IsNullOrEmpty(_ipqcCheckerRow1[colStartIndex].ToString()) ? tmpArr[2] : _ipqcCheckerRow1[colStartIndex].ToString();
                    //_checkerRow1[colStartIndex] = tmpArr[1];
                    //_ipqcCheckerRow1[colStartIndex] = tmpArr[2];
                    // _memoRow1[colStartIndex] = tmpArr[3];
                }
                colStartIndex++;
                sMonth++;
            }
            dr["ProcessName"] = groupItem.WORK_SHOP;
            dr["DeviceName"] = groupItem.CWC_NAME;
            dr["DeviceNo"] = groupItem.CLINE_NO;
            dr["Year"] = yyyy;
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

        /// <summary>
        /// 点检导出的操作人、确认人、品质部签名列数据
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="itemName"></param>
        /// <param name="shiftNo"></param>
        /// <returns></returns>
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

        /// <summary>
        /// 设备月保养点检导出的操作人、确认人、品质部签名列等数据
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="itemName"></param>
        /// <param name="shiftNo"></param>
        /// <param name="dto"></param>
        /// <param name="yyyy"></param>
        /// <returns></returns>
        private DataRow CreateBaseDataRow(DataTable dt, string itemName, string shiftNo, InpectItemDto dto, string yyyy)
        {
            DataRow dr = dt.NewRow();

            dr["ItemName"] = itemName;
            dr["StandValue"] = "";
            dr["Freq"] = "";
            dr["ShiftNo"] = shiftNo;
            dr["RowCount"] = string.IsNullOrEmpty(shiftNo) ? 2 : 1;
            dr["GroupName"] = "Employee";
            dr["ProcessName"] = dto.WORK_SHOP;
            dr["DeviceName"] = dto.CWC_NAME;
            dr["DeviceNo"] = dto.CLINE_NO;
            dr["Year"] = yyyy;
            return dr;
        }

        private string GetDataByDate(List<InpectItemDto> dataList, DateTime date, string shiftNo, bool inspection_time = false, int dayCount = 1)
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
                eDate = date.AddDays(dayCount).AddHours(8);
            }

            inputValue = GetDataByDate(dataList, sDate, eDate, inspection_time);
            return inputValue;
        }

        private string GetDataByDate(List<InpectItemDto> dataList, DateTime sDate, DateTime eDate, bool inspection_time)
        {
            if (sDate > DateTime.Now)
            {
                return "";
            }
            string inputValue = "";
            InpectItemDto data = null;
            // 取白、晚班时段内的任意一条点检数据
            if (inspection_time)
            {
                //按点检时间处理
                data = dataList.Find(p => p.CINSPECTION_TIME >= sDate && p.CINSPECTION_TIME < eDate && (p.CTASK_STATUS == 1 || p.CTASK_STATUS == 4));
            }
            else
            {
                //按创建时间处理
                data = dataList.Find(p => p.CDATETIME_CREATED >= sDate && p.CDATETIME_CREATED < eDate && (p.CTASK_STATUS == 1 || p.CTASK_STATUS == 4));
            }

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

            string[] tmpArr = new string[5] { "", "", "", "", "" };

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
                tmpArr[4] = string.IsNullOrEmpty(data.CGY_CHECK_USER) ? "" : data.CGY_CHECK_USER;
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
        ///
        /// </summary>
        /// <returns></returns>
        private DataTable CreateDataTable()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("ItemName");
            dt.Columns.Add("StandValue");
            dt.Columns.Add("Freq");
            dt.Columns.Add("ShiftNo");
            dt.Columns.Add("RowCount");

            for (int i = 1; i <= 31; i++)
            {
                dt.Columns.Add($"Day-{i}");
            }

            dt.Columns.Add("GroupName");
            dt.Columns.Add("Seq");

            return dt;
        }

        /// <summary>
        /// 设备点检月保养导出表结构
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
            dt.Columns.Add("ProcessName");
            dt.Columns.Add("DeviceName");
            dt.Columns.Add("DeviceNo");
            dt.Columns.Add("Year");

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

            int hours = (int)(24 / count);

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