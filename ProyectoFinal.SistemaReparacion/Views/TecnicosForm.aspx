<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TecnicosForm.aspx.cs" Inherits="ProyectoFinal.SistemaReparaciones.Views.TecnicosForm" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Agregar / Editar Técnico</title>
    <style>
        body { font-family: Arial; padding: 20px; background: #f2f2f2; }
        .container { background: white; padding: 20px; border-radius: 8px; width: 500px; margin: auto; }
        label { display: block; margin-top: 10px; }
        input { width: 100%; padding: 8px; margin-top: 5px; border: 1px solid #ccc; border-radius: 4px; }
        .btn { margin-top: 20px; padding: 10px; background: #28a745; color: white; border: none; border-radius: 4px; cursor: pointer; }
        .btn-back { background: #007bff; text-decoration: none; color: white; padding: 10px; border-radius: 4px; }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div class="container">

            <h2>Formulario de Técnico</h2>

            <asp:HiddenField ID="txtId" runat="server" />

            <label>Nombre</label>
            <asp:TextBox ID="txtNombre" runat="server"></asp:TextBox>

            <label>Teléfono</label>
            <asp:TextBox ID="txtTelefono" runat="server"></asp:TextBox>

            <label>Especialidad</label>
            <asp:TextBox ID="txtEspecialidad" runat="server"></asp:TextBox>

            <asp:Button ID="btnGuardar" runat="server" CssClass="btn" Text="Guardar" OnClick="btnGuardar_Click" />

            <br /><br />
            <a class="btn-back" href="Tecnicos.aspx">Volver</a>

        </div>
    </form>
</body>
</html>
