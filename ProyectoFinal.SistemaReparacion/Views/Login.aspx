<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ProyectoFinal.SistemaReparaciones.Views.Login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Iniciar Sesión - Sistema de Reparaciones</title>

    <style>
        body {
            margin: 0;
            padding: 0;
            font-family: 'Segoe UI', sans-serif;
            height: 100vh;

            /* Fondo difuminado */
            background: linear-gradient(rgba(0,0,0,0.5), rgba(0,0,0,0.5)),
                        url("img/fondo_reparacion.jpg") no-repeat center center fixed;
            background-size: cover;
        }

        .login-container {
            width: 350px;
            margin: 120px auto;
            padding: 35px;
            background: rgba(255,255,255,0.12);
            border-radius: 14px;
            backdrop-filter: blur(10px);
            box-shadow: 0px 0px 20px rgba(0,0,0,0.4);
            color: white;
        }

        h2 {
            text-align: center;
            margin-bottom: 25px;
            font-weight: 600;
            letter-spacing: 1px;
        }

        label {
            font-weight: bold;
        }

        input[type="text"], input[type="password"] {
            width: 100%;
            padding: 10px;
            margin-bottom: 15px;
            border-radius: 6px;
            border: none;
        }

        .btn-login {
            width: 100%;
            padding: 12px;
            background-color: #1e88e5;
            border: none;
            border-radius: 6px;
            color: white;
            font-size: 17px;
            cursor: pointer;
            margin-top: 10px;
        }

        .btn-login:hover {
            background-color: #1565c0;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div class="login-container">
            <h2>Iniciar Sesión</h2>

            <label>Correo Electrónico:</label>
            <asp:TextBox ID="txtUsuario" runat="server"></asp:TextBox>

            <label>Contraseña:</label>
            <asp:TextBox ID="txtClave" runat="server" TextMode="Password"></asp:TextBox>

            <asp:Button ID="btnLogin" runat="server" CssClass="btn-login"
                Text="Entrar" OnClick="btnLogin_Click" />
        </div>
    </form>
</body>
</html>
