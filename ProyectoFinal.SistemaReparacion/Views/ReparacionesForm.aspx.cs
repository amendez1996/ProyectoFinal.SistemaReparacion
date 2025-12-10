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
    public partial class ReparacionesForm : System.Web.UI.Page
    {
        Database db = new Database();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarClientes();
                CargarEquipos();
                CargarTecnicos();

                if (Request.QueryString["edit"] != null)
                {
                    int id = int.Parse(Request.QueryString["edit"]);
                    CargarDatos(id);
                }
            }
        }

        void CargarClientes()
        {
            DataTable dt = db.ExecuteQuery("sp_Clientes_Listar", null);
            ddlClientes.DataSource = dt;
            ddlClientes.DataTextField = "nombre";
            ddlClientes.DataValueField = "id_cliente";
            ddlClientes.DataBind();
        }

        void CargarEquipos()
        {
            DataTable dt = db.ExecuteQuery("sp_Equipos_Listar", null);
            ddlEquipos.DataSource = dt;
            ddlEquipos.DataTextField = "descripcion";
            ddlEquipos.DataValueField = "id_equipo";
            ddlEquipos.DataBind();
        }

        void CargarTecnicos()
        {
            DataTable dt = db.ExecuteQuery("sp_Tecnicos_Listar", null);
            ddlTecnicos.DataSource = dt;
            ddlTecnicos.DataTextField = "nombre";
            ddlTecnicos.DataValueField = "id_tecnico";
            ddlTecnicos.DataBind();
        }

        void CargarDatos(int id)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@id_reparacion", id)
            };

            DataTable dt = db.ExecuteQuery("sp_Reparaciones_Obtener", p);

            if (dt.Rows.Count > 0)
            {
                hfIdReparacion.Value = id.ToString();

                ddlClientes.SelectedValue = dt.Rows[0]["id_cliente"].ToString();
                ddlEquipos.SelectedValue = dt.Rows[0]["id_equipo"].ToString();
                ddlTecnicos.SelectedValue = dt.Rows[0]["id_tecnico"].ToString();

                txtDiagnostico.Text = dt.Rows[0]["diagnostico"].ToString();
                ddlEstado.SelectedValue = dt.Rows[0]["estado"].ToString();
                txtCosto.Text = dt.Rows[0]["costo"].ToString();
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@id_reparacion", string.IsNullOrEmpty(hfIdReparacion.Value) ? (object)DBNull.Value : int.Parse(hfIdReparacion.Value)),
                new SqlParameter("@id_cliente", ddlClientes.SelectedValue),
                new SqlParameter("@id_equipo", ddlEquipos.SelectedValue),
                new SqlParameter("@id_tecnico", ddlTecnicos.SelectedValue),
                new SqlParameter("@diagnostico", txtDiagnostico.Text),
                new SqlParameter("@estado", ddlEstado.SelectedValue),
                new SqlParameter("@costo", decimal.Parse(txtCosto.Text))
            };

            db.ExecuteNonQuery("sp_Reparaciones_Guardar", p);

            Response.Redirect("Reparaciones.aspx");
        }
    }
}
