using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciadorShowsBD.Models
{
    public class Ingresso
    {
        public int Id { get; set; }
        public int IdShow { get; set; }
        public string TipoIngresso { get; set; }
        public decimal Preco { get; set; }
        public string NomeComprador { get; set; }
    }
}
