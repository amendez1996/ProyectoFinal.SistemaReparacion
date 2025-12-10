using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace ProyectoFinal.SistemaReparaciones.Models
{
    public class Database
    {
        private readonly string connectionString;

        public Database()
        {
            connectionString = ConfigurationManager.ConnectionStrings["cn"].ConnectionString;
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

   
        public DataTable ExecuteQuery(string spName, SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();

            using (SqlConnection cn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(spName, cn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                da.Fill(dt);
            }

            return dt;
        }

       
        public int ExecuteNonQuery(string spName, SqlParameter[] parameters)
        {
            using (SqlConnection cn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(spName, cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

     
        public DataRow ExecuteQueryRow(string spName, SqlParameter[] parameters)
        {
            DataTable dt = ExecuteQuery(spName, parameters);
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }
    }
}