namespace ControleDeContatos.Models
{
    public class ContatoModel
    {
        public int id { get; set; }
        public string Nome { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Celular { get; set; } = null!;
    }
}
