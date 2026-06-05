using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.models
{
    internal class Inventory
    {
        private int _id;
        private int _filmId;
        private int _storeId;
        private string _lastUpdate;
        public int id { get; set; }
        public int filmId { get; set; }
        public int storeId { get; set; }
        public DateTime lastUpdate { get; set; }

        public Inventory(int _id, int _filmId, int _storeId, DateTime _lastUpdate)
        {
            this.id = _id;
            this.filmId = _filmId;
            this.storeId = _storeId;
            this.lastUpdate = _lastUpdate;
        }
    }
}
