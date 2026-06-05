using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.models
{
    internal class Rental
    {
        private int _id;
        private string _rentalDate;
        private int _inventoryId;
        private int _costomerId;
        private string _returnDate;
        private int _staffId;
        private string _lastUpdate;

        public int id { get; set; }
        public string rentalDate { get; set; }
        public int inventoryId { get; set; }
        public int costomerId { get; set; }
        public string returnDate { get; set; }
        public int staffId { get; set; }
        public DateTime lastUpdate { get; set; }

        public Rental(int _id, string _rentalDate, int _inventoryId, int _costomerId, string _returnDate,int _staffId, DateTime _lastUpdate)
        {
            this.id = _id;
            this.rentalDate = _rentalDate;
            this.inventoryId = _inventoryId;
            this.costomerId = _costomerId;
            this.returnDate = _returnDate;
            this.staffId = _staffId;
            this.lastUpdate = _lastUpdate;

        }
    }
}
s