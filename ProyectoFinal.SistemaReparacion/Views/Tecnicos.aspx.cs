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
    public partial class Tecnicos : System.Web.UI.Page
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
                    EliminarTecnico(id);
                }
            }
        }

        void CargarTabla()
        {
            DataTable dt = db.ExecuteQuery("sp_Tecnicos_Listar", null);
            GridTecnicos.DataSource = dt;
            GridTecnicos.DataBind();
        }

        void EliminarTecnico(int id)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@id_tecnico", id)
            };

            db.ExecuteNonQuery("sp_Tecnicos_Eliminar", p);

            Response.Redirect("Tecnicos.aspx");
        }
    }
}
