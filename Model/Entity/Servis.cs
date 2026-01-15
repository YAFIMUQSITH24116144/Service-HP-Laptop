using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_HP_Laptop.Model.Entity
{
    public class Servis
    {
        public int Id { get; set; }
        public int PerangkatId { get; set; }
        public string Kerusakan { get; set; }
        public string Status { get; set; }
        public int Biaya { get; set; }

    }
}
