using CI.Server.Infrastructure;
using SqlSugar;
using System.ComponentModel.DataAnnotations;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    /// <summary>
    /// 工作中心实体 [移植时间：2024-8-10]
    /// </summary>
    [SugarTable("TBL_BD_WC")]
    public class TBL_BD_WC_INFO : ModelBase
    {
        /// <summary>
        /// 编号，唯一
        /// </summary>
        [MaxLength(256)]
        public string CWC_NO { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [MaxLength(256)]
        public string CWC_NAME { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [MaxLength(256)]
        public string CWC_DESC { get; set; } = "";

        /// <summary>
        /// 类别，取于数据字典编码
        /// </summary>
        public long? CWC_TYPE { get; set; }

        /// <summary>
        /// 类别名称
        /// </summary>
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CWC_TYPE_NAME { get; set; }

        /// <summary>
        /// 来源ID
        /// </summary>
        public long? CSOURCE_ID { get; set; }

        /// <summary>
        /// 映射ID
        /// </summary>
        public long? CMAP_ID { get; set; }

        /// <summary>
        /// 父ID
        /// </summary>
        public long CPARENT { get; set; }
        /// <summary>
        /// 父级编号
        /// </summary>
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CPARENT_WC_NO { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int CSEQ { get; set; }

        /// <summary>
        /// 工作中心ID路径
        /// </summary>
        public string CPATH { get; set; }

        /// <summary>
        /// 工作中心名称路径
        /// </summary>
        public string CNAME_PATH { get; set; }

        /// <summary>
        /// 排产中心
        /// </summary>
        public char CIS_SCHEDULE { get; set; } = 'N';

        /// <summary>
        /// 是否统计
        /// </summary>
        public char CIS_STATS { get; set; } = 'N';

        /// <summary>
        /// 工站工艺两路线标志
        /// </summary>
        public string CWC_ROUTE_TAG { get; set; } = "S";

        /// <summary>
        /// 是否叶子节点
        /// </summary>
        public char CIS_LEAF { get; set; } = 'N';

        /// <summary>
        /// 父工作中心
        /// </summary>
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public TBL_BD_WC_INFO Parent { get; set; }

        /// <summary>
        /// 子工作中心列表
        /// </summary>
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public IList<TBL_BD_WC_INFO> Children { get; set; }

        /// <summary>
        /// 组合树
        /// </summary>
        /// <param name="coll">收藏</param>
        public static void ComTree(ICollection<TBL_BD_WC_INFO> coll)
        {
            ComChildrenTree(coll, 0);
            ComParentTree(coll);
        }

        /// <summary>
        /// 组合子树
        /// </summary>
        /// <param name="coll">收藏</param>
        /// <param name="parent">父ID</param>
        /// <returns>子工作中心列表</returns>
        private static IList<TBL_BD_WC_INFO> ComChildrenTree(ICollection<TBL_BD_WC_INFO> coll, long parent = 0)
        {
            if (coll == null || coll.Count == 0)
            {
                return null;
            }

            var list = coll.Where(p => p.CPARENT == parent).ToList();
            if (list == null || list.Count == 0)
            {
                return null;
            }

            foreach (var item in list)
            {
                item.Children = ComChildrenTree(coll, item.CID);
            }

            return null;
        }

        /// <summary>
        /// 组合父树
        /// </summary>
        /// <param name="coll">收藏</param>
        /// <param name="parent">父工作中心</param>
        private static void ComParentTree(ICollection<TBL_BD_WC_INFO> coll, TBL_BD_WC_INFO parent = null)
        {
            if (coll == null || coll.Count == 0)
            {
                return;
            }

            foreach (var item in coll)
            {
                item.Parent = parent;
                if (item.Children == null || item.Children.Count == 0)
                {
                    continue;
                }

                ComParentTree(item.Children, item);
            }
        }
    }
}
