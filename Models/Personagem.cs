using System.ComponentModel.DataAnnotations;

namespace ProjetoDBZ.Models
{
    public class Personagem
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Nome é obrigatorio")]
        [MaxLength(50, ErrorMessage = "Nome precisa ter no máximo 50 caracteres")]
        public string Nome { get; set; }
        [Required(ErrorMessage = "Tipo é obrigatorio")]
        [MaxLength(20, ErrorMessage = "tipo precisa ter no máximo 20 caracteres")]
        public string Tipo { get; set; }
    }
}