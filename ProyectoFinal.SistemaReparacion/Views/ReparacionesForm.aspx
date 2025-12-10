<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReparacionesForm.aspx.cs" Inherits="ProyectoFinal.SistemaReparaciones.Views.ReparacionesForm" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Formulario de Reparaciones</title>
</head>
<body>
    <form id="form1" runat="server">

        <h2>Formulario Reparación</h2>

        <asp:HiddenField ID="hfIdReparacion" runat="server" />

        <div>
            <label>Cliente:</label>
            <asp:DropDownList ID="ddlClientes" runat="server"></asp:DropDownList>
        </div>

        <br />

        <div>
            <label>Equipo:</label>
            <asp:DropDownList ID="ddlEquipos" runat="server"></asp:DropDownList>
        </div>

        <br />

        <div>
            <label>Técnico Asignado:</label>
            <asp:DropDownList ID="ddlTecnicos" runat="server"></asp:DropDownList>
        </div>

        <br />

        <div>
            <label>Diagnóstico:</label>
            <asp:TextBox ID="txtDiagnostico" runat="server" TextMode="MultiLine" Rows="3" Columns="40"></asp:TextBox>
        </div>

        <br />

        <div>
            <label>Estado:</label>
            <asp:DropDownList ID="ddlEstado" runat="server">
                <asp:ListItem Value="Ingresado">Ingresado</asp:ListItem>
                <asp:ListItem Value="En reparación">En reparación</asp:ListItem>
                <asp:ListItem Value="Listo">Listo</asp:ListItem>
                <asp:ListItem Value="Entregado">Entregado</asp:ListItem>
            </asp:DropDownList>
        </div>

        <br />

        <div>
            <label>Costo:</label>
            <asp:TextBox ID="txtCosto" runat="server"></asp:TextBox>
        </div>

        <br />

        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />

        <br /><br />

        <a href="Reparaciones.aspx">Volver</a>

    </form>
</body>
</html>

