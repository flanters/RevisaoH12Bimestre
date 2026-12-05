using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces
{
    public interface IJogoRepository
    {
        IEnumerable<Jogo> ObterTodos();
        Jogo ObterPorId(int id);
        IEnumerable<Jogo> ObterPorGenero(string genero);
        IEnumerable<Jogo> ObterAtivo();

        void Adicionar(Jogo jogo);
        void Atualizar(Jogo jogo);
        void Excluir(int id);

        Jogo ObterPorTitulo(string  titulo);

    }
}