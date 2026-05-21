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
    public class ArtistaRepository : IRepository<Artista>
    {
        public void Inserir(Artista artista)
        {
            using (IDbConnection db = ConnectionFactory.GetConnection())
            {
                string sqlPessoa = @"
                INSERT INTO Pessoa(nome, documento, tipo_pessoa)
                VALUES(@Nome, @Documento, 'Artista');

                SELECT LAST_INSERT_ID();";

                int idPessoa = db.Query<int>(sqlPessoa, artista).Single();

                string sqlArtista = @"
                INSERT INTO Artista(id_pessoa, cache_show, estilo_musical)
                VALUES(@IdPessoa, @CacheShow, @EstiloMusical);";

                db.Execute(sqlArtista, new
                {
                    IdPessoa = idPessoa,
                    artista.CacheShow,
                    artista.EstiloMusical
                });
            }
        }

        public IEnumerable<Artista> ListarTodos()
        {
            using (IDbConnection db = ConnectionFactory.GetConnection())
            {
                string sql = @"
                SELECT 
                    p.id as Id,
                    p.nome as Nome,
                    p.documento as Documento,
                    p.tipo_pessoa as TipoPessoa,
                    a.cache_show as CacheShow,
                    a.estilo_musical as EstiloMusical
                FROM Pessoa p
                INNER JOIN Artista a
                ON p.id = a.id_pessoa";

                return db.Query<Artista>(sql);
            }
        }

        public void Editar(Artista entidade) { }

        public void Deletar(int id) { }
    }
}