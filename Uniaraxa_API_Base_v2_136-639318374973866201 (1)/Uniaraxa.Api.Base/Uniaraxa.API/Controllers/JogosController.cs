using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class JogosController : ControllerBase
	{
		private readonly IJogoService _service;

		public JogosController(IJogoService service)
		{
			_service = service;
		}

		[HttpGet]
		public IActionResult Get()
		{
			return Ok(_service.ObterTodos());
		}

		[HttpGet("{id}")]
		public IActionResult Get(int id)
		{
			var jogo = _service.ObterPorId(id);

			if (jogo == null)
				return NotFound();

			return Ok(jogo);
		}

		[HttpGet("genero/{genero}")]
		public IActionResult BuscarGenero(string genero)
		{
			return Ok(_service.ObterPorGenero(genero));
		}

		[HttpGet("ativos")]
		public IActionResult Ativos()
		{
			return Ok(_service.ObterAtivos());
		}

		[HttpPost]
		public IActionResult Post(Jogo jogo)
		{
			_service.Adicionar(jogo);

			return Created("", jogo);
		}

		[HttpPut("{id}")]
		public IActionResult Put(int id, Jogo jogo)
		{
			jogo.Id = id;

			_service.Atualizar(jogo);

			return NoContent();
		}

		[HttpDelete("{id}")]
		public IActionResult Delete(int id)
		{
			_service.Excluir(id);

			return NoContent();
		}
	}
}