using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.models
{
    internal class Staff
    {

        private int _id;
        private string _firstName;
        private int _addressId;
        // public ... picture { get; set; } Blob
        private string _email;
        private int _storeId;
        private int _active;
        private string _username;
        private string _password;
        private string _lastUpdate;

        public int id { get; set; }
        public string firstName { get; set; }
        public int addressId { get; set; }
        // public ... picture { get; set; } Blob
        public string email { get; set; }
        public int storeId { get; set; }
        public int active { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public DateTime lastUpdate { get; set; }

        public Staff(int _id, string _firstName , int _addressId, string _email, int _storeId, int _active, string _username, string _password, DateTime _lastUpdate)
        {
            this.id = _id;
            this.firstName = _firstName;
            this.addressId = _addressId;
            this.email = _email;
            this.storeId = _storeId;
            this.active = _active;
            this.username = _username;
            this.password = _password;
            this.lastUpdate = _lastUpdate;
        }
    }
}
