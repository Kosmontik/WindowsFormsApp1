using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.models
{
    internal class Store
    {

        private int _id;
        private int _managerStaffId;
        private int _addressId;
        private string _lastUpdate;

        public int id { get; set; }
        public int managerStaffId { get; set; }
        public int addressId { get; set; }
        public DateTime lastUpdate { get; set; }

        public Store(int _id, int _managerStaffId, int _addressId, DateTime _lastUpdate)
        {
            this.id = _id;
            this.managerStaffId = _managerStaffId;
            this.addressId = _addressId;
            this.lastUpdate = _lastUpdate;

        }
    }
}