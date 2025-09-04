using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PrjCalculadoraWeb.Classes
{
    public class Usuario : IComparable<Usuario>
    {

        public String Nome { get; private set; }

        public String Login { get; private set; }
        public String Password { get; private set; }

        public String CPF { get; private set; }    

        public char Perfil { get; private set; }

        public String Id;

        private static int contador = 0;

        public Usuario(string nome, string login, string cpf, char perfil)
        {
            Nome = nome;
            Login = login;
            CPF = cpf;
            Perfil = perfil;
            Password = cpf;
            Id = (++contador).ToString("D4");

        }
        public Usuario(String id)
        {
            Id = id;
        }

        int IComparable<Usuario>.CompareTo(Usuario usuario)
        {
            return Id.CompareTo(usuario.Id);
        }

        public override string ToString()
        {
            return  String.Concat(Id , "," ,
                Nome , ", " ,
                CPF , ", " ,
                (Password.Equals(CPF) ? "Não trocou" : "Trocou"));
        }
    }


}