using System.ComponentModel.DataAnnotations;

namespace MinhaAPI.Models
{
    public class Clientes
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O campo nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        public string Nome { get; set; } = "";

        [Required(ErrorMessage = "O campo email é obrigatório.")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        public string Email { get; set; } = "";

        [StringLength(20, ErrorMessage = "Máximo 20 caracteres")]
        public string Telefone { get; set; } = "";

        [Required(ErrorMessage = "O campo CPF é obrigatório.")]
        [StringLength(14, ErrorMessage = "Máximo 14 caracteres")]
        public string Cpf { get; set; } = "";

        [StringLength(20, ErrorMessage = "Máximo 20 caracteres")]
        public string Cnh { get; set; } = "";

        [Required(ErrorMessage = "O campo endereço é obrigatório.")]
        public string Endereco { get; set; } = "";

        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        public string Cidade { get; set; } = "";

        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        public string Estado { get; set; } = "";
    }
}
