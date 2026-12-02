using CI.Server.Infrastructure;
using CI.Server.Plugins.Common.Common;
using CI.Server.Plugins.Common.Utils;
using CI.Server.Plugins.UD.JYDZ.Models;
using SqlSugar;
using System.Data;
using Yitter.IdGenerator;


namespace CI.Server.Plugins.UD.JYDZ.Domain
{
    public class EquipmentCheckDomain
    {
        FunctionResult result = new FunctionResult();

        public dynamic GetList(SqlSugarClient db, long pId)
        {
            try
            {
                result.Datas = db.Queryable<TB_EquipmentCheck>()
                    .Where(a => a.PID == pId)
                    .OrderByDescending(a => a.XYSJ)
                    .Select(s => new
                    {
                        s.CID,
                        s.FileName,
                        s.FilePath,
                        s.Status,
                        s.XYSJ,
                        s.CNAME_MODIFIED,
                        s.CDATETIME_MODIFIED,
                    }).ToList();
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        public dynamic Save(SqlSugarClient db, TB_EquipmentCheck dto,string userNo)
        {
            try
            {
                if(string.IsNullOrEmpty(dto.FileName))
                {
                    result.Success = false;
                    result.Content = "【文件名称】不能为空！";
                    return result;
                }

                if (string.IsNullOrEmpty(dto.XYSJ))
                {
                    result.Success = false;
                    result.Content = "【效验时间】不能为空！";
                    return result;
                }

                string userName = "";
                DataTable dt = new CommonDomain(db).GetUserInfo(userNo);
                if (dt.Rows.Count > 0)
                {
                    userName = dt.Rows[0]["CDISPLAY_NAME"].ToString();
                }
                dto.CID= YitIdHelper.NextId();
                dto.CUSER_CREATED = userNo;
                dto.CNAME_CREATED = userName;
                dto.CUSER_MODIFIED = userNo;
                dto.CNAME_MODIFIED = userName;
                db.Insertable(dto).ExecuteCommand();
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        public dynamic DownloadFiles(SqlSugarClient db, long id)
        {
            try
            {
                DataTable dt = db.Ado.GetDataTable($"select * from TB_EquipmentCheck(nolock) where CID={id}");
                if(dt.Rows.Count==0)
                {
                    result.Success = false;
                    result.Content = $"未找到ID号为【{id}】的记录！";
                    return result;
                }

                string path = $@"{FileHelper.GetRootPath()}\{dt.Rows[0]["FilePath"].ToString()}";
                if(!System.IO.File.Exists(path))
                {
                    result.Success = false;
                    result.Content = $"文件不存在！";
                    return result;
                }
                result.Datas = FileHelper.ReadFileToBase64(path);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        public dynamic Delete(SqlSugarClient db, long id)
        {
            try
            {
                db.Deleteable<TB_EquipmentCheck>()
                    .Where(d => d.CID == id)
                    .ExecuteCommand();
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }
    }
}
