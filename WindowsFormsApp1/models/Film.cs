using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.models
{
    internal class Film
    {
        private int _id;
        private string _title;
        private string _description;
        private string _releaseYear;
        private int _languageId;
        private int _originalLanguageId;
        private int _rentalDuration;
        private decimal _rentalRate;
        private int _length;
        private decimal _replacementCost;
        private string _rating;
        private int _specialFeatures;
        private string _lastUpdate;

        public int id { get; set; }
        public string title{ get; set; }
        public string description { get; set; }
        public DateTime releaseYear { get; set; }
        public int languageId { get; set; }
        public int originalLanguageId { get; set; }
        public int rentalDuration { get; set; }
        public decimal rentalRate { get; set; }
        public int length { get; set; }
        public decimal replacementCost { get; set; }
        public string rating { get; set; }
        public int specialFeatures { get; set; }
        public DateTime lastUpdate { get; set; }

        public Film(int _id, string _title, string _description, DateTime _releaseYear, int _languageId, int _originalLanguageId, int _rentalDuration, decimal _rentalRate, int _length,decimal _replacementCost, string _rating, int _specialFeatures, DateTime _lastUpdate)
        {
            this.id = _id;
            this.title = _title;
            this.description = _description;
            this.releaseYear = _releaseYear;
            this.languageId = _languageId;
            this.originalLanguageId = _originalLanguageId;
            this.rentalDuration = _rentalDuration;
            this.rentalRate = _rentalRate;
            this.length = _length;
            this.replacementCost = _replacementCost;
            this.rating = _rating;
            this.specialFeatures = _specialFeatures;
            this.lastUpdate = _lastUpdate;
        
        }
    }
}
