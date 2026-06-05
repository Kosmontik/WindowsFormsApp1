using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.models
{
    internal class FilmText
    {
        private int _id;
        private string _title;
        private string _description;
        public int id { get; set; }
        public string title { get; set; }
        public string description { get; set; }

        public FilmText(int _id, string _title, string _description)
        {
            this.id = _id;
            this.title = _title;
            this.description = _description;
    
        }
    }
}
