using System.ComponentModel.DataAnnotations;

namespace CadastroClientes.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome")]
        public string? Nome { get; set; }

        [Required(ErrorMessage = "Informe o email")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Informe o telefone")]
        public string? Telefone { get; set; }
    }
}
