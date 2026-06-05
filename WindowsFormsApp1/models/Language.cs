using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.models
{
    internal class Language
    {
        private int _id;
        private string _name;
        private string _lastUpdate;

        public int id { get; set; }
        public string name { get; set; }
        public DateTime lastUpdate { get; set; }

        public Language(int _id, string _name,  DateTime _lastUpdate)
        {
            this.id = _id;
            this.name = _name;
            this.lastUpdate = _lastUpdate;
        }
    }
}
