using SqlSugar;
using System.Data;

namespace CI.Server.Plugins.SFC.Utils
{
    public class SpQuery
    {
        /// <summary>
        /// 通过存储过程获取数据
        /// </summary>
        /// <param name="type"></param>
        /// <param name="orderNo"></param>
        /// <param name="db"></param>
        /// <returns></returns>
        public async Task<DataTable> QueryData(int type, string orderNo, ISqlSugarClient db)
        {
            try
            {
                var p0 = new SugarParameter("@orderNo", orderNo);//工单
                var p1 = new SugarParameter("@queryType", type); //--1生产记录、2品质检验、3化学实验室、4物料追溯、5设备点检、6关键参数
                var datas = await db.Ado.UseStoredProcedure().GetDataTableAsync("SP_SFC_QUERY_ALL_DATA", p0, p1);
                if (datas != null && datas.Rows.Count > 0)
                    return datas;
                else
                    return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
