using CI.Server.Plugins.UD.JYDZ.DTO;
using SqlSugar;
using System.Data;

namespace CI.Server.Plugins.UD.JYDZ.Domain
{
    public class ERPDomain
    {
        /// <summary>
        /// 获取产品全局参数
        /// </summary>
        /// <param name="db"></param>
        /// <param name="partID"></param>
        /// <returns></returns>
        public List<ERPParamDto> GetPartGloableParam(SqlSugarClient db, string partID)
        {
            var lstGlobalParam = db.Ado.SqlQuery<ERPParamDto>(
                        @"
                            select  
                            PId=B.Rkey
                            ,ParamId=C.RKEY
                            ,ParamName=C.PARAMETER_DESC
                            ,ParamValue=B.PARAMETER_VALUE
                            ,ParamUnit=E.UNIT_NAME
                            from Data0025(nolock) A
                            inner join Data0279(nolock) B on B.SOURCE_PTR=A.RKEY
                            inner join Data0278(nolock) C on C.RKEY=B.PARAMETER_PTR
                            left join Data0002(nolock) E on E.RKEY=C.UNIT_PTR --单位
                            where
                            A.RKEY=@PartId
                            order by C.PARAMETER_DESC
                        ",
                        new List<SugarParameter> {
                            new SugarParameter("@PartId", partID, System.Data.DbType.String, System.Data.ParameterDirection.Input, 10)
                        });
            return lstGlobalParam;
        }

        /// <summary>
        /// 获取ERP中Lot的产品信息
        /// </summary>
        /// <param name="LotNo">Lot单号</param>
        /// <returns></returns>
        public ERPProductDto GetLotProduct(SqlSugarClient db, string lotNo)
        {
            ERPProductDto dto = null;
            try
            {
                dto = db.Ado.SqlQuerySingle<ERPProductDto>(
                    @"
                        select 
                        LotNo=A.WORK_ORDER_NUMBER, --Lot号
                        PNLCount=A.PANELS, --PNL数量
                        SETCount=A.SETS_QTY, --SET数量
                        PCSCount=A.QUAN_SCH, --PCS数量
                        PartId=B.RKEY, --部件Id
                        PartNo=B.MANU_PART_NUMBER, --部件编号
                        PrId=C.RKEY, --产品Id
                        PrNo=C.CUSTOMER_PART_NUMBER, --产品编号
                        Ver=C.CP_REV --版本型号
                        from Data0006(nolock) A --工单
                        inner join Data0025(nolock) B on A.BOM_PTR = B.RKEY  --部件
                        inner join Data0050(nolock) C on B.ANCESTOR_PTR = C.RKEY  --产品
                        where A.WORK_ORDER_NUMBER = @LotNo
                    ",
                    new List<SugarParameter> {
                        new SugarParameter("@LotNo", lotNo, System.Data.DbType.String, System.Data.ParameterDirection.Input, 50)
                    });
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dto;
        }

        /// <summary>
        /// 获取ERP中Lot的当前工序
        /// </summary>
        /// <param name="LotNo">Lot号</param>
        /// <returns></returns>
        public ERPProcessDto GetLotCurProcess(SqlSugarClient db, string lotNo)
        {
            ERPProcessDto dto = null;
            try
            {
                dto = db.Ado.SqlQuerySingle<ERPProcessDto>(
                    @"
                        select
                        LotNo=A.WORK_ORDER_NUMBER --Lot号
                        ,PrNo=B.MANU_PART_NUMBER --产品(部件)编号
                        ,PNo=D.RKEY --工序编号
                        ,PName=D.DEPT_NAME --工序名称
                        ,PId=C.RKEY --工序配置ID
                        ,SortId=C.STEP_NUMBER --工序顺序
                        --,CurPNo=E.FLOW_NO
                        --,CurSortId=E.STEP
                        from Data0006(nolock) A --工单
                        inner join Data0025(nolock) B on B.RKEY=A.BOM_PTR --部件
                        inner join Data0038(nolock) C on C.SOURCE_PTR=B.RKEY --部件流程
                        inner join Data0034(nolock) D on D.RKEY=C.DEPT_PTR --部门（工序）
                        left join Data0056(nolock) E on E.WO_PTR=A.RKEY --在制品
                        where A.WORK_ORDER_NUMBER=@LotNo
                        and C.FLOW_NO=0
                        and C.STEP_NUMBER=E.STEP 
                        order by C.STEP_NUMBER
                    ",
                    new List<SugarParameter> {
                        new SugarParameter("@LotNo", lotNo, System.Data.DbType.String, System.Data.ParameterDirection.Input, 50)
                    });
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dto;
        }

        /// <summary>
        /// 获取ERP中Lot的对应所有工序
        /// </summary>
        /// <param name="LotNo">Lot号</param>
        /// <returns></returns>
        public List<ERPProcessDto> GetLotProcessList(SqlSugarClient db, string lotNo)
        {
            List<ERPProcessDto> processList = null;
            try
            {
                processList = db.Ado.SqlQuery<ERPProcessDto>(
                    @"
                        select
                        LotNo=A.WORK_ORDER_NUMBER --Lot号
                        ,PrNo=B.MANU_PART_NUMBER --产品(部件)编号
                        ,PNo=D.RKEY --工序编号
                        ,PName=D.DEPT_NAME --工序名称
                        ,PId=C.RKEY --工序配置ID
                        ,SortId=C.STEP_NUMBER --工序顺序
                        from Data0006(nolock) A --工单
                        inner join Data0025(nolock) B on B.RKEY=A.BOM_PTR --部件
                        inner join Data0038(nolock) C on C.SOURCE_PTR=B.RKEY --部件流程
                        inner join Data0034(nolock) D on D.RKEY=C.DEPT_PTR --部门（工序）
                        left join Data0056(nolock) E on E.WO_PTR=A.RKEY --在制品
                        where A.WORK_ORDER_NUMBER = @LotNo
                        and C.FLOW_NO=0
                        order by C.STEP_NUMBER
                    ",
                    new List<SugarParameter> {
                        new SugarParameter("@LotNo", lotNo, System.Data.DbType.String, System.Data.ParameterDirection.Input, 50)
                    });
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return processList;
        }

        /// <summary>
        /// 获取Lot工序的参数信息
        /// </summary>
        /// <param name="db"></param>
        /// <param name="lotNo"></param>
        /// <returns></returns>
        public ERPMIDto GetLotProcessParamList(SqlSugarClient db, string lotNo)
        {
            ERPMIDto mi = null;
            try
            {
                var pro = GetLotProduct(db, lotNo);
                if (pro != null && !string.IsNullOrEmpty(pro.PrNo))
                {
                    mi = db.Ado.SqlQuerySingle<ERPMIDto>(
                        @"
                            select
                            PrNo=A.CUSTOMER_PART_NUMBER
                            ,Ver=A.CP_REV
                            ,Layers=A.LAYERS
                            ,BasicRequest=A.mat_tp
                            ,ProcessType=A.eng_tp
                            ,TestRequest=A.etest_tp
                            ,MoldingMethod=A.cnc_tp
                            ,ReportAttachment=A.ANALYSIS_CODE_5
                            ,SolderMaskColor=A.SM_COLOR
                            ,CharacterColor=A.CM_COLOR
                            ,ProductThickness=A.FG_THICK
                            ,OuterThickness=A.outer_oz
                            ,InnerThickness=A.inner_oz
                            ,ForkSetQty=A.set_accbad_qty
                            ,PackageRequest=A.ANALYSIS_CODE_2
                            --,提供确认书=A.ANALYSIS_CODE_3
                            --,提供出货报告=A.ANALYSIS_CODE_4
                            ,DeliveryForm=cast(A.set_x_qty as varchar)+' X '+cast(A.set_y_qty as varchar)
                            ,DeliverySize=cast(a.set_lngth as varchar)+' X '+cast(A.set_width as varchar)
                            ,PCSSheet=A.usheet
                            from Data0050(nolock) A
                            where A.CUSTOMER_PART_NUMBER=@PrNo
                            and A.CP_REV=@Ver
                        ",
                        new List<SugarParameter> {
                            new SugarParameter("@PrNo", pro.PrNo, System.Data.DbType.String, System.Data.ParameterDirection.Input, 50),
                            new SugarParameter("@Ver", pro.Ver, System.Data.DbType.String, System.Data.ParameterDirection.Input, 5)
                                });
                    mi.PrPartNo = pro.PartNo;

                    mi.ProcessList = db.Ado.SqlQuery<ERPProcessDetailDto>(
                        @"
                            select
                            PId=B.Rkey,B.DEPT_PTR
                            ,PNo=C.DEPT_CODE
                            ,PName=C.DEPT_NAME
                            ,Remark=B.DEF_ROUT_INST
                            from Data0025(nolock) A --产品部件
                            inner join Data0038(nolock) B on B.SOURCE_PTR=A.RKEY --部件工序流程
                            left join Data0034(nolock) C on C.RKEY=B.DEPT_PTR --部门(工序)
                            where A.RKEY=@PartId
                            and B.FLOW_NO=0
                            order by B.STEP_NUMBER
                        ",
                        new List<SugarParameter> {
                            new SugarParameter("@PartId", pro.PartId, System.Data.DbType.String, System.Data.ParameterDirection.Input, 10)
                        });

                    List<ERPParamDto> paramList = db.Ado.SqlQuery<ERPParamDto>(
                        @"
                            select
                            PId=B.Rkey
                            ,ParamId=D.RKEY
                            ,ParamName=D.PARAMETER_DESC
                            ,ParamValue=C.PARAMETER_VALUE
                            ,ParamUnit=E.UNIT_NAME
                            from Data0025(nolock) A --产品部件
                            inner join Data0038(nolock) B on B.SOURCE_PTR=A.RKEY --部件工序流程
                            inner join Data0494(nolock) C on C.ROUTE_STEP_PTR=B.RKEY --产品部件工序流程参数值
                            left join Data0278(nolock) D on D.RKEY=C.PARAMETER_PTR --工程参数
                            left join Data0002(nolock) E on E.RKEY=D.UNIT_PTR --单位
                            where A.RKEY=@PartId
                            and B.FLOW_NO=0
                            order by B.STEP_NUMBER,C.Rkey
                        ",
                        new List<SugarParameter> {
                            new SugarParameter("@PartId", pro.PartId, System.Data.DbType.String, System.Data.ParameterDirection.Input, 10)
                        });
                    if (paramList.Any() && mi.ProcessList.Any())
                    {
                        mi.ProcessList.ForEach(p =>
                        {
                            p.ParamList = paramList.Where(a => a.PId == p.PId).ToList();
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return mi;
        }

        /// <summary>
        /// 获取ERP中Lot的当前产品信息及当前工序
        /// </summary>
        /// <param name="LotNo">Lot单号</param>
        /// <returns></returns>
        public ERPProductDto GetLotProductAndCurProcess(SqlSugarClient db, string lotNo)
        {
            ERPProductDto dto = null;
            try
            {
                dto = new ERPDomain().GetLotProduct(db, lotNo);
                if (dto != null && !string.IsNullOrEmpty(dto.PrNo))
                {
                    ERPProcessDto process = new ERPDomain().GetLotCurProcess(db, lotNo);
                    if (process != null && !string.IsNullOrEmpty(process.PrNo))
                    {
                        dto.PNo = process.PNo;
                        dto.PName = process.PName;
                        dto.PId = process.PId;
                        dto.SortId = process.SortId;
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dto;
        }

        /// <summary>
        /// 查询ERP中MI
        /// </summary>
        /// <param name="lotNo">Lot单号</param>
        /// <returns></returns>
        public ERPMIDto GetMI(SqlSugarClient db, string lotNo)
        {
            ERPMIDto mi = null;
            try
            {
                var pro = GetLotProduct(db, lotNo);
                if (pro != null && !string.IsNullOrEmpty(pro.PrNo))
                {
                    mi = db.Ado.SqlQuerySingle<ERPMIDto>(
                        @"
                            select
                            PrNo=A.CUSTOMER_PART_NUMBER
                            ,Ver=A.CP_REV
                            ,Layers=A.LAYERS
                            ,BasicRequest=A.mat_tp
                            ,ProcessType=A.eng_tp
                            ,TestRequest=A.etest_tp
                            ,MoldingMethod=A.cnc_tp
                            ,ReportAttachment=A.ANALYSIS_CODE_5
                            ,SolderMaskColor=A.SM_COLOR
                            ,CharacterColor=A.CM_COLOR
                            ,ProductThickness=A.FG_THICK
                            ,OuterThickness=A.outer_oz
                            ,InnerThickness=A.inner_oz
                            ,ForkSetQty=A.set_accbad_qty
                            ,PackageRequest=A.ANALYSIS_CODE_2
                            --,提供确认书=A.ANALYSIS_CODE_3
                            --,提供出货报告=A.ANALYSIS_CODE_4
                            ,DeliveryForm=cast(A.set_x_qty as varchar)+' X '+cast(A.set_y_qty as varchar)
                            ,DeliverySize=cast(a.set_lngth as varchar)+' X '+cast(A.set_width as varchar)
                            ,PCSSheet=A.usheet
                            from Data0050(nolock) A
                            where A.CUSTOMER_PART_NUMBER=@PrNo
                            and A.CP_REV=@Ver
                        ",
                        new List<SugarParameter> {
                            new SugarParameter("@PrNo", pro.PrNo, System.Data.DbType.String, System.Data.ParameterDirection.Input, 50),
                            new SugarParameter("@Ver", pro.Ver, System.Data.DbType.String, System.Data.ParameterDirection.Input, 5)
                                });
                    mi.PrPartNo = pro.PartNo;

                    mi.GlobalParamList = db.Ado.SqlQuery<ERPParamDto>(
                        @"
                            select  
                            PId=B.Rkey
                            ,ParamId=C.RKEY
                            ,ParamName=C.PARAMETER_DESC
                            ,ParamValue=B.PARAMETER_VALUE
                            ,ParamUnit=E.UNIT_NAME
                            from Data0025(nolock) A
                            inner join Data0279(nolock) B on B.SOURCE_PTR=A.RKEY
                            inner join Data0278(nolock) C on C.RKEY=B.PARAMETER_PTR
                            left join Data0002(nolock) E on E.RKEY=C.UNIT_PTR --单位
                            where
                            A.RKEY=@PartId
                            order by C.PARAMETER_DESC
                        ",
                        new List<SugarParameter> {
                            new SugarParameter("@PartId", pro.PartId, System.Data.DbType.String, System.Data.ParameterDirection.Input, 10)
                        });

                    mi.ProcessList = db.Ado.SqlQuery<ERPProcessDetailDto>(
                        @"
                            select
                            PId=B.Rkey,B.DEPT_PTR
                            ,PNo=C.DEPT_CODE
                            ,PName=C.DEPT_NAME
                            ,Remark=B.DEF_ROUT_INST
                            from Data0025(nolock) A --产品部件
                            inner join Data0038(nolock) B on B.SOURCE_PTR=A.RKEY --部件工序流程
                            left join Data0034(nolock) C on C.RKEY=B.DEPT_PTR --部门(工序)
                            where A.RKEY=@PartId
                            and B.FLOW_NO=0
                            order by B.STEP_NUMBER
                        ",
                        new List<SugarParameter> {
                            new SugarParameter("@PartId", pro.PartId, System.Data.DbType.String, System.Data.ParameterDirection.Input, 10)
                        });

                    List<ERPParamDto> paramList = db.Ado.SqlQuery<ERPParamDto>(
                        @"
                            select
                            PId=B.Rkey
                            ,ParamId=D.RKEY
                            ,ParamName=D.PARAMETER_DESC
                            ,ParamValue=C.PARAMETER_VALUE
                            ,ParamUnit=E.UNIT_NAME
                            from Data0025(nolock) A --产品部件
                            inner join Data0038(nolock) B on B.SOURCE_PTR=A.RKEY --部件工序流程
                            inner join Data0494(nolock) C on C.ROUTE_STEP_PTR=B.RKEY --产品部件工序流程参数值
                            left join Data0278(nolock) D on D.RKEY=C.PARAMETER_PTR --工程参数
                            left join Data0002(nolock) E on E.RKEY=D.UNIT_PTR --单位
                            where A.RKEY=@PartId
                            and B.FLOW_NO=0
                            order by B.STEP_NUMBER,C.Rkey
                        ",
                        new List<SugarParameter> {
                            new SugarParameter("@PartId", pro.PartId, System.Data.DbType.String, System.Data.ParameterDirection.Input, 10)
                        });
                    if (paramList.Any() && mi.ProcessList.Any())
                    {
                        mi.ProcessList.ForEach(p =>
                        {
                            p.ParamList = paramList.Where(a => a.PId == p.PId).ToList();
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return mi;
        }

        /// <summary>
        /// 查询层压
        /// </summary>
        /// <param name="prNo">产品编号</param>
        /// <param name="ver">版本号</param>
        /// <returns></returns>
        public DataTable GetLamination(SqlSugarClient db, string prNo, string ver)
        {
            DataTable table = null;
            try
            {
                table = db.Ado.GetDataTable(
                    @"
                        select
                        C.*
                        from Data0050(nolock) A --产品
                        inner join Data0025(nolock) B on B.ANCESTOR_PTR=A.RKey --部件
                        inner join Data0044(nolock) C on C.PARENT_PTR=B.RKey --层压
                        where 
                        A.Customer_Part_Number=@PrNo 
                        and A.CP_Rev=@Ver 
                        and B.PARENT_PTR=0
                        order by C.seq_no
                    ",
                    new List<SugarParameter> {
                            new SugarParameter("@PrNo", prNo, System.Data.DbType.String, System.Data.ParameterDirection.Input, 50),
                            new SugarParameter("@Ver", ver, System.Data.DbType.String, System.Data.ParameterDirection.Input, 5)
                        });
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return table;
        }

        /// <summary>
        /// 查询客户料号
        /// </summary>
        /// <param name="prNo">本厂产品编号</param>
        /// <param name="ver">版本号</param>
        /// <returns></returns>
        public DataTable GetCustomerProduct(SqlSugarClient db, string prNo, string ver)
        {
            DataTable table = null;
            try
            {
                table = db.Ado.GetDataTable(
                    @"
                       select 
                         PrNo=A.CUSTOMER_PART_NUMBER
                         ,Ver=A.CP_REV
                         ,CPrNo=B.customer_part_desc --客户产品编号
                         ,CMaterialNo=B.customer_matl_desc --客户料号
                         ,CMaterialName=B.cust_inv_name --客户料号名称
                         ,CNo=C.CUST_CODE --客户代码
                         ,CFullName=C.CUSTOMER_NAME --客户全称
                         ,CName=C.ABBR_NAME --客户名称缩写
                         from Data0050(nolock) A 
                         inner join Data0059(nolock) B on B.cust_part_ptr=A.RKEY
                         inner join Data0010(nolock) C on C.RKEY=B.customer_ptr
                         where 
                         A.CUSTOMER_PART_NUMBER=@PrNo 
                         and A.CP_REV=@Ver
                    ",
                    new List<SugarParameter> {
                            new SugarParameter("@PrNo", prNo, System.Data.DbType.String, System.Data.ParameterDirection.Input, 50),
                            new SugarParameter("@Ver", ver, System.Data.DbType.String, System.Data.ParameterDirection.Input, 5)
                        });
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return table;
        }
    }
}
