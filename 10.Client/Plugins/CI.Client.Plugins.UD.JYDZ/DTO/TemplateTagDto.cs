
using CI.Client.Common.Model;
using System;
using System.Collections.Generic;

namespace CI.Client.Plugins.UD.JY.FP.Package
{
    public class TemplateTagDto
    {
        public string TemplateNo { get; set; } = "";
        public string TempatePath { get; set; } = "";

        public long TemplateId { get; set; }
        public List<KeyValueDto> TagList { get; set; }
    }

    public class KeyValueDto : ModelBase
    {        
        private string key;
        public string Key
        {
            get { return key; }
            set { key = value; OnPropertyChanged("Key"); }
        }

        
        private string _value;
        public string Value
        {
            get { return _value?.Trim(); }
            set { 
                _value = value?.Trim();
                OnPropertyChanged("Value"); 
            }
        }


        
        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; OnPropertyChanged("Name"); }
        }

        private long id;

        public long Id
        {
            get { return id; }
            set { id = value; OnPropertyChanged("Id"); }
        }


        
        private int valueType;

        public int ValueType
        {
            get { return valueType; }
            set { valueType = value; OnPropertyChanged("ValueType"); }
        }

        private string  functionDef;

        public string FunctionDef
		{
            get { return functionDef; }
            set { functionDef = value; OnPropertyChanged("FunctionDef"); }
        }

        private int functionType;

        public int FunctionType
		{
            get { return functionType; }
            set { functionType = value; OnPropertyChanged("FunctionType"); }
        }

    }
}
