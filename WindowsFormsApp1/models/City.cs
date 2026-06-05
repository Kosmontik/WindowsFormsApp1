using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.models
{
    internal class City
    {
        private int _id;
        private string _city;
        private string _countryId;
        private string _lastUpdate;

        public int id { get; set; }
        public string city { get; set; }
        public int countryId { get; set; }
        public DateTime lastUpdate { get; set; }
        public City(int _id, string _city, int _countryId, DateTime _lastUpdate)
        {
            this.id = _id;
            this.city = _city;
            this.countryId = _countryId;
            this.lastUpdate = _lastUpdate;
        }
    }
}