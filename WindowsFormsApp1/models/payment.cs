using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.models
{
    internal class Payment
    {
        private int _id;
        private int _customerId;
        private int _staffId;
        private int _rentalId;
        private decimal _amount;
        private string _paymentDate;
        private string _lastUpdate;

        public int id { get; set; }
        public int customerId { get; set; }
        public int staffId { get; set; }
        public int rentalId { get; set; }
        public decimal amount { get; set; }
        public DateTime paymentDate { get; set; }
        public DateTime lastUpdate { get; set; }

        public Payment(int _id, int _customerId,int _staffId, int _rentalId, decimal _amount, DateTime _paymentDate, DateTime _lastUpdate)
        {
            this.id = _id;
            this.customerId = _customerId;
            this.staffId = _staffId;
            this.rentalId = _rentalId;
            this.amount = _amount;
            this.paymentDate = _paymentDate;
            this.lastUpdate = _lastUpdate;
        }
    }
}
