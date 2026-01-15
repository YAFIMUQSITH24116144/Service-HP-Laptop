using Service_HP_Laptop.Model.Context;
using Service_HP_Laptop.Model.Entity;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_HP_Laptop.Model.Repository
{
    public class ServisRepository
    {
        private SqlConnection _conn;

        public ServisRepository(DbContext ctx)
        {
            _conn = ctx.Conn;
        }

        // ================= CREATE =================
        public int Insert(Servis s)
        {
            int result;

            string sql = @"INSERT INTO Servis
                           (PerangkatId, Kerusakan, Status, Biaya)
                           VALUES (@p, @k, @s, @b)";

            _conn.Open();
            SqlCommand cmd = new SqlCommand(sql, _conn);
            cmd.Parameters.AddWithValue("@p", s.PerangkatId);
            cmd.Parameters.AddWithValue("@k", s.Kerusakan);
            cmd.Parameters.AddWithValue("@s", s.Status);
            cmd.Parameters.AddWithValue("@b", s.Biaya);

            result = cmd.ExecuteNonQuery();
            _conn.Close();

            return result;
        }

        // ================= UPDATE =================
        public int Update(Servis s)
        {
            int result;

            string sql = @"UPDATE Servis SET
                           PerangkatId = @p,
                           Kerusakan = @k,
                           Status = @s,
                           Biaya = @b
                           WHERE Id = @id";

            _conn.Open();
            SqlCommand cmd = new SqlCommand(sql, _conn);
            cmd.Parameters.AddWithValue("@id", s.Id);
            cmd.Parameters.AddWithValue("@p", s.PerangkatId);
            cmd.Parameters.AddWithValue("@k", s.Kerusakan);
            cmd.Parameters.AddWithValue("@s", s.Status);
            cmd.Parameters.AddWithValue("@b", s.Biaya);

            result = cmd.ExecuteNonQuery();
            _conn.Close();

            return result;
        }

        // ================= DELETE =================
        public int Delete(int id)
        {
            int result;

            string sql = "DELETE FROM Servis WHERE Id = @id";

            _conn.Open();
            SqlCommand cmd = new SqlCommand(sql, _conn);
            cmd.Parameters.AddWithValue("@id", id);

            result = cmd.ExecuteNonQuery();
            _conn.Close();

            return result;
        }

        // ================= READ =================
        public List<Servis> GetAll()
        {
            List<Servis> list = new List<Servis>();

            string sql = "SELECT * FROM Servis";

            _conn.Open();
            SqlCommand cmd = new SqlCommand(sql, _conn);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new Servis
                {
                    Id = (int)dr["Id"],
                    PerangkatId = (int)dr["PerangkatId"],
                    Kerusakan = dr["Kerusakan"].ToString(),
                    Status = dr["Status"].ToString(),
                    Biaya = (int)dr["Biaya"]
                });
            }

            _conn.Close();
            return list;
        }
    }
}
