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
    public class IngressoRepository
    {
        public void Inserir(Ingresso ingresso)
        {
            using (IDbConnection db = ConnectionFactory.GetConnection())
            {
                string sql = @"
                INSERT INTO Ingresso
                (id_show, tipo_ingresso, preco, nome_comprador)

                VALUES
                (@IdShow, @TipoIngresso, @Preco, @NomeComprador)";

                db.Execute(sql, ingresso);
            }
        }
    }
}
