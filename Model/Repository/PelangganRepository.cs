using Service_HP_Laptop.Model.Context;
using Service_HP_Laptop.Model.Repository;
using Service_HP_Laptop.Model.Entity;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Service_HP_Laptop.Model.Repository
{
    public class PelangganRepository
    {
        private SqlConnection _conn;

        public PelangganRepository(DbContext ctx)
        {
            _conn = ctx.Conn;
        }

        public int Insert(Pelanggan p)
        {
            string sql = "INSERT INTO Pelanggan VALUES (@n,@h,@a)";
            SqlCommand cmd = new SqlCommand(sql, _conn);
            cmd.Parameters.AddWithValue("@n", p.Nama);
            cmd.Parameters.AddWithValue("@h", p.NoHp);
            cmd.Parameters.AddWithValue("@a", p.Alamat);

            _conn.Open();
            int r = cmd.ExecuteNonQuery();
            _conn.Close();
            return r;
        }

        public List<Pelanggan> GetAll()
        {
            List<Pelanggan> list = new List<Pelanggan>();
            string sql = "SELECT * FROM Pelanggan";
            SqlCommand cmd = new SqlCommand(sql, _conn);

            _conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new Pelanggan
                {
                    Id = (int)dr["Id"],
                    Nama = dr["Nama"].ToString(),
                    NoHp = dr["NoHp"].ToString(),
                    Alamat = dr["Alamat"].ToString()
                });
            }
            _conn.Close();
            return list;
        }
    }
}
