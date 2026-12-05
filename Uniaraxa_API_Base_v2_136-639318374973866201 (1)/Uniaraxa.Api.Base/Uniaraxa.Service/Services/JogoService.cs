using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Application.Services
{
	public class JogoService : IJogoService
	{
		private readonly IJogoRepository _repository;

		public JogoService(IJogoRepository repository)
		{
			_repository = repository;
		}

		public IEnumerable<Jogo> ObterTodos()
		{
			return _repository.ObterTodos();
		}

		public Jogo ObterPorId(int id)
		{
			return _repository.ObterPorId(id);
		}

		public IEnumerable<Jogo> ObterPorGenero(string genero)
		{
			return _repository.ObterPorGenero(genero);
		}

		public IEnumerable<Jogo> ObterAtivos()
		{
			return _repository.ObterAtivos();
		}

		public void Adicionar(Jogo jogo)
		{
			var existente = _repository.ObterPorTitulo(jogo.Titulo);

			if (existente != null)
				throw new Exception("Título já cadastrado.");

			_repository.Adicionar(jogo);
		}

		public void Atualizar(Jogo jogo)
		{
			var existente = _repository.ObterPorTitulo(jogo.Titulo);

			if (existente != null &&
				existente.Id != jogo.Id)
			{
				throw new Exception("Título já cadastrado.");
			}

			_repository.Atualizar(jogo);
		}

		public void Excluir(int id)
		{
			_repository.Excluir(id);
		}
	}
}