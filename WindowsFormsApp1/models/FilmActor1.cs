using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.models
{
    internal class FilmActor1
    {
        private int _id;
        private int _filmId;
        private string _lastUpdate;

        public int id { get; set; }
        public int filmId { get; set; }
        public DateTime lastUpdate { get; set; }

        public FilmActor1(int _id, int _filmId, DateTime _lastUpdate)
        {
            this.id = _id;
            this.filmId = _filmId;
            this.lastUpdate = _lastUpdate;
        }
    }
}

