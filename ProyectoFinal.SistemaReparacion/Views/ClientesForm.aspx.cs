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
    public partial class ClientesForm : System.Web.UI.Page
    {
        Database db = new Database();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    if (int.TryParse(Request.QueryString["id"], out int id))
                    {
                        CargarDatos(id);
                    }
                }
            }
        }

        void CargarDatos(int id)
        {
            SqlParameter[] p = { new SqlParameter("@id_cliente", id) };
            DataTable dt = db.ExecuteQuery("sp_Clientes_Obtener", p);
            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                hfId.Value = row["id_cliente"].ToString();
                txtNombre.Text = row["nombre"].ToString();
                txtCorreo.Text = row["correo"].ToString();
                txtTelefono.Text = row["telefono"].ToString();
                txtDireccion.Text = row["direccion"].ToString();
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            object idParam = string.IsNullOrEmpty(hfId.Value) ? (object)DBNull.Value : int.Parse(hfId.Value);

            SqlParameter[] p =
            {
                new SqlParameter("@id_cliente", idParam),
                new SqlParameter("@nombre", txtNombre.Text.Trim()),
                new SqlParameter("@correo", string.IsNullOrEmpty(txtCorreo.Text) ? (object)DBNull.Value : txtCorreo.Text.Trim()),
                new SqlParameter("@telefono", string.IsNullOrEmpty(txtTelefono.Text) ? (object)DBNull.Value : txtTelefono.Text.Trim()),
                new SqlParameter("@direccion", string.IsNullOrEmpty(txtDireccion.Text) ? (object)DBNull.Value : txtDireccion.Text.Trim())
            };

            db.ExecuteNonQuery("sp_Clientes_Guardar", p);

            Response.Redirect("Clientes.aspx");
        }
    }
}
