<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Equipos.aspx.cs" Inherits="ProyectoFinal.SistemaReparaciones.Views.Equipos" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Lista de Equipos</title>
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
            <h2>Lista de Equipos</h2>

            <a class="btn" href="EquiposForm.aspx">Agregar Equipo</a>

            <asp:GridView ID="GridEquipos" runat="server" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="id_equipo" HeaderText="ID" />
                    <asp:BoundField DataField="descripcion" HeaderText="Descripción" />
                    <asp:BoundField DataField="tipo" HeaderText="Tipo" />
                    <asp:BoundField DataField="marca" HeaderText="Marca" />
                    <asp:BoundField DataField="modelo" HeaderText="Modelo" />

                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <a class="btn-edit" href='EquiposForm.aspx?id=<%# Eval("id_equipo") %>'>Editar</a>
                            <a class="btn-danger" href='Equipos.aspx?delete=<%# Eval("id_equipo") %>'>Eliminar</a>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>

        </div>
    </form>
</body>
</html>
