using System;
using System.ComponentModel.DataAnnotations;

namespace ControleDeContatos.Models
{
    public class EntregadorModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string Nome { get; set; } = null!;

        [Required(ErrorMessage = "O sobrenome é obrigatório.")]
        public string Sobrenome { get; set; } = null!;

        [Required(ErrorMessage = "O CPF é obrigatório.")]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "CPF inválido. Use apenas números.")]
        public string Cpf { get; set; } = null!;

        [Required(ErrorMessage = "A CNH é obrigatória.")]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "CNH inválida. Use apenas números.")]
        public string Cnh { get; set; } = null!;

        [Required(ErrorMessage = "A data de nascimento é obrigatória.")]
        [DataType(DataType.Date)]
        public DateTime DataNascimento { get; set; }

        public bool DocumentacaoEmDia { get; set; }
    }
}
