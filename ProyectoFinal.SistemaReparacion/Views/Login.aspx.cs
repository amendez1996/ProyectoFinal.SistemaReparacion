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
    public partial class Login : System.Web.UI.Page
    {
        Database db = new Database();

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@correo", txtUsuario.Text),
                new SqlParameter("@clave", txtClave.Text)
            };

            DataTable dt = db.ExecuteQuery("sp_Usuarios_Login", p);

            if (dt.Rows.Count == 1)
            {
                // Guardamos la sesión
                Session["UsuarioID"] = dt.Rows[0]["UsuarioID"].ToString();
                Session["Nombre"] = dt.Rows[0]["Nombre"].ToString();
                Session["Rol"] = dt.Rows[0]["Rol"].ToString();

                Response.Redirect("Inicio.aspx");
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                    "alert('Correo o contraseña incorrectos');", true);
            }
        }
    }
}

