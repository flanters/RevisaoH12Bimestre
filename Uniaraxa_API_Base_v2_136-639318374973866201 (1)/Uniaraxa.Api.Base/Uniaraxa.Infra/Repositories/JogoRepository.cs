using Dapper;
using System.Data;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Infra.Repositories
{
    public class JogoRepository : IJogoRepository
    {
        private readonly IDbConnection _connection;

        public JogoRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public IEnumerable<Jogo> ObterTodos()
        {
            return _connection.Query<Jogo>(
                "SELECT * FROM Jogo");
        }

        public Jogo ObterPorId(int id)
        {
            return _connection.QueryFirstOrDefault<Jogo>(
                "SELECT * FROM Jogo WHERE Id = @Id",
                new { Id = id });
        }

        public IEnumerable<Jogo> ObterPorGenero(string genero)
        {
            return _connection.Query<Jogo>(
                "SELECT * FROM Jogo WHERE Genero = @Genero",
                new { Genero = genero });
        }

        public IEnumerable<Jogo> ObterAtivos()
        {
            return _connection.Query<Jogo>(
                "SELECT * FROM Jogo WHERE Ativo = 1");
        }

        public void Adicionar(Jogo jogo)
        {
            _connection.Execute(@"
                INSERT INTO Jogo
                (Titulo, Genero, AnoLancamento,
                Desenvolvedora, Preco, Ativo)

                VALUES
                (@Titulo, @Genero, @AnoLancamento,
                @Desenvolvedora, @Preco, @Ativo)",
                jogo);
        }

        public void Atualizar(Jogo jogo)
        {
            _connection.Execute(@"
                UPDATE Jogo
                SET
                    Titulo = @Titulo,
                    Genero = @Genero,
                    AnoLancamento = @AnoLancamento,
                    Desenvolvedora = @Desenvolvedora,
                    Preco = @Preco,
                    Ativo = @Ativo
                WHERE Id = @Id",
                jogo);
        }

        public void Excluir(int id)
        {
            _connection.Execute(
                "DELETE FROM Jogo WHERE Id = @Id",
                new { Id = id });
        }

        public Jogo ObterPorTitulo(string titulo)
        {
            return _connection.QueryFirstOrDefault<Jogo>(
                "SELECT * FROM Jogo WHERE Titulo = @Titulo",
                new { Titulo = titulo });
        }
    }
}