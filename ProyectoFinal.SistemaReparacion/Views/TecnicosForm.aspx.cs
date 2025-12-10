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
    public partial class TecnicosForm : System.Web.UI.Page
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
                new SqlParameter("@id_tecnico", id)
            };

            DataTable dt = db.ExecuteQuery("sp_Tecnicos_Obtener", p);

            if (dt.Rows.Count > 0)
            {
                txtId.Value = dt.Rows[0]["id_tecnico"].ToString();
                txtNombre.Text = dt.Rows[0]["nombre"].ToString();
                txtTelefono.Text = dt.Rows[0]["telefono"].ToString();
                txtEspecialidad.Text = dt.Rows[0]["especialidad"].ToString();
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@id_tecnico", txtId.Value == "" ? (object)DBNull.Value : int.Parse(txtId.Value)),
                new SqlParameter("@nombre", txtNombre.Text),
                new SqlParameter("@telefono", txtTelefono.Text),
                new SqlParameter("@especialidad", txtEspecialidad.Text)
            };

            db.ExecuteNonQuery("sp_Tecnicos_Guardar", p);

            Response.Redirect("Tecnicos.aspx");
        }
    }
}
