using CI.Server.Plugins.UD.JYDZ.DTO;
using CI.Server.Plugins.UD.JYDZ.Models;
using MathNet.Numerics.Distributions;
using SqlSugar;
using System.Data;

namespace CI.Server.Plugins.UD.JYDZ.Domain
{
    public class ProductRepairDomain
    {
        public dynamic GetDictionaryList(SqlSugarClient db, string parent)
        {
            return db.Queryable<TBL_SYS_DICTIONARY>()
                .Where(a => a.CPARENT.Equals(parent))//.StartsWith(parent))//PRepair
                .OrderBy(c => new { c.CPARENT, c.CDATETIME_CREATED })
                .Select(b => new
                {
                    b.CPARENT,
                    b.CDIC_CODE,
                    b.CDIC_NAME
                })
                .ToList();
        }

        public dynamic GetBarcodeInfo(SqlSugarClient db,string barcode)
        {
            DataTable dt = new DataTable();
            SugarParameter param=new SugarParameter("@Barcode", barcode, System.Data.DbType.String, System.Data.ParameterDirection.Input, 50);


            dt = db.Ado.GetDataTable(@"
                select 
                CBarcode=CSCAN_BARCODE
                ,CItem_No=CItem_No
                ,CLotNo=Corder_No
                ,CBarCodeType='PNL'
                from TBL_SFC_PCB_PNL_TRANSFER(nolock)
                where CSCAN_BARCODE=@Barcode 
            ",
            param);

            if (dt.Rows.Count == 0)
            {
                dt = db.Ado.GetDataTable(@"
                    select 
                    CBarcode=CSCAN_BARCODE
                    ,CItem_No=CItem_No
                    ,CLotNo=Corder_No
                    ,CBarCodeType='PNL'
                    from TBL_SFC_PCB_PNL(nolock)
                    where CSCAN_BARCODE=@Barcode 
                ",
                param);

            }

            if(dt.Rows.Count==0)
            {
                dt = db.Ado.GetDataTable(@"
                    select 
                    CBarcode=CBARCODE
                    ,CItem_No=CITEM_NO
                    ,CLotNo=CLot_Id
                    ,CBarCodeType='SET'
                    from TBL_BD_LOT_BARCODE(nolock)
                    where CBARCODE=@Barcode
                ",
                param);
            }

            if(dt.Rows.Count>0)
            {
                return new
                {
                    CBarcode = dt.Rows[0]["CBarcode"].ToString(),
                    CItem_No = dt.Rows[0]["CItem_No"].ToString(),
                    CLotNo = dt.Rows[0]["CLotNo"].ToString(),
                    CBarCodeType = dt.Rows[0]["CBarCodeType"].ToString(),
                };
            }
            return null;
        }

        public List<ProductRepairBarcodeReadDto> GetBarcodeList(SqlSugarClient db,int nums,string machineNo)
        {
            List<ProductRepairBarcodeReadDto> list = null;

            DataTable productRepairDT = db.Ado.GetDataTable(
                @"
                    select 
                    maxTime=convert(varchar(19),isnull(max(CDATETIME_CREATED),dateadd(mi,-180,getdate())),120) 
                    from TBL_ProductRepair(nolock) 
                    where CMachineNo=@CMachineNo
                ",
                new SugarParameter("@CMachineNo", machineNo, System.Data.DbType.String, System.Data.ParameterDirection.Input, 50)
                );

            list = db.Ado.SqlQuery<ProductRepairBarcodeReadDto>(
                @$"
                    select * from (
	                    select top {(nums == 0 ? 100 : nums)}
	                    SortId=ROW_NUMBER() over(partition by CCONTENT order by CDATETIME_CREATED desc)
	                    ,PNL=CCONTENT
	                    ,PrNo=CITEM_No
	                    ,Ver=CITEM_VERSION
	                    ,LotNo=CORDER_NO
	                    ,ReadTime=convert(varchar(19),CDATETIME_CREATED,120)
	                    from TBL_SFC_PCB_PNL_LOG(nolock) 
	                    where CDATETIME_CREATED >=@FromTime
	                    and CDATETIME_CREATED <=GETDATE()
	                    and CMACHINE_NO=@MachineNo
                    ) t
                    where t.SortId=1
                    order by t.ReadTime
                ",
                new List<SugarParameter> { 
                    new SugarParameter("@MachineNo", machineNo, System.Data.DbType.String, System.Data.ParameterDirection.Input, 50),
                    new SugarParameter("@FromTime", productRepairDT.Rows[0]["maxTime"].ToString(), System.Data.DbType.String, System.Data.ParameterDirection.Input, 50)
                }).ToList();
            return list;
        }

        public void SaveProductRepair(SqlSugarClient db, TBL_ProductRepair dto)
        {
            db.Insertable(dto).ExecuteCommand();
        }

        public void SaveProductRepairBatch(SqlSugarClient db, List<TBL_ProductRepair> list)
        {
            //db.Insertable(list).ExecuteCommand();
            db.Fastest<TBL_ProductRepair>().BulkCopy(list);
        }
    }
}
