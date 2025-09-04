using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;
using PrjCalculadoraWeb.Classes;
using System.Text;

namespace PrjCalculadoraWeb
{
    public partial class CadUser : System.Web.UI.Page
    {
        private static List<Usuario> usuarios; 
        protected void Page_Load(object sender, EventArgs e)
        {
            if(usuarios == null)
            {
                usuarios = new List<Usuario>();
            }

        }

        protected void btLimpar_Click(object sender, EventArgs e)
        {
            txNome.Text = txCPF.Text = txLogin.Text = lbMensagem.Text = String.Empty;

            rbAdm.Checked = false;
            rbUser.Checked = false;

            Session["usuario"] = null;
        }

        

        protected void btOk_Click(object sender, EventArgs e)
        {
            if (!ValidarCPF(txCPF.Text))
            {

                lbMensagem.Text="CPF inválido!";
                return;
            }

            if (txNome.Text.Trim().Equals(String.Empty))
            {
                lbMensagem.Text = "Nome obrigatório!!";
                return;
            }
            if (txLogin.Text.Trim().Equals(String.Empty))
            {
                lbMensagem.Text = "Login obrigatório!!";
                return;
            }
            if (!rbAdm.Checked && !rbUser.Checked)
            {
                lbMensagem.Text = "Perfil obrigatório!!";
                return;
            }
            Usuario u = new Usuario(txNome.Text,
                txCPF.Text, txLogin.Text,
                rbAdm.Checked? 'A': 'U');

            foreach(Usuario usuario in usuarios)
            {
                if (u.Login.Equals(usuario.Login))
                {
                    lbMensagem.Text = "Já existe um usuário com esse Login";
                    return;
                }
            }

            foreach (Usuario usuario in usuarios)
            {
                if (u.CPF.Equals(usuario.CPF))
                {
                    lbMensagem.Text = "Já existe um usuário com esse CPF";
                    return;
                }
            }

            usuarios.Add(u);
            usuarios.Sort();
            btLimpar_Click(sender, e);

            txRelatorio.Text = Relatorio();
        }


        static bool ValidarCPF(string cpf)
        {
            // Remove caracteres não numéricos
            cpf = Regex.Replace(cpf, "[^0-9]", "");

            // Verifica se tem 11 dígitos
            if (cpf.Length != 11)
                return false;

            // Verifica se todos os dígitos são iguais (ex: 11111111111)
            if (new string(cpf[0], cpf.Length) == cpf)
                return false;

            // Calcula o primeiro dígito verificador
            int soma = 0;
            for (int i = 0; i < 9; i++)
                soma += (cpf[i] - '0') * (10 - i);

            int digito1 = soma % 11;
            digito1 = digito1 < 2 ? 0 : 11 - digito1;

            // Calcula o segundo dígito verificador
            soma = 0;
            for (int i = 0; i < 10; i++)
                soma += (cpf[i] - '0') * (11 - i);

            int digito2 = soma % 11;
            digito2 = digito2 < 2 ? 0 : 11 - digito2;

            // Verifica se os dígitos calculados batem com os informados
            return cpf[9] - '0' == digito1 && cpf[10] - '0' == digito2;
        }

        private String Relatorio()
        {
            StringBuilder str = new StringBuilder();
            foreach(Usuario u in usuarios)
            {
                str.AppendLine(u.ToString());
            }
            return str.ToString();
        }
        
        private void Mostra(Usuario u)
        {
            txCPF.Text = u.CPF;
            txLogin.Text = u.Login;
            txNome.Text = u.Nome;

            rbAdm.Checked = u.Perfil == 'A';
            rbUser.Checked = u.Perfil == 'U';
        }

        protected void btBusca_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txBusca.Text, out int id))
            {
                lbMensagem.Text = "ID do usuário é um inteiro!!";
                return;
            }

            Usuario busca = new Usuario(id.ToString("D4"));

            int ind = usuarios.BinarySearch(busca);

            if (ind < 0)
            {
                lbMensagem.Text = "Não existe usuário com este ID!!";
                return;
            }
            Session["usuario"] = ind;

            Mostra(usuarios[ind]);
        }
    }
}