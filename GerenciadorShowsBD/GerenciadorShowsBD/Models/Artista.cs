using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciadorShowsBD.Models
{
    public class Artista : Pessoa
    {
        public decimal CacheShow { get; set; }
        public string EstiloMusical { get; set; }
    }
}