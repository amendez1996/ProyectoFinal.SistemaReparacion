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
    public partial class EquiposForm : System.Web.UI.Page
    {
        Database db = new Database();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    int id = int.Parse(Request.QueryString["id"]);
                    CargarDatos(id);
                }
            }
        }

        void CargarDatos(int id)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@id_equipo", id)
            };

            DataTable dt = db.ExecuteQuery("sp_Equipos_Obtener", p);

            if (dt.Rows.Count > 0)
            {
                txtId.Value = dt.Rows[0]["id_equipo"].ToString();
                txtDescripcion.Text = dt.Rows[0]["descripcion"].ToString();
                txtTipo.Text = dt.Rows[0]["tipo"].ToString();
                txtMarca.Text = dt.Rows[0]["marca"].ToString();
                txtModelo.Text = dt.Rows[0]["modelo"].ToString();
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@id_equipo", txtId.Value == "" ? (object)DBNull.Value : int.Parse(txtId.Value)),
                new SqlParameter("@descripcion", txtDescripcion.Text),
                new SqlParameter("@tipo", txtTipo.Text),
                new SqlParameter("@marca", txtMarca.Text),
                new SqlParameter("@modelo", txtModelo.Text)
            };

            db.ExecuteNonQuery("sp_Equipos_Guardar", p);

            Response.Redirect("Equipos.aspx");
        }
    }
}
