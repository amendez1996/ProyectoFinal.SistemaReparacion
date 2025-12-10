using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using ProyectoFinal.SistemaReparaciones.Models;
using System.Data;
using System.Data.SqlClient;

namespace ProyectoFinal.SistemaReparaciones.Views
{
    public partial class Equipos : System.Web.UI.Page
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
                    EliminarEquipo(id);
                }
            }
        }

        void CargarTabla()
        {
            DataTable dt = db.ExecuteQuery("sp_Equipos_Listar", null);
            GridEquipos.DataSource = dt;
            GridEquipos.DataBind();
        }

        void EliminarEquipo(int id)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@id_equipo", id)
            };

            db.ExecuteNonQuery("sp_Equipos_Eliminar", p);

            Response.Redirect("Equipos.aspx");
        }
    }
}