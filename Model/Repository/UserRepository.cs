using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Service_HP_Laptop.Model.Context;
using Service_HP_Laptop.Model.Entity;

namespace Service_HP_Laptop.Model.Repository
{
    public class UserRepository
    {
        private SqlConnection _conn;

        public UserRepository(DbContext ctx)
        {
            _conn = ctx.Conn;
        }

        public User Login(string username, string password)
        {
            User user = null;
            string sql = "SELECT * FROM [User] WHERE Username=@u AND Password=@p";

            SqlCommand cmd = new SqlCommand(sql, _conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);

            _conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                user = new User
                {
                    Id = (int)dr["Id"],
                    Username = dr["Username"].ToString()
                };
            }
            _conn.Close();
            return user;
        }
    }
}
