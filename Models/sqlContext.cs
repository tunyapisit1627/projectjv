using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
namespace projectjv.Models
{
	public class sqlContext
	{
        public string ConnectionString { get; set; }

        public sqlContext(string connectionString)
        {
            this.ConnectionString = connectionString;
        }

        private MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
        public List<showfrid> GetAllAlbums()
        {
            List<showfrid> list = new List<showfrid>();

            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("select * from rfid", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new showfrid()
                        {
                            /*
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            ArtistName = reader["ArtistName"].ToString(),
                            Price = Convert.ToInt32(reader["Price"]),
                            Genre = reader["genre"].ToString()*/
                        });
                    }
                }
            }
            return list;
        }
    }
}

