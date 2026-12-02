using Org.BouncyCastle.Bcpg.OpenPgp;
using System.Data;
using System.DirectoryServices.Protocols;

namespace CI.Server.Plugins.PCB.Package.JYDZ.Dto
{
    public class TemplateTagDto
    {
        public string TemplateNo { get; set; } = "";
        public string TempatePath { get; set; } = "";

        public long TemplateId { get; set; }
        public List<KeyValueDto> TagList { get; set; }
    }

    public class KeyValueDto
    {
        public string  Key { get; set; }
        public string  Value { get; set; }
        public string Name { get; set; }

        public long Id { get; set; }

        public int ValueType { get; set; }

        public int FunctionType { get; set; }
        public string FunctionDef { get; set; }
    }
}
