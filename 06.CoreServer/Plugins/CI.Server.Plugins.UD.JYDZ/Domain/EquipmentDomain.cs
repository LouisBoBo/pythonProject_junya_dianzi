using CI.Server.Infrastructure;
using CI.Server.Plugins.Common.Common;
using CI.Server.Plugins.UD.JYDZ.DTO;
using CI.Server.Plugins.UD.JYDZ.Models;
using SqlSugar;
using System.Data;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Domain
{
    public class EquipmentDomain
    {
        FunctionResult result = new FunctionResult();

        public async Task<dynamic> GetList(SqlSugarClient db, string deptNo,string d001,string d002, string eName, int pageIndex, int pageSize)
        {
            try
            {
                RefAsync<int> totalCount = 0;
                result.Datas=await db.Queryable<TB_Equipment>()
                    .WhereIF(!string.IsNullOrEmpty(deptNo), b => b.DeptNo == deptNo)
                    .WhereIF(!string.IsNullOrEmpty(d001), b => b.D001 == d001)
                    .WhereIF(!string.IsNullOrEmpty(d002), b => b.D002 == d002)
                    .WhereIF(!string.IsNullOrEmpty(eName),a=>(a.EName.Contains(eName) || a.ENo==eName))
                    .OrderByDescending(a=>a.CDATETIME_CREATED)
                    .Select(s=>new
                    {
                        s.CID,
                        s.ENo,
                        s.EName,
                        s.Standards,
                        s.DeptName,
                        s.D001,
                        s.D001Name,
                        s.D002,
                        s.D002Name,
                        s.CNAME_MODIFIED,
                        s.CDATETIME_MODIFIED,
                    })
                    .ToPageListAsync(pageIndex, pageSize,totalCount);
                result.TotalRows = totalCount;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        #region EquipmentMeasure

        public async Task<dynamic> GetEquipmentMeasureList(SqlSugarClient db, string deptNo, string d001, string d002, string eName, int pageIndex, int pageSize)
        {
            try
            {
                RefAsync<int> totalCount = 0;
                result.Datas = await db.Queryable<TB_Equipment,TB_EquipmentMeasure>((a,b)=>
                new object[] { 
                    JoinType.Inner,a.CID==b.CID
                })
                    .WhereIF(!string.IsNullOrEmpty(deptNo), a => a.DeptNo == deptNo)
                    .WhereIF(!string.IsNullOrEmpty(d001), a => a.D001 == d001)
                    .WhereIF(!string.IsNullOrEmpty(d002), a => a.D002 == d002)
                    .WhereIF(!string.IsNullOrEmpty(eName), a => (a.EName.Contains(eName) || a.ENo == eName))
                    .OrderByDescending(a => a.CDATETIME_CREATED)
                    .Select((a,b) => new
                    {
                        a.CID
                        ,a.ENo
                        ,a.EName
                        ,a.Standards
                        ,a.DeptName
                        ,a.D001
                        ,a.D001Name
                        ,a.D002
                        ,a.D002Name
                        ,a.CNAME_MODIFIED
                        ,a.CDATETIME_MODIFIED
                        ,b.XZRQ
                        ,b.XCXZRQ
                        ,b.XZPL
                        ,AlarmFlag= ((DateTime.Parse(b.XCXZRQ) - DateTime.Now).Days <= b.AlarmDays && b.AlarmDays > 0) ? 1 : 0,
                    })
                    .ToPageListAsync(pageIndex, pageSize, totalCount);
                result.TotalRows = totalCount;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        public dynamic GetEquipmentMeasure(SqlSugarClient db,long Id,string eNo)
        {
            try
            {
                EquipmentMeasureDto dto = new EquipmentMeasureDto();
                if (Id > 0)
                {
                    dto.Equipment = db.Queryable<TB_Equipment>().Where(a => a.CID == Id).First();
                    dto.EquipmentMeasure = db.Queryable<TB_EquipmentMeasure>().Where(a => a.CID == Id).First();
                }
                else
                {
                    dto.Equipment = db.Queryable<TB_Equipment>().Where(a => a.ENo == eNo).First();
                    dto.EquipmentMeasure = db.Queryable<TB_EquipmentMeasure>().Where(a => a.CID == dto.Equipment.CID).First();
                }
                result.Datas = dto;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result ;
        }

        public dynamic SaveEquipmentMeasure(SqlSugarClient db, EquipmentMeasureDto dto,string userNo)
        {
            try
            {
                if (dto == null || dto.Equipment == null || dto.EquipmentMeasure == null)
                {
                    result.Success = false;
                    result.Content = "设备信息不能为空！";
                    return result;
                }

                if (string.IsNullOrEmpty(dto.Equipment.ENo) || string.IsNullOrEmpty(dto.Equipment.EName))
                {
                    result.Success = false;
                    result.Content = "设备编号和设备名称不能为空！";
                    return result;
                }

                string userName = "";
                DataTable dt = new CommonDomain(db).GetUserInfo(userNo);
                if (dt.Rows.Count > 0)
                {
                    userName= dt.Rows[0]["CDISPLAY_NAME"].ToString();
                }

                var rst = db.Ado.UseTran(() => {
                    if (dto.Equipment.CID == 0)
                    {
                        dto.Equipment.CID = YitIdHelper.NextId();
                        dto.Equipment.CUSER_CREATED = userNo;
                        dto.Equipment.CNAME_CREATED = userName;
                        dto.Equipment.CUSER_MODIFIED = userNo;
                        dto.Equipment.CNAME_MODIFIED = userName;
                        dto.EquipmentMeasure.CID = dto.Equipment.CID;
                        dto.EquipmentMeasure.CUSER_CREATED = userNo;
                        dto.EquipmentMeasure.CNAME_CREATED = userName;
                        dto.EquipmentMeasure.CUSER_MODIFIED = userNo;
                        dto.EquipmentMeasure.CNAME_MODIFIED = userName;
                        db.Insertable(dto.Equipment).ExecuteCommand();
                        db.Insertable(dto.EquipmentMeasure).ExecuteCommand();
                    }
                    else
                    {
                        var sql_1 = db.Updateable(dto.Equipment)
                        .UpdateColumns(a => new
                        {
                            a.EName,
                            a.Standards,
                            a.DeptNo,
                            a.DeptName,
                            a.PurchaseDate,
                            a.D001,
                            a.D001Name,
                            a.D002,
                            a.D002Name,
                            a.CUSER_MODIFIED,
                            a.CNAME_MODIFIED,
                            a.CDATETIME_MODIFIED,
                        })
                        .ReSetValue(b=>{
                            b.CUSER_MODIFIED = userNo;
                            b.CNAME_MODIFIED = userName;
                            b.CDATETIME_MODIFIED = DateTime.Now;
                        })
                       .Where(w => w.CID == dto.Equipment.CID)
                       .ExecuteCommand();
                       //.ToSqlString();

                        var sql_2 = db.Updateable(dto.EquipmentMeasure)
                        .IgnoreColumns(a => new
                        {
                            a.CID,
                            a.CDATETIME_CREATED,
                            a.CUSER_CREATED,
                            a.CNAME_CREATED,
                            a.CSTATE,
                            a.CINSTANCE_ID,
                            a.CROWREMARK,
                            a.CENTERPRISE_CODE,
                            a.CORG_CODE,
                        })
                        .ReSetValue(b => {
                            b.CUSER_MODIFIED = userNo;
                            b.CNAME_MODIFIED = userName;
                            b.CDATETIME_MODIFIED = DateTime.Now;
                        })
                       .Where(w => w.CID == dto.Equipment.CID)
                       .ExecuteCommand();
                       //.ToSqlString();
                    }
                });

                if (!rst.IsSuccess)
                {
                    result.Success = false;
                    result.Content = rst.ErrorMessage;
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }
        #endregion
    }
}
