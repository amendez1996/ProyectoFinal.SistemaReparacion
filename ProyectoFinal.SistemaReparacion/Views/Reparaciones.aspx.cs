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
    public partial class Reparaciones : System.Web.UI.Page
    {
        Database db = new Database();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarTabla();

                if (Request.QueryString["delete"] != null)
                {
                    int id = int.Parse(Request.QueryString["delete"]);
                    Eliminar(id);
                }
            }
        }

        void CargarTabla()
        {
            DataTable dt = db.ExecuteQuery("sp_Reparaciones_Listar", null);
            GridReparaciones.DataSource = dt;
            GridReparaciones.DataBind();
        }

        void Eliminar(int id)
        {
            SqlParameter[] p = {
                new SqlParameter("@id_reparacion", id)
            };

            db.ExecuteNonQuery("sp_Reparaciones_Eliminar", p);
            Response.Redirect("Reparaciones.aspx");
        }
    }
}
