using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.models
{
    internal class FilmCategory
    {
        private int _id;
        private int _categoryId;
        private string _lastUpdate;


        public int id { get; set; }
        public int categoryId { get; set; }
        public DateTime lastUpdate { get; set; }

        public FilmCategory(int _id, int _categoryId,  DateTime _lastUpdate)
        {
            this.id = _id;
            this.categoryId = _categoryId;
            this.lastUpdate = _lastUpdate;
        }

    }
}
