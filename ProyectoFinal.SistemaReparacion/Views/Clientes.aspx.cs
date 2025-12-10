using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using ProyectoFinal.SistemaReparaciones.Models;

namespace ProyectoFinal.SistemaReparaciones.Views
{
    public partial class Clientes : System.Web.UI.Page
    {
        Database db = new Database();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarTabla();

                if (Request.QueryString["delete"] != null)
                {
                    if (int.TryParse(Request.QueryString["delete"], out int id))
                    {
                        EliminarCliente(id);
                    }
                }
            }
        }

        void CargarTabla()
        {
            DataTable dt = db.ExecuteQuery("sp_Clientes_Listar", null);
            GridClientes.DataSource = dt;
            GridClientes.DataBind();
        }

        void EliminarCliente(int id)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@id_cliente", id)
            };

            db.ExecuteNonQuery("sp_Clientes_Eliminar", p);
            Response.Redirect("Clientes.aspx");
        }
    }
}
