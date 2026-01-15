using Service_HP_Laptop.Model.Context;
using Service_HP_Laptop.Model.Entity;
using Service_HP_Laptop.Model.Repository;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_HP_Laptop.Controller
{
    public class PelangganController
    {
        private PelangganRepository repo;

        public PelangganController()
        {
            repo = new PelangganRepository(new DbContext());
        }

        public int Create(Pelanggan p)
        {
            return repo.Insert(p);
        }

        public List<Pelanggan> ReadAll()
        {
            return repo.GetAll();
        }
    }
}
