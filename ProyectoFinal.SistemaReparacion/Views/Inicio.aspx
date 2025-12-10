<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="ProyectoFinal.SistemaReparaciones.Views.Inicio" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Inicio - Sistema de Reparaciones</title>

    <style>
        body {
            margin: 0;
            font-family: 'Segoe UI', sans-serif;

            /* FONDO SIN OSCURECER */
            background: url("img/fondo_reparacion.jpg") no-repeat center center fixed;
            background-size: cover;
        }

        .content-box {
            margin: 80px auto;
            width: 500px;
            padding: 30px;

            background: rgba(255,255,255,0.20);
            backdrop-filter: blur(10px);
            border-radius: 12px;
            box-shadow: 0px 0px 15px rgba(0,0,0,0.4);
            text-align: center;
        }

        h1 {
            font-weight: 600;
        }

        .menu-btn {
            display: block;
            margin: 10px auto;
            width: 80%;
            padding: 12px;
            background-color: #0288d1;
            color: white;
            border: none;
            border-radius: 6px;
            font-size: 16px;
            cursor: pointer;
        }

        .menu-btn:hover {
            background-color: #01579b;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">

        <div class="content-box">
            <h1>Panel Principal</h1>
            <p>Bienvenido al sistema de gestión de reparaciones</p>

            <asp:Button ID="btnClientes" runat="server" Text="Clientes" CssClass="menu-btn" OnClick="btnClientes_Click" />
            <asp:Button ID="btnTecnicos" runat="server" Text="Técnicos" CssClass="menu-btn" OnClick="btnTecnicos_Click" />
            <asp:Button ID="btnEquipos" runat="server" Text="Equipos" CssClass="menu-btn" OnClick="btnEquipos_Click" />
            <asp:Button ID="btnReparaciones" runat="server" Text="Reparaciones" CssClass="menu-btn" OnClick="btnReparaciones_Click" />
        </div>

    </form>
</body>
</html>

