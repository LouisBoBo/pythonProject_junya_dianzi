using CI.Server.Infrastructure;
using CI.Server.Infrastructure.BASE;
using CI.Server.Plugins.PCB.CNC.Models;
using SqlSugar;
using System.Security.Cryptography;

namespace CI.Server.Plugins.PCB.CNC.Singleton
{
    public class Container
    {
        private static Container _container;
        private static readonly object _lock = new object();

      
        private List<Temperatureinfo> _deviceList = new List<Temperatureinfo>();
        private Container(SqlSugarClient db) {

            _deviceList = db.Queryable<Temperatureinfo>().ToList();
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

        public List<Temperatureinfo> Devices
        {
            get { return  _deviceList; }
        }
    }
}
