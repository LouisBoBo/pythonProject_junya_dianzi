using Nest;
using Npgsql.Logging;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SixLabors.ImageSharp.PixelFormats;
using SQLitePCL;
using SqlSugar;
using System;
using System.Data;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.PCB.DefectiveProd.Bll
{
    /// <summary>
    /// 委托
    /// </summary>
    public class EntrustEmp
	{

        private SqlSugarClient _db;

        public EntrustEmp(SqlSugarClient db)
        {
            _db = db;
        }


		/// <summary>
		/// 新增委托
		/// </summary>
		/// <param name="model"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> AddEntrust(TBL_BD_EMP_ENTRUST model)
		{
			if (model.CID == 0)
			{
				model.CID = YitIdHelper.NextId();

				await _db.Insertable<TBL_BD_EMP_ENTRUST>(model).ExecuteCommandAsync();
			}
			else
			{
				await _db.Updateable<TBL_BD_EMP_ENTRUST>(model).UpdateColumns(
					p => new
					{
						p.CDATETIME_MODIFIED,
						p.CUSER_MODIFIED,
						p.CENTRUST_FROM,
						p.CENTRUST_TO,
						p.CSTATE,
					}).ExecuteCommandAsync();
			}
            return true;
        }

		/// <summary>
		/// 更新委托状态
		/// </summary>
		/// <param name="model"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public async Task<bool> UpdateEntrustStatus(TBL_BD_EMP_ENTRUST model)
		{
			await _db.Updateable<TBL_BD_EMP_ENTRUST>(model).UpdateColumns(
					p => new
					{
						p.CSTATE,
					}).ExecuteCommandAsync();
			return true;
		}

		/// <summary>
		/// 我的委托人列表
		/// </summary>
		/// <param name="loginName"></param>
		/// <returns></returns>
		public async Task<List<TBL_BD_EMP_ENTRUST>> EntrustEmpForMe(string loginName)
		{
			List<TBL_BD_EMP_ENTRUST> list = await _db.Queryable<TBL_BD_EMP_ENTRUST, TBL_SYS_USER, TBL_SYS_USER>((a, b, c) => a.CENTRUST_FROM == b.CUSER_NAME && a.CENTRUST_TO == c.CUSER_NAME)
				.Select((a, b, c) => new TBL_BD_EMP_ENTRUST
				{
					CID = SqlFunc.GetSelfAndAutoFill(a.CID),
					CENTRUST_FROM_REALNAME = b.CDISPLAY_NAME,
					CENTRUST_TO_REALNAME = c.CDISPLAY_NAME
				}).ToListAsync();	
			return list;
		}

		public async Task<List<TBL_BD_EMP_ENTRUST>> Search(SearchDto dto)
		{
			RefAsync<int> totalNumber = 0;
			List<TBL_BD_EMP_ENTRUST> list = await _db.Queryable<TBL_BD_EMP_ENTRUST, TBL_SYS_USER, TBL_SYS_USER>((a, b, c) => a.CENTRUST_FROM == b.CUSER_NAME && a.CENTRUST_TO == c.CUSER_NAME)
				.WhereIF(dto.SDate != null ,(a,b,c)=>a.CDATETIME_MODIFIED>=dto.SDate)
				.WhereIF(dto.EDate != null, (a, b, c) => a.CDATETIME_MODIFIED < ((DateTime)dto.EDate).AddDays(1))
				.WhereIF(!string.IsNullOrEmpty(dto.SearchKey),(a,b,c)=>b.CUSER_NAME.Contains(dto.SearchKey)
					|| b.CDISPLAY_NAME.Contains(dto.SearchKey) || c.CUSER_NAME.Contains(dto.SearchKey) || c.CDISPLAY_NAME.Contains(dto.SearchKey)
				)
				.Select((a, b, c) => new TBL_BD_EMP_ENTRUST
				{
					CID = SqlFunc.GetSelfAndAutoFill(a.CID),
					CENTRUST_FROM_REALNAME = b.CDISPLAY_NAME,
					CENTRUST_TO_REALNAME = c.CDISPLAY_NAME
				}).ToOffsetPageAsync(dto.PageIndex, dto.PageSize, totalNumber);

			dto.TotalRowCount = totalNumber;
			return list;
		}

    }
}
