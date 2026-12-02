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
    /// 工作流
    /// </summary>
    public class WorkFlow
    {

        private SqlSugarClient _db;

        public WorkFlow(SqlSugarClient db)
        {
            _db = db;
        }

       
        /// <summary>
        /// 创建审核节点
        /// </summary>
        /// <param name="billId">业务单据ID</param>
        /// <param name="userName">当前提交人</param>
        /// <param name="date">当前提交时间</param>
        /// <param name="nodeName">当前节点名称</param>
        /// <param name="orgLevel">1：经理 2：主管</param>
        /// <param name="deptCode">部门编号</param>
        /// <param name="deptName">部门名称</param>
        /// <param name="roleNoInNight">业务角色编码</param>
        /// <param name="nodeKind">1：处理节点 2：审核节点</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public  async Task<List<TBL_QC_DEAL_NODE>> CreateDealNode(long billId, string userName, DateTime date, string nodeName, int orgLevel,string deptCode,string deptName,string roleNoInNight,int nodeKind)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
            List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();

            string position = orgLevel == 1? "经理":"主管";


            string shiftNo = Common.GetShiftNo(date);

            if (shiftNo == "B" && (!string.IsNullOrEmpty(roleNoInNight)))
            {
                // 取晚班的值班人员
                nodeList = await CreateDealNode(billId, userName, date, nodeName, roleNoInNight,nodeKind);
                return nodeList;
			}

			DataTable dt = await
			   _db.Ado.GetDataTableAsync($"exec SP_GET_DEPT_LEADER '','{deptCode}',{orgLevel}");
			if (dt == null || dt.Rows.Count == 0)
			{
				throw new Exception($"{deptName}未配置{position}，请联系管理员在“不合格品-{position}”配置");
			}



			foreach (DataRow dr in dt.Rows)
            {
                var node = new TBL_QC_DEAL_NODE
                {
                    CDATETIME_CREATED = date,
                    CDATETIME_MODIFIED = date,
                    CUSER_CREATED = userName,
                    CUSER_MODIFIED = userName,
                    CNAME = nodeName,
					CMAIN_ID = billId
				};

				delegateNodeList = Common.CreateDelegateNode(node,nodeKind, _db);
                if (delegateNodeList.Count > 0)
                {
                    nodeList.AddRange(delegateNodeList);
                }
                else
                {
                  
                    node.CDEAL_MAN = dr["cdisplay_name"].ToString();
                    node.CDEAL_MAN_ID = long.Parse(dr["cid"].ToString());
                    node.CDEAL_TIME = date;
                    node.CIS_DEAL = 0;
                    node.CDEAL_USER_NAME = dr["cuser_name"].ToString();
                    node.CKIND = nodeKind;
                    nodeList.Add(node);
                }
            }

            return nodeList;
        }


		public async Task<List<TBL_QC_DEAL_NODE>> CreateSignNodesByDeptNos(long billId, string userName, DateTime date, string nodeName,string deptNos)
		{
			List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
			List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();

		

			// 取参与会签的人员
			string sql = $@"select c.cid,c.cuser_name,c.cdisplay_name,a.crole_code,a.crole_name,
d.corg_id,e.corg_no,e.corg_name from TBL_SYS_ROLE a join tbl_sys_user_role_map b on a.cid=b.crole_id
join tbl_sys_user c on b.cuser_id=c.cid
join tbl_sys_user_org_map d on c.cid=d.cuser_id
join tbl_sys_organization e on e.cid=d.corg_id
where a.crole_code='UN-18' and e.corg_no in('{deptNos.Replace(",","','")}') ";

			DataTable dt = await _db.Ado.GetDataTableAsync(sql);
			if (dt == null || dt.Rows.Count == 0)
			{
				throw new Exception($"未找到会签经理");
			}

			foreach (DataRow dr in dt.Rows)
			{
				var node = new TBL_QC_DEAL_NODE
				{
					CDATETIME_CREATED = date,
					CDATETIME_MODIFIED = date,
					CUSER_CREATED = userName,
					CUSER_MODIFIED = userName,
					CNAME = nodeName,
					CEXAMINE_KIND = dr["corg_no"].ToString(),
					CMAIN_ID = billId
				};

				delegateNodeList = Common.CreateDelegateNode(node, 2, _db);
				if (delegateNodeList.Count > 0)
				{
					nodeList.AddRange(delegateNodeList);
				}
				else
				{
					node.CDEAL_MAN = dr["cdisplay_name"].ToString();
					node.CDEAL_MAN_ID = long.Parse(dr["cid"].ToString());
					node.CDEAL_TIME = date;
					node.CIS_DEAL = 0;
					node.CDEAL_USER_NAME = dr["cuser_name"].ToString();
					node.CKIND = 2;
					nodeList.Add(node);
				}
			}

			return nodeList;
		}

		public async Task<List<TBL_QC_DEAL_NODE>> CreateSignNodesByRoleNos(long billId, string userName, DateTime date, string nodeName, string roleNos)
		{
			List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
			List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();



			// 取参与会签的人员
			string sql = $@"select c.cid,c.cuser_name,c.cdisplay_name,a.crole_code,a.crole_name,
d.corg_id,e.corg_no,e.corg_name from TBL_SYS_ROLE a join tbl_sys_user_role_map b on a.cid=b.crole_id
join tbl_sys_user c on b.cuser_id=c.cid
join tbl_sys_user_org_map d on c.cid=d.cuser_id
join tbl_sys_organization e on e.cid=d.corg_id
where a.crole_code in('{roleNos.Replace(",", "','")}') ";

			DataTable dt = await _db.Ado.GetDataTableAsync(sql);
			if (dt == null || dt.Rows.Count == 0)
			{
				throw new Exception($"未找到会签经理");
			}

			foreach (DataRow dr in dt.Rows)
			{
				var node = new TBL_QC_DEAL_NODE
				{
					CDATETIME_CREATED = date,
					CDATETIME_MODIFIED = date,
					CUSER_CREATED = userName,
					CUSER_MODIFIED = userName,
					CNAME = nodeName,
					CEXAMINE_KIND = dr["crole_code"].ToString(),
					CMAIN_ID = billId
				};

				delegateNodeList = Common.CreateDelegateNode(node, 2, _db);
				if (delegateNodeList.Count > 0)
				{
					nodeList.AddRange(delegateNodeList);
				}
				else
				{
					node.CDEAL_MAN = dr["cdisplay_name"].ToString();
					node.CDEAL_MAN_ID = long.Parse(dr["cid"].ToString());
					node.CDEAL_TIME = date;
					node.CIS_DEAL = 0;
					node.CDEAL_USER_NAME = dr["cuser_name"].ToString();
					node.CKIND = 2;
					nodeList.Add(node);
				}
			}

			return nodeList;
		}

		public async Task<List<TBL_QC_DEAL_NODE>> CreateDealNode(long billId, string userName, DateTime date, string nodeName, string roleCode, int nodeKind)
		{
			return await CreateDealNode(billId, userName, date, nodeName, roleCode, "", nodeKind);
		}
		public async Task<List<TBL_QC_DEAL_NODE>> CreateDealNode(long billId, string userName, DateTime date, string nodeName, string roleCode,string roleNoInNight, int nodeKind)

        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
            List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();

			string shiftNo = Common.GetShiftNo(date);

			if (shiftNo == "B" && (!string.IsNullOrEmpty(roleNoInNight)))
			{
				// 取晚班的值班人员
				nodeList = await CreateDealNode(billId, userName, date, nodeName, roleNoInNight, nodeKind);
				return nodeList;
			}

			string sql = $@"select c.cid,c.cuser_name,c.cdisplay_name,a.crole_code,a.crole_name from TBL_SYS_ROLE a join tbl_sys_user_role_map b on a.cid=b.crole_id
join tbl_sys_user c on b.cuser_id=c.cid 
where a.crole_code='{roleCode}'";
            DataTable dt = await
               _db.Ado.GetDataTableAsync(sql);

            if (dt == null || dt.Rows.Count == 0)
            {
                throw new Exception($"角色组：{roleCode}未配置人员");
            }

            foreach (DataRow dr in dt.Rows)
            {
                var node = new TBL_QC_DEAL_NODE
                {
                    CDATETIME_CREATED = date,
                    CDATETIME_MODIFIED = date,
                    CUSER_CREATED = userName,
                    CUSER_MODIFIED = userName,
                    CNAME = nodeName,
					CMAIN_ID = billId
				};

				delegateNodeList = Common.CreateDelegateNode(node,nodeKind, _db);
                if (delegateNodeList.Count > 0)
                {
                    nodeList.AddRange(delegateNodeList);
                }
                else
                {                    
                    node.CDEAL_MAN = dr["cdisplay_name"].ToString();
                    node.CDEAL_MAN_ID = long.Parse(dr["cid"].ToString());
                    node.CDEAL_TIME = date;
                    node.CIS_DEAL = 0;
                    node.CDEAL_USER_NAME = dr["cuser_name"].ToString();
                    node.CKIND =nodeKind;
                    nodeList.Add(node);
                }
                
            }

            return nodeList;
        }

		public async Task<List<TBL_QC_DEAL_NODE>> CreateDealNode(long billId, string userName, DateTime date, string nodeName, string roleCode,string deptNo, string roleNoInNight, int nodeKind)

		{
			List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
			List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();

			string shiftNo = Common.GetShiftNo(date);

			if (shiftNo == "B" && (!string.IsNullOrEmpty(roleNoInNight)))
			{
				// 取晚班的值班人员
				nodeList = await CreateDealNode(billId, userName, date, nodeName, roleNoInNight, nodeKind);
				return nodeList;
			}

			string sql = $@"select * from VM_ROLE_EMP where crole_code='{roleCode}'";
			if (!string.IsNullOrEmpty(deptNo))
			{
				sql += $" and CORG_NO='{deptNo}'";
			}
			DataTable dt = await
			   _db.Ado.GetDataTableAsync(sql);

			if (dt == null || dt.Rows.Count == 0)
			{
				throw new Exception($"角色组：{roleCode}未配置人员");
			}

			foreach (DataRow dr in dt.Rows)
			{
				var node = new TBL_QC_DEAL_NODE
				{
					CDATETIME_CREATED = date,
					CDATETIME_MODIFIED = date,
					CUSER_CREATED = userName,
					CUSER_MODIFIED = userName,
					CNAME = nodeName,
					CMAIN_ID = billId
				};

				delegateNodeList = Common.CreateDelegateNode(node, nodeKind, _db);
				if (delegateNodeList.Count > 0)
				{
					nodeList.AddRange(delegateNodeList);
				}
				else
				{
					node.CDEAL_MAN = dr["cdisplay_name"].ToString();
					node.CDEAL_MAN_ID = long.Parse(dr["cid"].ToString());
					node.CDEAL_TIME = date;
					node.CIS_DEAL = 0;
					node.CDEAL_USER_NAME = dr["cuser_name"].ToString();
					node.CKIND = nodeKind;
					nodeList.Add(node);
				}

			}

			return nodeList;
		}


		private async Task<List<TBL_QC_DEAL_NODE>> CreateDealNode(long billId, string userName,DateTime date,string nodeName,int roleLevel,string roleCode,int nodeKind)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

			List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();


			DataTable dt = await
               _db.Ado.GetDataTableAsync($"exec SP_GET_UPPER_LEADER '{userName}',{roleLevel},'{roleCode}'");

            if (dt == null || dt.Rows.Count == 0)
            {
                throw new Exception($"当前用户所属的部门，未配置主管");
            }

            foreach (DataRow dr in dt.Rows)
            {
                var node = new TBL_QC_DEAL_NODE
                {
                    CDATETIME_CREATED = date,
                    CDATETIME_MODIFIED = date,
                    CUSER_CREATED = userName,
                    CUSER_MODIFIED = userName,
                    CMAIN_ID = billId,
                    CNAME = nodeName
                };

                delegateNodeList = Common.CreateDelegateNode(node,nodeKind, _db);
                if (delegateNodeList.Count > 0)
                {
                    nodeList.AddRange(delegateNodeList);
                }
                else
                {
                    node.CDEAL_MAN = dr["cdisplay_name"].ToString();
                    node.CDEAL_MAN_ID = long.Parse(dr["cid"].ToString());
                    node.CDEAL_TIME = date;
                    node.CDEAL_USER_NAME = dr["cuser_name"].ToString();
                    node.CKIND = nodeKind;//审批节点
                    nodeList.Add(node);
                }
            }

            

            return nodeList;
        }

		/// <summary>
		/// 根据工序创建下一个节点
		/// </summary>
		/// <param name="dto"></param>
		/// <param name="date"></param>
		/// <param name="currNodeName"></param>
		/// <param name="nextNodeName"></param>
		/// <param name="procId"></param>
		/// <param name="kind"></param>
		/// <returns></returns>
		public  async Task<List<TBL_QC_DEAL_NODE>> CreateNextDealNodeByProcess(ExamineDto dto, DateTime date, string currNodeName, string nextNodeName, long procId, string kind,int nodeKind)
		{
			// 1.判断该节点是否是退回节点
			TBL_QC_RETURN_NODE rNode = await _db.Queryable<TBL_QC_RETURN_NODE>().Where(p => p.CTO_NODE_NAME.Equals(currNodeName) && p.CIS_DEAL == 0 && p.CMAIN_ID == dto.Id).OrderByDescending(p => p.CID).FirstAsync();
			// 不存在，按流程获取下一个节点
			if (rNode == null)
			{
				return await CreateDealNodeByProcessId(dto.Id, dto.UserName, date, nextNodeName, procId, kind,nodeKind);
			}

			dto.IsReturnNode = true;
			dto.ReturnNodeId = rNode.CID;

			return await GetNodeInfoFromReturnNodeId(rNode.CFROM_NODE_ID, date, dto.UserName);
		}

        /// <summary>
        /// 根据工序创建下一个节点
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="date"></param>
        /// <param name="currNodeName"></param>
        /// <param name="nextNodeName"></param>
        /// <param name="procName"></param>
        /// <param name="kind"></param>
        /// <returns></returns>
        public async Task<List<TBL_QC_DEAL_NODE>> CreateNextDealNodeByProcessName(ExamineDto dto, DateTime date, string currNodeName, string nextNodeName, string procName, string kind, int nodeKind)
        {
            // 1.判断该节点是否是退回节点
            TBL_QC_RETURN_NODE rNode = await _db.Queryable<TBL_QC_RETURN_NODE>().Where(p => p.CTO_NODE_NAME.Equals(currNodeName) && p.CIS_DEAL == 0 && p.CMAIN_ID == dto.Id).OrderByDescending(p => p.CID).FirstAsync();
            // 不存在，按流程获取下一个节点
            if (rNode == null)
            {
                return await CreateDealNodeByProcessName(dto.Id, dto.UserName, date, nextNodeName, procName, kind, nodeKind);
            }

            dto.IsReturnNode = true;
            dto.ReturnNodeId = rNode.CID;

            return await GetNodeInfoFromReturnNodeId(rNode.CFROM_NODE_ID, date, dto.UserName);
        }

        /// <summary>
        /// 根据责任工序，取相应的处理人
        /// </summary>
        /// <param name="billId"></param>
        /// <param name="userName"></param>
        /// <param name="date"></param>
        /// <param name="nodeName"></param>
        /// <param name="procId"></param>
        /// <param name="kind"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<TBL_QC_DEAL_NODE>> CreateDealNodeByProcessId(long billId, string userName, DateTime date, string nodeName, long procId, string kind, int nodeKind)
		{
			List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
			List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();
			string fldName = "";
			string errMsg = "";

			string roleNoInNight = "";

			string shiftNo = Common.GetShiftNo(date);


			if (kind == "ZG")
			{
				fldName = "CDIRECTOR_NO";
				errMsg = "四功能小组未配置主管";
				roleNoInNight = ""; // 晚班暂时未配置生产主管 
			}
			else if (kind == "GY")
			{
				fldName = "CENGINEER_GY_NO";
				errMsg = "四功能小组未配置工艺工程师";
				roleNoInNight = "GY-WB"; // 晚班工艺师
			}
			else if (kind == "PZ")
			{
				fldName = "CENGINEER_PZ_NO";
				errMsg = "四功能小组未配置品质工程师";
				roleNoInNight = "PZ-WB"; // 晚班品质工程师
			}
			else
			{
				fldName = "CENGINEER_WH_NO";
				errMsg = "四功能小组未配置维护工程师";
			}



			string sql = "";

			if (!string.IsNullOrEmpty(roleNoInNight) && shiftNo == "B")
			{
				sql = $@"select c.cid,c.cuser_name,c.cdisplay_name from TBL_SYS_ROLE a join tbl_sys_user_role_map b on a.cid=b.crole_id
join tbl_sys_user c on b.cuser_id=c.cid 
where a.crole_code='{roleNoInNight}'";
			}
			else
			{
				sql = $@"select c.cid,c.cuser_name,c.cdisplay_name from TBL_BD_FUNC_FOUR_CONF a join tbl_sys_user c on a.{fldName}=c.cuser_name 
where a.cid={procId}";

			}
			DataTable dt = await
			   _db.Ado.GetDataTableAsync(sql);

			if (dt == null || dt.Rows.Count == 0)
			{
				throw new Exception(errMsg);
			}

			foreach (DataRow dr in dt.Rows)
			{
				var node = new TBL_QC_DEAL_NODE
				{
					CDATETIME_CREATED = date,
					CDATETIME_MODIFIED = date,
					CUSER_CREATED = userName,
					CUSER_MODIFIED = userName,
					CNAME = nodeName,
					CMAIN_ID = billId
				};
				delegateNodeList = Common.CreateDelegateNode(node,nodeKind, _db);
				if (delegateNodeList.Count > 0)
				{
					nodeList.AddRange(delegateNodeList);
				}
				else
				{
					
					node.CDEAL_MAN = dr["cdisplay_name"].ToString();
					node.CDEAL_MAN_ID = long.Parse(dr["cid"].ToString());
					node.CDEAL_TIME = date;
					node.CIS_DEAL = 0;
					node.CDEAL_USER_NAME = dr["cuser_name"].ToString();
                    node.CKIND = nodeKind;
                    nodeList.Add(node);
				}
			}

			return nodeList;
		}

        /// <summary>
        /// 根据责任工序，取相应的处理人
        /// </summary>
        /// <param name="billId"></param>
        /// <param name="userName"></param>
        /// <param name="date"></param>
        /// <param name="nodeName"></param>
        /// <param name="procName"></param>
        /// <param name="kind"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<TBL_QC_DEAL_NODE>> CreateDealNodeByProcessName(long billId, string userName, DateTime date, string nodeName, string procName, string kind, int nodeKind)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
            List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();
            string fldName = "";
            string errMsg = "";

            string roleNoInNight = "";

            string shiftNo = Common.GetShiftNo(date);


            if (kind == "ZG")
            {
                fldName = "CDIRECTOR_NO";
                errMsg = "四功能小组未配置主管";
                roleNoInNight = ""; // 晚班暂时未配置生产主管 
            }
            else if (kind == "GY")
            {
                fldName = "CENGINEER_GY_NO";
                errMsg = "四功能小组未配置工艺工程师";
                roleNoInNight = "GY-WB"; // 晚班工艺师
            }
            else if (kind == "PZ")
            {
                fldName = "CENGINEER_PZ_NO";
                errMsg = "四功能小组未配置品质工程师";
                roleNoInNight = "PZ-WB"; // 晚班品质工程师
            }
            else
            {
                fldName = "CENGINEER_WH_NO";
                errMsg = "四功能小组未配置维护工程师";
            }



            string sql = "";

            if (!string.IsNullOrEmpty(roleNoInNight) && shiftNo == "B")
            {
                sql = $@"select c.cid,c.cuser_name,c.cdisplay_name from TBL_SYS_ROLE a join tbl_sys_user_role_map b on a.cid=b.crole_id
join tbl_sys_user c on b.cuser_id=c.cid 
where a.crole_code='{roleNoInNight}'";
            }
            else
            {
                sql = $@"select c.cid,c.cuser_name,c.cdisplay_name from TBL_BD_FUNC_FOUR_CONF a join tbl_sys_user c on a.{fldName}=c.cuser_name 
where a.CPROCESS_NAME='{procName}'";

            }
            DataTable dt = await
               _db.Ado.GetDataTableAsync(sql);

            if (dt == null || dt.Rows.Count == 0)
            {
				return nodeList;
            }

            foreach (DataRow dr in dt.Rows)
            {
                var node = new TBL_QC_DEAL_NODE
                {
                    CDATETIME_CREATED = date,
                    CDATETIME_MODIFIED = date,
                    CUSER_CREATED = userName,
                    CUSER_MODIFIED = userName,
                    CNAME = nodeName,
                    CMAIN_ID = billId
                };
                delegateNodeList = Common.CreateDelegateNode(node, nodeKind, _db);
                if (delegateNodeList.Count > 0)
                {
                    nodeList.AddRange(delegateNodeList);
                }
                else
                {

                    node.CDEAL_MAN = dr["cdisplay_name"].ToString();
                    node.CDEAL_MAN_ID = long.Parse(dr["cid"].ToString());
                    node.CDEAL_TIME = date;
                    node.CIS_DEAL = 0;
                    node.CDEAL_USER_NAME = dr["cuser_name"].ToString();
                    node.CKIND = nodeKind;
                    nodeList.Add(node);
                }
            }

            return nodeList;
        }



        /// <summary>
        /// 根据添加人获取其主管节点列表
        /// </summary>
        /// <param name="billId"></param>
        /// <param name="userName"></param>
        /// <param name="date"></param>
        /// <param name="nodeName"></param>
        /// <param name="nodeKind"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<TBL_QC_DEAL_NODE>> CreateZuguanDealNodeByCreatedUserName(long billId, string userName, DateTime date, string nodeName,int nodeKind)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
            List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();
			
			var currentUserOrgCodeSql = @$"SELECT o.CORG_CODE FROM TBL_SYS_USER u  
			INNER join tbl_sys_user_org_map uo on u.CID =uo.CUSER_ID  
			INNER join tbl_sys_organization o on uo.CORG_ID =o.CID  
			WHERE 1=1 
			and u.CUSER_NAME ='{userName}'  
			and uo.CIS_DEFAULT ='Y'";

			string currentUserOrgCode = _db.Ado.GetString(currentUserOrgCodeSql);

            string sql = $@"SELECT u.* FROM TBL_SYS_USER u 
				inner join TBL_SYS_USER_ROLE_MAP ur on u.CID  =ur.CUSER_ID 
				inner join TBL_SYS_ROLE r on ur.CROLE_ID =r.CID 
				INNER join tbl_sys_user_org_map uo on u.CID =uo.CUSER_ID 
				INNER join tbl_sys_organization o on uo.CORG_ID =o.CID 
				WHERE 1=1 
				and r.CROLE_CODE ='UN-19' 
				and uo.CIS_DEFAULT ='Y' 
				and o.CORG_CODE ='{currentUserOrgCode}' 
				order by CID DESC "; 

        DataTable dt = await
               _db.Ado.GetDataTableAsync(sql);

            if (dt == null || dt.Rows.Count == 0)
            {
				return nodeList;
            }

            foreach (DataRow dr in dt.Rows)
            {
                var node = new TBL_QC_DEAL_NODE
                {
                    CDATETIME_CREATED = date,
                    CDATETIME_MODIFIED = date,
                    CUSER_CREATED = userName,
                    CUSER_MODIFIED = userName,
                    CNAME = nodeName,
                    CMAIN_ID = billId
                };
                delegateNodeList = Common.CreateDelegateNode(node, nodeKind, _db);
                if (delegateNodeList.Count > 0)
                {
                    nodeList.AddRange(delegateNodeList);
                }
                else
                {

                    node.CDEAL_MAN = dr["cdisplay_name"].ToString();
                    node.CDEAL_MAN_ID = long.Parse(dr["cid"].ToString());
                    node.CDEAL_TIME = date;
                    node.CIS_DEAL = 0;
                    node.CDEAL_USER_NAME = dr["cuser_name"].ToString();
                    node.CKIND = nodeKind;
                    nodeList.Add(node);
                }
            }

            return nodeList;
        }


        public async Task<TBL_QC_DEAL_NODE> CreateReturnNode(long billId, string currUserName, DateTime date, string lastNodeName)
		{
			//取上一个节点的信息
			TBL_QC_DEAL_NODE lastNode = await _db.Queryable<TBL_QC_DEAL_NODE>()
				.Where(p => p.CMAIN_ID == billId && p.CNAME.Equals(lastNodeName) && p.CIS_DEAL == 1)
				.OrderByDescending(p => p.CID).FirstAsync();

			if (lastNode == null)
			{
				throw new Exception($"退回节点({lastNode})不存在");
			}

			TBL_QC_DEAL_NODE node = new TBL_QC_DEAL_NODE
			{
				CDATETIME_CREATED = date,
				CDATETIME_MODIFIED = date,
				CUSER_CREATED = currUserName,
				CUSER_MODIFIED = currUserName,
				CNAME = lastNodeName,
				CMAIN_ID = billId
			};

			List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();
			delegateNodeList = Common.CreateDelegateNode(node,lastNode.CKIND, _db);
			if (delegateNodeList.Count > 0)
			{
				node = delegateNodeList[0];
			}
			else
			{
				node.CDEAL_MAN = lastNode.CDEAL_MAN;
				node.CIS_DEAL = 0;
				node.CDEAL_MAN_ID = lastNode.CDEAL_MAN_ID;
				node.CDEAL_TIME = date;
				node.CDEAL_USER_NAME = lastNode.CDEAL_USER_NAME;
				node.CKIND = lastNode.CKIND;
			}


			return node;
		}


		public  void UpdateNode(long nodeId)
		{
			string sql = $"update TBL_QC_DEAL_NODE set CIS_DEAL=1,CDEAL_TIME=getdate(),CDEAL_RESULT=1,CDEAL_CONTETNT='同意' where cid={nodeId}";

			_db.Ado.ExecuteCommand(sql);
		}

		public void UpdateNode(ExamineDto dto, string returnNodeName = "")
		{
			string sql = $"update TBL_QC_DEAL_NODE set CIS_DEAL=1,CDEAL_TIME=getdate(),CDEAL_RESULT={dto.DealResult},CDEAL_CONTETNT='{dto.DealContent}',CRETURN_TO_NODE_NAME='{returnNodeName}' where cid={dto.NodeId}";

			_db.Ado.ExecuteCommand(sql);
		}

		/// <summary>
		/// 审批节点退回
		/// </summary>
		/// <param name="dto"></param>
		public void ReturnBillExamine(ExamineBillDto dto)
		{
			// 更新接的处理状态
			string sql = $"update TBL_QC_DEAL_NODE set CIS_DEAL=1,CDEAL_RESULT=2,CDEAL_CONTETNT='{dto.RealName}退回到{dto.ToNodeName}' where CMAIN_ID={dto.Id} and CIS_DEAL=0 and CNAME='{dto.NodeName}'";
			_db.Ado.ExecuteCommand(sql);
		}


		private async Task<List<TBL_QC_DEAL_NODE>> GetNodeInfoFromReturnNodeId(long returnNodeId, DateTime date, string userName)
		{
			var nodeInfo = await _db.Queryable<TBL_QC_DEAL_NODE>().Where(p => p.CID == returnNodeId).FirstAsync();

			if (nodeInfo == null)
			{
				throw new Exception("未找到退回节点");
			}

			List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
			if (nodeInfo.CNAME == "部门经理审批")
			{
				// 如果是部门经理审批环节退回，所有部门经理都必须重新审批
				nodeList = await _db.Queryable<TBL_QC_DEAL_NODE>().Where(p => p.CNAME == "部门经理审批"
					&& p.CMAIN_ID == nodeInfo.CMAIN_ID && p.CDATETIME_CREATED == nodeInfo.CDATETIME_CREATED
				).ToListAsync();
			}
			else
			{
				nodeList.Add(nodeInfo);
			}

			List<TBL_QC_DEAL_NODE> newNodeList = new List<TBL_QC_DEAL_NODE>();

			foreach (var item in nodeList)
			{
				TBL_QC_DEAL_NODE newNode = new TBL_QC_DEAL_NODE
				{
					CDATETIME_CREATED = date,
					CDATETIME_MODIFIED = date,
					CUSER_CREATED = userName,
					CUSER_MODIFIED = userName,
					CDEAL_CONTETNT = "",
					CDEAL_MAN = item.CDEAL_MAN,
					CDEAL_MAN_ID = item.CDEAL_MAN_ID,
					CDEAL_USER_NAME = item.CDEAL_USER_NAME,
					CDEAL_RESULT = 0,
					CIS_DEAL = 0,
					CDEAL_TIME = date,
					CEXAMINE_KIND = item.CEXAMINE_KIND,
					CKIND = item.CKIND,
					CROLE_ID = item.CROLE_ID,
					ROLE_NAME = item.ROLE_NAME,
					CMAIN_ID = item.CMAIN_ID,
					CNAME = item.CNAME
				};
				newNodeList.Add(newNode);
			}
			return newNodeList;
		}



        /// <summary>
        /// 根据人员
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        private string GetGeneralByUserName(string userName)
        {
            VM_USER_INFO userInfo = _db.Queryable<VM_USER_INFO>().Where(p => p.cuser_name.Equals(userName)).First();
            if (userInfo == null)
            {
                throw new Exception($"{userName}不存在！");
            }

            if (userInfo.corg_no.Equals("0301") //测试
                 || userInfo.corg_no.Equals("0206") //湿菲林
                || userInfo.corg_no.Equals("0207") //字符
                || userInfo.corg_no.Equals("0313") //中测
                || userInfo.corg_no.Equals("0302") //FQC
                || userInfo.corg_no.Equals("0208") //成型
                )
            {
                return "UN-GENERAL-2"; // 二楼总管
            }
            else
            { 
                return "UN-GENERAL-1"; // 一楼总管
            }
        }

        private string GetGeneralByProcId(long procId,string procName)
        {
            TBL_BD_FUNC_FOUR_CONF confInfo = _db.Queryable<TBL_BD_FUNC_FOUR_CONF>().Where(p => p.CID.Equals(procId)).First();
            if (confInfo == null)
            {
                throw new Exception($"责任工序：{procName}未配置四功能小组成员！");
            }

            if (confInfo.CFLOOR == "2")
            {
                return "UN-GENERAL-2"; // 二楼总管
            }
            else
            {
                return "UN-GENERAL-1"; // 一楼总管
            }
        }


    }
}
