using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.models
{
    internal class Customer
    {
        private int _id;
        private int _storeId;
        private string _firstName;
        private string _lastName;
        private string _email;
        private int _addressId;
        private int _active;
        private string _createDate;
        private string _lastUpdate;
    
        public int id { get; set; }
        public int storeId { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string email { get; set; }
        public int addressId { get; set; }
        public int active { get; set; }
        public DateTime createDate { get; set; }
        public DateTime lastUpdate { get; set; }

        public Customer(int _id,int _storeId, string _firstName, string _lastName, string _email, int _addressId, int _active, DateTime _createDate, DateTime _lastUpdate)
        {
            this.id = _id;
            this.storeId = _storeId;
            this.firstName = _firstName;
            this.lastName = _lastName;
            this.email = _email;
            this.addressId = _addressId;
            this.active = _active;
            this.createDate = _createDate;
            this.lastUpdate = _lastUpdate;
        }
    }
}
