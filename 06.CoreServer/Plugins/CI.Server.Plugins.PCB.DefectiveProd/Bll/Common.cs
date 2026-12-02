using SqlSugar;

using CI.EAP.Infrastructure;
using Kdbndp.TypeHandlers;
using System.Data;
using Microsoft.EntityFrameworkCore.Storage;
using CI.Server.Infrastructure.Attributes;
using NPOI.OpenXmlFormats;

namespace CI.Server.Plugins.PCB.DefectiveProd.Bll
{
    public class Common
    {
        public static string GetRespDeptCode(string respProcess)
        {
            string deptCode = "";
            switch (respProcess)
            {
                case "生产":
                    deptCode = "02";
                    break;
                case "工艺":
                    deptCode = "11";
                    break;
                case "设备":
                    deptCode = "06";
                    break;
                case "供应商":// 品质-IQC
                    deptCode = "03";
                    break;
                case "工程":
                    deptCode = "12";
                    break;
                case "其他":// 暂定品质
                    deptCode = "03";
                    break;
            }

            return deptCode;
        }

        /// <summary>
        /// 根据责任归属，取对应夜班角色
        /// </summary>
        /// <param name="respProcess"></param>
        /// <returns></returns>
		public static string GetRoleNoInNightByRespBelong(string respProcess)
		{
			string roleNo = "";
			switch (respProcess)
			{
				case "生产":
					roleNo = ""; // 未配置晚班主管
					break;
				case "工艺":
					roleNo = "GYZG-WB";
					break;
				case "设备":
					roleNo = ""; // 未配置设备
					break;
				case "供应商":// 品质-IQC
					roleNo = "";
					break;
				case "工程":
					roleNo = "";
					break;
				case "其他":// 夜班总管
					roleNo = "GENERAL-WB";
					break;
			}

			return roleNo;
		}

		public static string GetRespKindCode(string respProcess)
        {
            string deptCode = "";
            switch (respProcess)
            {
                case "生产":
                    deptCode = "ZG";
                    break;
                case "工艺":
                    deptCode = "GY";
                    break;
                case "设备":
                    deptCode = "WH";
                    break;
                case "供应商":// 待定
                    deptCode = "SUPPLIER";
                    break;
                case "工程":// 待定
                    deptCode = "ENGINEERING";
                    break;
                case "其它":// 待定
                    deptCode = "OTHER";
                    break;
            }

            return deptCode;
        }

        public static List<TBL_QC_DEAL_NODE> CreateDealNode(long billId, long userId, string userName, string realName, DateTime date, string nodeName,int kind,SqlSugarClient db)
        {
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();
            List<TBL_QC_DEAL_NODE> delegateNodeList = new List<TBL_QC_DEAL_NODE>();

            var node = new TBL_QC_DEAL_NODE
            {
                CDATETIME_CREATED = date,
                CDATETIME_MODIFIED = date,
                CUSER_CREATED = userName,
                CUSER_MODIFIED = userName,
				CNAME = nodeName
			};

			delegateNodeList = Common.CreateDelegateNode(node,kind, db);
            if (delegateNodeList.Count > 0)
            {
                nodeList.AddRange(delegateNodeList);
            }
            else
            {
                node.CMAIN_ID = billId;
                node.CDEAL_MAN = realName;
                node.CDEAL_MAN_ID = userId;
                node.CDEAL_TIME = date;
                node.CIS_DEAL = 0;
                node.CDEAL_USER_NAME = userName;
                node.CKIND = kind;
                nodeList.Add(node);
            }

            return nodeList;
        }


        public static long GetUserId(string userName,SqlSugarClient _db)
        {
            string sql = $"select top 1 cid from tbl_sys_user where cuser_name='{userName}'";
            DataTable dt = _db.Ado.GetDataTable(sql);
            
            if (dt.Rows.Count > 0)
            {
                return long.Parse(dt.Rows[0][0].ToString());
            }
            return 0;
        }

        public static bool PushMessage(TBL_QC_DEFECTIVE_APPLY_DATA data, string userName, SqlSugarClient db)
        {
            return  PushMessage(data, userName, 1, "", db);
        }

        public static bool PushMessage(TBL_QC_DEFECTIVE_APPLY_DATA data, List<TBL_QC_DEAL_NODE> nodeList, int dealResult, string reason, SqlSugarClient db)
        {
            string users = string.Join(",", nodeList.Select(p=>p.CDEAL_MAN));
            return PushMessage(data, users.Replace(",","','"), dealResult, reason, db);
        }

        public static bool PushMessage(TBL_QC_DEFECTIVE_APPLY_DATA data, string userName,int dealResult,string reason, SqlSugarClient db)
        {
            if (string.IsNullOrEmpty(userName))
            {
                return false;
            }


            //userName = "测试";
            string sql = $"select b.* from TBL_MSG_USER b where b.CUSER_NAME in('{userName}') or b.CUSER_NAME='测试'";

            var users = db.SqlQueryable<TBL_MSG_USER>(sql).ToList();

            bool success = false;

            if (users != null && users.Count > 0)
            {
                Push_Message pm = new Push_Message();
                pm.users = users;
                if (dealResult == 2)
                {
                    pm.title = $"您处理的不合格品处理被退回，原因：{reason}";
                }
                else
                {
                    pm.title = $"您有一条不合格品待处理事宜[{data.CCURR_NODE}]";
                }
                
                pm.content = $"编号：{data.CNG_NO}；发起单位：{data.CAPPLICANT_DEPARTMENT}；异常类型：{data.CABNORMAL_TYPE}；不良类型：{data.CNG_TYPE}；发生工序：{data.CPROCESS_NAME}；抽检数量：{data.CHECK_NUMBER}；不良数量：{data.CNG_NUMBER}；不良率：{data.CNG_RATE}";

                // var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/msg/MsgEvent/PushMessage", pm);
                //var rst1 = await PostApiDataAsync<FunctionResult>($@"http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair", pm);//调用推送接口
                string apiUrl = "http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair";
                string postData = JSONHelper.SerializeJSON<Push_Message>(pm);
                ResponseMessage<string> result = HttpWebRequestHelper.Post<ResponseMessage<string>>(apiUrl, postData);

                success = result.data.Success;

                //if (!result.data.Success)
                //{
                //    throw new CustomException(result.data.Content);
                //}

            }
            return success;
        }


		public static bool PushMessage(string msgTitle,string msgContent, string userName, int dealResult, string reason, SqlSugarClient db)
		{
			if (string.IsNullOrEmpty(userName))
			{
				return false;
			}


			userName = "测试";
			string sql = $"select b.* from TBL_MSG_USER b where b.CUSER_NAME in('{userName}') or b.CUSER_NAME='测试'";

			var users = db.SqlQueryable<TBL_MSG_USER>(sql).ToList();

			bool success = false;

			if (users != null && users.Count > 0)
			{
				Push_Message pm = new Push_Message();
				pm.users = users;
                pm.title = msgTitle;

				pm.content = msgContent;

				// var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/msg/MsgEvent/PushMessage", pm);
				//var rst1 = await PostApiDataAsync<FunctionResult>($@"http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair", pm);//调用推送接口
				string apiUrl = "http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair";
				string postData = JSONHelper.SerializeJSON<Push_Message>(pm);
				ResponseMessage<string> result = HttpWebRequestHelper.Post<ResponseMessage<string>>(apiUrl, postData);

				success = result.data.Success;

				//if (!result.data.Success)
				//{
				//    throw new CustomException(result.data.Content);
				//}

			}
			return success;
		}

		public static bool PushMessage(long billId, string billName,string nodeName,int dealReault,string dealUserName, string dealMan,string reason, SqlSugarClient db)
		{
            string msgTitle = "";
            string msgContent = "请登录mes系统查看详情";


			if (dealReault == 1)
            {
                msgTitle = $"您处理的{billName}已审批完成";
            }
            else
            {
				msgTitle = $"您处理的{billName}未通过审批";
                msgTitle = $"当前节点：{nodeName}，审批人：{dealMan}，未通过原因：{reason}";
			}

			string sql = $"select b.* from TBL_MSG_USER b where b.CUSER_NAME " +
                $"in(select distinct CDEAL_MAN from TBL_QC_DEAL_NODE where cmain_id={billId}) or b.CUSER_NAME='测试'";

			var users = db.SqlQueryable<TBL_MSG_USER>(sql).ToList();

			bool success = false;

			if (users != null && users.Count > 0)
			{
				Push_Message pm = new Push_Message();
				pm.users = users;
				pm.title = msgTitle;

				pm.content = msgContent;

				// var rst1 = await PostApiDataAsync<FunctionResult>($@"/api/msg/MsgEvent/PushMessage", pm);
				//var rst1 = await PostApiDataAsync<FunctionResult>($@"http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair", pm);//调用推送接口
				string apiUrl = "http://192.168.64.84:6689/api/UD/EmobilePush/SendPushToEmobileRepair";
				string postData = JSONHelper.SerializeJSON<Push_Message>(pm);
				ResponseMessage<string> result = HttpWebRequestHelper.Post<ResponseMessage<string>>(apiUrl, postData);

				success = result.data.Success;

				//if (!result.data.Success)
				//{
				//    throw new CustomException(result.data.Content);
				//}

			}
			return success;
		}

		public static string GetShiftNo(DateTime time)
        {
            //return "B";

            if (time.Hour >= 8 && time.Hour < 20)
                return "A";
            return "B";
        }

        /// <summary>
        /// 创建委托（转办任务）节点
        /// </summary>
        /// <param name="nextNode"></param>
        /// <param name="db"></param>
        /// <returns></returns>
        public static List<TBL_QC_DEAL_NODE> CreateDelegateNode(TBL_QC_DEAL_NODE nextNode,int nodeKind,SqlSugarClient db)
        {
           
            string sql = $@"select top 1 c.cid,c.cuser_name,c.cdisplay_name from tbl_bd_emp_entrust a 
                join tbl_sys_user c on a.centrust_to=c.cuser_name where a.centrust_from='{nextNode.CDEAL_USER_NAME}' and a.cstate='A'";
            List<TBL_QC_DEAL_NODE> nodeList = new List<TBL_QC_DEAL_NODE>();

			DataTable dt = 
			   db.Ado.GetDataTable(sql);

			if (dt == null || dt.Rows.Count == 0)
			{
                return nodeList;
			}

			foreach (DataRow dr in dt.Rows)
			{
				var node = new TBL_QC_DEAL_NODE
				{
					CDATETIME_CREATED = nextNode.CDATETIME_CREATED,
					CDATETIME_MODIFIED = nextNode.CDATETIME_MODIFIED,
					CUSER_CREATED = nextNode.CUSER_CREATED,
					CUSER_MODIFIED = nextNode.CUSER_MODIFIED,
					CMAIN_ID = nextNode.CMAIN_ID,
					CNAME = nextNode.CNAME
				};
				node.CDEAL_MAN = dr["cdisplay_name"].ToString();
				node.CDEAL_MAN_ID = long.Parse(dr["cid"].ToString());
				node.CDEAL_TIME = nextNode.CDATETIME_CREATED;
				node.CDEAL_USER_NAME = dr["cuser_name"].ToString();
				node.CKIND = nodeKind;//审批节点
				nodeList.Add(node);
			}

            return nodeList;
		}

        /// <summary>
        /// 检验当前节点是否是最后一个待处理节点
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="db"></param>
        /// <returns></returns>
        public static bool CheckNodeIsTheLastToDeal(ExamineDto dto,SqlSugarClient db)
		{
            List<TBL_QC_DEAL_NODE> nodeList = db.Queryable<TBL_QC_DEAL_NODE>()
                .Where(p => p.CMAIN_ID == dto.Id && p.CNAME.Equals(dto.NodeName)).ToList();

            int unDealNodeCount = nodeList.Count(p => p.CIS_DEAL == 0);
            // 多于一个节点未处理人，表示该节点未完成
            if (unDealNodeCount > 1) return false;
           
            unDealNodeCount = nodeList.Count(p => p.CIS_DEAL == 0 && p.CDEAL_USER_NAME.Equals(dto.UserName));

            // 未处理人为当前用户
            if (unDealNodeCount > 0) return true;

            return false;
		}
	}
}
