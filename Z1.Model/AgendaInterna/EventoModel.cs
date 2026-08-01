using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace Z1.Model.AgendaInterna
{
    public class EventoModel : BaseModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Insira uma descrição para o evento")]
        [Display(Name = "Descrição")]
        public string Descricao { get; set; } = string.Empty;

        [Required(ErrorMessage = "Insira uma data de início para o evento")]
        [Range(typeof(DateTime), "1900-01-01", "9999-12-31", ErrorMessage = "Data inválida")]
        [Display(Name = "Data de Início")]
        public DateTime DataInicio {  get; set; } = DateTime.Today;

        [Display(Name = "Data de Término")]
        [Required(ErrorMessage = "Insira uma data de término para o evento")]
        [Range(typeof(DateTime), "1900-01-01", "9999-12-31", ErrorMessage = "Data inválida")]
        public DateTime DataFim {  get; set; }

        [Required(ErrorMessage = "Informe o departamento responsável")]
        [Display(Name = "Departamento")]
        public int? SetorId {  get; set; }

        // PROPS NÃO MAPEADAS

        [NotMapped]
        public SetorModel? Setor { get; set; }

        [NotMapped]
        [Required(ErrorMessage = "Insira um horário de inicio para o evento")]
        [Display(Name = "Horário de Início")]
        public TimeOnly Inicio {  get; set; }

        [NotMapped]
        [Required(ErrorMessage = "Insira um horário de término para o evento")]
        [Display(Name = "Horário de Término")]
        public TimeOnly Fim { get; set; }
    }
}
