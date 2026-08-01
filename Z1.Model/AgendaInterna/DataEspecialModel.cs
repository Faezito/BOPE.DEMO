
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Z1.Model
{
    public class DataEspecialModel
    {
        public int Id { get; set; }
        [Display(Name = "Descrição da Data")]
        [Required(ErrorMessage = "Preencha a descrição")]
        public string Descricao { get; set; } = string.Empty;
        [Display(Name = "É feriado?")]
        public bool Feriado { get; set; }
        [Display(Name = "Ativo?")]
        public bool Ativo { get; set; } = true;
        [Display(Name = "Tipo de data")]
        public TipoDataComemorativa Tipo { get; set; }
        [Display(Name = "Regra")]
        public TipoRegraData Regra { get; set; }
        [Display(Name = "Dia")]
        public int? Dia { get; set; }
        [Display(Name = "Mês")]
        public int? Mes { get; set; }
        [NotMapped]
        public DateTime? Data { get; set; }
        [NotMapped]
        public DateTime? DataExibida { get => new DateTime(DateTime.Now.Year, Mes.Value, Dia.Value).Date; }
    }
    public enum TipoDataComemorativa
    {
        Interna = 1,
        Nacional = 2,
        Estadual = 3,
        Municipal = 4
    }

    public enum TipoRegraData
    {
        Fixa = 1,
        PrimeiroDomingo,
        SegundoDomingo,
        TerceiroDomingo,
        QuartoDomingo,
        UltimoDomingo,
        Pascoa,
        Carnaval,
        SextaFeiraSanta
    }
}