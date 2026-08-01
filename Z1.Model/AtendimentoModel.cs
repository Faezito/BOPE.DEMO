using System.ComponentModel.DataAnnotations;

namespace Z1.Model
{
    public class AtendimentoModel : PacienteConsultaModel
    {
        public int? ID { get; set; }
        public int? EspecialidadeID { get; set; }
        public int? EspecialistaID { get; set; }
        public int? PessoaJuridicaID { get; set; }
        public string? Especialista { get; set; }
        public string SituacaoID { get; set; } = "R"; //R - Reserva, C - Confirmado, E - Excluido, F - Finalizado, A - Ausente, J - Justificado
        public string? Situacao { get; set; }
        public string? Especialidade { get; set; }
        public string? EspecialidadeIDs { get; set; }
        public int AreaID { get; set; }
        public string? Area { get; set; }
        public int? TipoID { get; set; }
        public string? Tipo { get; set; }
        public string? Observacao { get; set; }
        public decimal? Custo { get; set; }
        [Required(ErrorMessage = "Selecione, no mínimo, uma especialidade.")]
        public List<int> Especialidades { get; set; } = new List<int> { };

        public List<PessoaJuridicaModel> Especialistas { get; set; } = new List<PessoaJuridicaModel>();
        public List<EspecialidadeModel> EspecialidadesLista { get; set; } = new List<EspecialidadeModel>();
    }
}
