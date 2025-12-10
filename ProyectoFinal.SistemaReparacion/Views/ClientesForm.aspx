<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ClientesForm.aspx.cs" Inherits="ProyectoFinal.SistemaReparaciones.Views.ClientesForm" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Cliente - Nuevo / Editar</title>
    <style>
        body { font-family: Arial, padding: 20px; background:#f6f8fb; }
        .container { max-width:600px; margin:auto; background:white; padding:20px; border-radius:8px; box-shadow:0 6px 18px rgba(0,0,0,0.06); }
        label { display:block; margin-top:10px; font-weight:600; }
        input[type=text], textarea { width:100%; padding:8px; margin-top:6px; border:1px solid #d1d5db; border-radius:6px; box-sizing:border-box; }
        .buttons { margin-top:18px; }
        .btn { padding:10px 14px; border-radius:6px; text-decoration:none; color:white; background:#0ea5a4; border:none; cursor:pointer; }
        .btn-cancel { background:#6b7280; margin-left:8px; text-decoration:none; display:inline-block; padding:10px 14px; border-radius:6px; color:white; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>Cliente</h2>

            <asp:HiddenField ID="hfId" runat="server" />

            <label>Nombre</label>
            <asp:TextBox ID="txtNombre" runat="server"></asp:TextBox>

            <label>Correo</label>
            <asp:TextBox ID="txtCorreo" runat="server"></asp:TextBox>

            <label>Teléfono</label>
            <asp:TextBox ID="txtTelefono" runat="server"></asp:TextBox>

            <label>Dirección</label>
            <asp:TextBox ID="txtDireccion" runat="server"></asp:TextBox>

            <div class="buttons">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn" OnClick="btnGuardar_Click" />
                <a class="btn-cancel" href="Clientes.aspx">Cancelar</a>
            </div>
        </div>
    </form>
</body>
</html>
