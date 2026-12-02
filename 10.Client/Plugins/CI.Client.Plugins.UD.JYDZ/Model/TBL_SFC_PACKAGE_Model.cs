using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CI.Client.Common.Model;
using CI.Client.Infrastructure;

namespace CI.Client.Plugins.UD.JY.FP.Package.Model
{
   public class TBL_SFC_PACKAGE_Model : ModelBase
    {

       // public long CID { get; set; }
        public DateTime CPACKING_TIME { get; set; }
        public string INNER_BOX { get; set; }
        public string OUTER_BOX { get; set; }
        public decimal CQTY { get; set; }

        public decimal? OUTER_QTY { get; set; }
        public string CITEM_NO { get; set; }
        public string CORDER_NO { get; set; }
        public string CCYCLE { get; set; }
        public string CBATCH_NUMBER { get; set; }
        public string CCUSTOMER_CODE { get; set; }

        public string IsChecked { get; set; }

        //条码
        public string CCUSTOMER_MODEL { get; set; }
        public string CCUSTOMER_MATERIAL { get; set; }

        public string CREMARK { get; set; }

        string _CIS_CHECKED = "N";
        public string CIS_CHECKED
        {
            get
            {
                return _CIS_CHECKED;
            }
            set
            {
                _CIS_CHECKED = value;
                OnPropertyChanged("CIS_CHECKED");
            }
        }
    }
}
