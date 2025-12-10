using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace ProyectoFinal.SistemaReparaciones.Views
{
    public partial class Inicio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["usuario"] == null)
            {
                Response.Redirect("Login.aspx");
            }
        }

        protected void btnClientes_Click(object sender, EventArgs e)
        {
            Response.Redirect("Clientes.aspx");
        }

        protected void btnTecnicos_Click(object sender, EventArgs e)
        {
            Response.Redirect("Tecnicos.aspx");
        }

        protected void btnEquipos_Click(object sender, EventArgs e)
        {
            Response.Redirect("Equipos.aspx");
        }

        protected void btnReparaciones_Click(object sender, EventArgs e)
        {
            Response.Redirect("Reparaciones.aspx");
        }
    }
}
