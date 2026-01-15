using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_HP_Laptop.Model.Entity
{
    public class Pembayaran
    {
        public int Id { get; set; }
        public int ServisId { get; set; }
        public string Tanggal { get; set; }
        public int Total { get; set; }

    }
}
