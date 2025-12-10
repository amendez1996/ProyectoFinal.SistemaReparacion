<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Clientes.aspx.cs" Inherits="ProyectoFinal.SistemaReparaciones.Views.Clientes" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Clientes</title>
    <style>
        body { font-family: Arial, padding: 20px; background:#f6f8fb; }
        .container { max-width:900px; margin:auto; background:white; padding:20px; border-radius:8px; box-shadow:0 6px 18px rgba(0,0,0,0.06); }
        h2 { text-align:center; margin:0 0 12px; }
        .actions { margin-bottom:10px; }
        a.btn { display:inline-block; padding:8px 12px; background:#0ea5a4; color:white; border-radius:6px; text-decoration:none; }
        table { width:100%; border-collapse:collapse; margin-top:10px; }
        th, td { padding:10px; border-bottom:1px solid #e6e9ef; text-align:left; }
        .btn-edit { background:#3b82f6; color:white; padding:6px 10px; border-radius:6px; text-decoration:none; }
        .btn-delete { background:#ef4444; color:white; padding:6px 10px; border-radius:6px; text-decoration:none; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>Clientes</h2>
            <div class="actions">
                <a class="btn" href="ClientesForm.aspx">Nuevo Cliente</a>
            </div>

            <asp:GridView ID="GridClientes" runat="server" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="id_cliente" HeaderText="ID" />
                    <asp:BoundField DataField="nombre" HeaderText="Nombre" />
                    <asp:BoundField DataField="correo" HeaderText="Correo" />
                    <asp:BoundField DataField="telefono" HeaderText="Teléfono" />
                    <asp:BoundField DataField="direccion" HeaderText="Dirección" />

                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <a class="btn-edit" href='ClientesForm.aspx?id=<%# Eval("id_cliente") %>'>Editar</a>
                            &nbsp;
                            <a class="btn-delete" href='Clientes.aspx?delete=<%# Eval("id_cliente") %>' onclick="return confirm('¿Eliminar este cliente?');">Eliminar</a>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
