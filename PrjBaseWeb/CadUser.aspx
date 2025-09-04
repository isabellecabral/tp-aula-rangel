<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CadUser.aspx.cs" Inherits="PrjCalculadoraWeb.CadUser" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table style="width:700px; border:solid;">
                <!--LINHA 1-->
                <tr>
                    <td colspan="4" style="text-align: center;">
                        <asp:Label ID="lbTitulo" runat="server" Text="CADASTRO DE USUÁRIO" style="font-size:20px"/>
                    </td>
                </tr>
                 <!--LINHA 2-->

                <tr>
                    <td colspan="4">
                       <table>
                           <tr>
                               <td>
                                   <asp:Label ID="lbNome" runat="server" Text="Nome:" />
                               </td>
                               <td>
                                   <asp:Label ID="lbCpf" runat="server" Text="CPF:" />
                               </td>
                               <td>
                                  <asp:Label ID="lbLogin" runat="server" Text="Login:" />
                               </td>
                               <td>
                                   <asp:Label ID="lbPerfil" runat="server" Text="Perfil:" />
                               </td>
                               <td colspan="2">
                                   &nbsp;
                               </td>
                         

                           </tr>

                           <tr>
                               <td>
                                    <asp:TextBox ID="txNome" runat="server" Width="100px"/>
                               </td>
                               <td>
                                    <asp:TextBox ID="txCPF" runat="server" Width="100px"/>

                               </td>
                               <td>
                                    <asp:TextBox ID="txLogin" runat="server" Width="100px"/>
                               </td>
                               <td>
                                   <table>
                                       <tr>
                                           <td>
                                                <asp:RadioButton ID="rbAdm" runat="server" text="ADM" GroupName="Perfil" />
                                           </td>
                                           <td>
                                                <asp:RadioButton ID="rbUser" runat="server" text="USR" GroupName="Perfil" />

                                           </td>
                                       </tr>

                                   </table>
                               </td>

                               <td>
                                   <asp:Button ID="btOk" runat="server" Text="Ok" OnClick="btOk_Click" />
                               </td>
                               <td>
                                   <table style="width:150px; text-align:right">
                                       <tr>
                                           <td>
                                               <asp:TextBox ID="txBusca" runat="server" Width="40px"/>
                                           </td>
                                           <td>
                                               <asp:Button ID="btBusca" runat="server" Text="Buscar"  Width ="58px" OnClick="btBusca_Click"/>
                                           </td>
                                       </tr>
                                   </table>
                               </td>
                           </tr>
                       </table>
                    </td>
                </tr>

                <!--LINHA 3-->
                <tr>
                    <td>
                        <asp:TextBox ID="txRelatorio" runat="server" ReadOnly="True" TextMode="MultiLine" Font-Size="Larger" height ="100px" Width="700px" style="resize:none"/>
                    </td>
                </tr>
                <!--LINHA 4-->
                <tr>
                    <td>
                        <asp:Label ID="lbMensagem" runat="server" Text=""/>

                    </td>
                </tr>

                <tr>
                    <td style="text-align:right">
                        <asp:Button ID="btLimpar" runat="server" Text="Limpar" OnClick="btLimpar_Click" />  &nbsp;
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
