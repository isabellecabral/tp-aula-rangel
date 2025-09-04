<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dedault.aspx.cs" Inherits="PrjCalculadoraWeb.Dedault" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table style="width:600px; border:solid;">
                <!--LINHA 1-->
                <tr>
                    <td colspan="4" style="text-align: center;">
                        <h2>CADASTRO DE USUÁRIOS</h2>
                    </td>
                </tr>
                 <!--LINHA 2-->

                <tr>
                    <td colspan="4">
                        <hr />
                    </td>
                </tr>

                <!--LINHA 3-->

                <tr>
                    <td>&nbsp;</td>

                    <td>
                        <asp:Label ID="lbNome" runat="server" Text="Nome:" />

                    </td>

                     <td style="text-align: center">
                    </td>

                    <td>LOGIN</td>

                    <td>PERFIL</td>

                    <td>OK</td>

                </tr>
            </table>
        </div>
    </form>
</body>
</html>
