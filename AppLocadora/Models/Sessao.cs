using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppLocadora.Models
{
    public class Sessao
    {
        private static Sessao _instancia;

        public static Sessao Instancia
        {
            get
            {
                if (_instancia == null)
                    _instancia = new Sessao();
                return _instancia;
            }
        }

        public Usuario UsuarioLogado { get; set; }

        private Sessao() { }
    }
}
