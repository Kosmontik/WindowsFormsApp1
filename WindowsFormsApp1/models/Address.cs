using MySql.Data.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.models
{
    internal class Address
    {
        private int _id;
        private string _address;
        private string _addressTwo;
        private string _district;
        private int _cityId;
        private string _postalCode;
        private string _phone;
        private string _lastUpdate;

        public int id { get; set; }
        public string address { get; set; }
        public string addressTwo { get; set; }
        public string district { get; set; }
        public int cityId { get; set; }
        public string postalCode { get; set; }
        public string phone { get; set; }

        public DateTime lastUpdate { get; set; }

        public Address(int _id, string _address, string _addressTwo, string _district, int _cityId, string _postalCode, string _phone,  DateTime _lastUpdate)
        {
            this.id = _id;
            this.address = _address;
            this.addressTwo= _addressTwo;
            this.district = _district;
            this.cityId= _cityId;
            this.postalCode= _postalCode;
            this.phone= _phone;
            this.lastUpdate= _lastUpdate;
          
        }

    }
}
