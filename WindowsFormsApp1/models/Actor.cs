using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.models
{
    internal class Actor
    {
        private int _id;
        private string _firstName;
        private string _lastName;
        private string _lastUpdate;

        public int actor_id { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public DateTime last_update { get; set; }
     public Actor(int _id, string _firstName, string _lastName, DateTime _lastUpdate)
        {
            this.actor_id = _id;
            this.first_name = _firstName;
            this.last_name = _lastName;
            this.last_update = _lastUpdate;
        }

       
    }
 }
    
