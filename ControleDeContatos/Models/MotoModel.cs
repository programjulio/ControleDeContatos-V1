using System.ComponentModel.DataAnnotations;

namespace ControleDeContatos.Models
{
    public class MotoModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Marca é obrigatória")]
        public string Marca { get; set; } = null!;

        [Required(ErrorMessage = "Modelo é obrigatório")]
        public string Modelo { get; set; } = null!;

        [Required(ErrorMessage = "Placa é obrigatória")]
        public string Placa { get; set; } = null!;
    }
}
