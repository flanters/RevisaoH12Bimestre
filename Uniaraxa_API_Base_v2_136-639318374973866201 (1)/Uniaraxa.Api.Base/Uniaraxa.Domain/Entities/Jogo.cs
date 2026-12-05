namespace Uniaraxa.Domain.Entities
{
	public class Jogo
	{
		public int Id { get; set; }
		public string Titulo { get; set}
		public string Genero { get; set; }
		public int AnoLancamento { get; set; }
		public string Desenvolvedora { get; set; }
		public decimal Preco { get; set; }
		public bool Ativo { get; set; }
	}
}