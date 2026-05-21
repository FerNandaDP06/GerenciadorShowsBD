using GerenciadorShowsBD.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace GerenciadorShowsBD.Data
{
 

    public class ShowRepository
    {
        public void Inserir(ShowEvento show)
        {
            using (IDbConnection db = ConnectionFactory.GetConnection())
            {
                string sql = @"
                INSERT INTO ShowEvento
                (id_artista, nome_evento, data_show, local_show, capacidade_maxima)

                VALUES
                (@IdArtista, @NomeEvento, @DataShow, @LocalShow, @CapacidadeMaxima)";

                db.Execute(sql, show);
            }
        }
    }
}

