using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CI.Server.Plugins.UD.JYDZ
{
    public class XRAY_MODEL
    {
        public string LotNo { get; set; }
        public string ItemNO { get; set; }
        public double? BatchPanelCount { get; set; }
        public string Layer { get; set; }
        public double? PanelLength { get; set; }
        public double? PanelWidth { get; set; }
        public string PanelThickness { get; set; }
        public string PanelThicknessCopper { get; set; }
        public string IsCross { get; set; }
        public string IsComplement { get; set; }
    }

    
}
