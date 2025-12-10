<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Tecnicos.aspx.cs" Inherits="ProyectoFinal.SistemaReparaciones.Views.Tecnicos" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Lista de Técnicos</title>
    <style>
        body { font-family: Arial; padding: 20px; background: #f2f2f2; }
        .container { background: white; padding: 20px; border-radius: 8px; width: 800px; margin: auto; }
        h2 { text-align: center; }
        table { width: 100%; border-collapse: collapse; margin-top: 20px; }
        th, td { padding: 10px; border: 1px solid #ccc; text-align: center; }
        a.btn { padding: 6px 12px; background: #007bff; color: white; border-radius: 4px; text-decoration: none; }
        a.btn-danger { background: #dc3545; }
        a.btn-edit { background: #28a745; }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>Lista de Técnicos</h2>

            <a class="btn" href="TecnicosForm.aspx">Agregar Técnico</a>

            <asp:GridView ID="GridTecnicos" runat="server" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="id_tecnico" HeaderText="ID" />
                    <asp:BoundField DataField="nombre" HeaderText="Nombre" />
                    <asp:BoundField DataField="telefono" HeaderText="Teléfono" />
                    <asp:BoundField DataField="especialidad" HeaderText="Especialidad" />

                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <a class="btn-edit" href='TecnicosForm.aspx?id=<%# Eval("id_tecnico") %>'>Editar</a>
                            <a class="btn-danger" href='Tecnicos.aspx?delete=<%# Eval("id_tecnico") %>'>Eliminar</a>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>

        </div>
    </form>
</body>
</html>
