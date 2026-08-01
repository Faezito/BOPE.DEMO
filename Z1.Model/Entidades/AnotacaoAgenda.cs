using System.ComponentModel.DataAnnotations;

namespace Z1.Model.Entidades
{
    public class AnotacaoAgenda
    {
        public int Id { get; set; }

        [Display(Name = "Título")]
        [Required(ErrorMessage = "O titulo não pode ficar vazio")]
        public string Titulo { get; set; } = string.Empty;

        [Display(Name = "Texto")]
        public string? Texto { get; set; }

        [Display(Name = "Data")]
        [Required(ErrorMessage = "Insira uma data para a anotação")]
        [Range(typeof(DateTime), "1900-01-01", "9999-12-31", ErrorMessage = "Data inválida")]
        public DateTime Data { get; set; }
    }
}
