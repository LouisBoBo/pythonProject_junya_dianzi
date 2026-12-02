using CI.Server.Plugins.BY.Maintenance.Models;
using Spire.Xls;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Bll
{

    // 自动导出检验数据
    public class AutoExportData
    {
        private SqlSugarClient _db;

        private ILogger _log;

        public AutoExportData(SqlSugarClient db, ILogger log)
        {
            _db = db;
            _log = log;
        }

        /// <summary>
        ///  取导出任务列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<ExportTaskDto>> GetExportTask()
        {
            string sql = @"select d.cwc_no as CWORKSHOP_NO,d.cwc_name as CWORKSHOP_NAME, c.CWC_NO ,c.CWC_NAME,c.cid as CWC_ID,
a.CTEMP_NO,a.CTEMP_NAME,b.CTEMP_ID,a.CREPORT_SHOW_KIND,e.CNAME 
from  TBL_EAM_EM_BY_TEMP_WC_LINK b 
inner join TBL_EAM_EM_TEMPLATE a on b.ctemp_id=a.cid 
inner join TBL_BD_WC c on b.cwc_id=c.cid 
inner join TBL_BD_WC d on c.cparent=d.cid 
left join TBL_SYS_TEMPLATE_CONFIG e on a.ctemp_name=e.cname 
order by d.cwc_name,c.cwc_name";

            List<ExportTaskDto> taskList = await _db.SqlQueryable<ExportTaskDto>(sql).ToListAsync();
            return taskList;
        }

        public void SaveDataToPDF(Stream fileStream, string path)
        {
            var ms = new MemoryStream();
            try
            {
                Workbook workbook = new Workbook();
                workbook.LoadFromStream(fileStream);
                workbook.SaveToStream(ms, FileFormat.PDF);
                if (File.Exists(path))
                {
                    // 存在相同文件，先删除
                    File.Delete(path);
                }
                workbook.SaveToFile(path);

                //ms.Seek(0, SeekOrigin.Begin);

            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                ms.Dispose();
            }

        }
        public void SaveDataToExcel(Stream fileStream, string path)
        {
            var ms = new MemoryStream();
            try
            {
                Workbook workbook = new Workbook();
                workbook.LoadFromStream(fileStream);
                workbook.SaveToStream(ms, FileFormat.Version2016);
                if (File.Exists(path))
                {
                    // 存在相同文件，先删除
                    File.Delete(path);
                }
                workbook.SaveToFile(path);

                //ms.Seek(0, SeekOrigin.Begin);

            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                ms.Dispose();
            }

        }
    }
}
