using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciadorShowsBD.Models
{
    public class ShowEvento
    {
        public int Id { get; set; }
        public int IdArtista { get; set; }
        public string NomeEvento { get; set; }
        public DateTime DataShow { get; set; }
        public string LocalShow { get; set; }
        public int CapacidadeMaxima { get; set; }

        // Lista obrigatória
        public List<Ingresso> IngressosVendidos { get; set; }
            = new List<Ingresso>();
    }
}
