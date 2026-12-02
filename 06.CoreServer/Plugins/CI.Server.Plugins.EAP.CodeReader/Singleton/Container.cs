using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using SqlSugar;
using System.Security.Cryptography;

namespace CI.Server.Plugins.EAP.CodeReader.Singleton
{
    public class Container
    {
        private static Container _container;
        private static readonly object _lock = new object();

      
        private List<TBL_EAP_CODE_READER> _codeReaderList = new List<TBL_EAP_CODE_READER>();
        private Container(SqlSugarClient db) {

            _codeReaderList = db.Queryable<TBL_EAP_CODE_READER>().ToList();
        }

        public static Container GetInstance(SqlSugarClient db)
        {
            lock (_lock)
            { 
                if(_container == null)
                {
                    _container = new Container(db);
                }
            }
            return _container;
        }

        public List<TBL_EAP_CODE_READER> CodeReaders
        {
            get { return  _codeReaderList; }
        }
    }
}
