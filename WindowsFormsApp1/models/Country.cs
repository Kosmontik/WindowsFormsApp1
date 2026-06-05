using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.models
{
    internal class Country
    {
        private int _id;
        private string _country;
        private string _lastUpdate;

        public int id { get; set; }
        public string country { get; set; }
        public DateTime lastUpdate { get; set; }

        public Country(int _id, string _country, DateTime _lastUpdate)
        {
            this.id = _id;
            this.country = _country;
            this.lastUpdate = _lastUpdate;
        }
    }
}
