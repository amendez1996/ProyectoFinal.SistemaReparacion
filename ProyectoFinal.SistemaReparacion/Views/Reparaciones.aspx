<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Reparaciones.aspx.cs" Inherits="ProyectoFinal.SistemaReparaciones.Views.Reparaciones" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Reparaciones</title>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Lista de Reparaciones</h2>

        <a href="ReparacionesForm.aspx">Nueva Reparación</a>
        <br /><br />

        <asp:GridView ID="GridReparaciones" runat="server" AutoGenerateColumns="false" CssClass="table">
            <Columns>

                <asp:BoundField DataField="id_reparacion" HeaderText="ID" />

                <asp:BoundField DataField="cliente" HeaderText="Cliente" />

                <asp:BoundField DataField="equipo" HeaderText="Equipo" />

                <asp:BoundField DataField="tecnico" HeaderText="Técnico" />

                <asp:BoundField DataField="estado" HeaderText="Estado" />

                <asp:BoundField DataField="fecha_ingreso" HeaderText="Ingreso" />

                <asp:HyperLinkField DataNavigateUrlFields="id_reparacion"
                                    DataNavigateUrlFormatString="ReparacionesForm.aspx?edit={0}"
                                    Text="Editar" />

                <asp:HyperLinkField DataNavigateUrlFields="id_reparacion"
                                    DataNavigateUrlFormatString="Reparaciones.aspx?delete={0}"
                                    Text="Eliminar" />

            </Columns>
        </asp:GridView>

    </form>
</body>
</html>
