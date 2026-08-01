namespace Z1.Model
{
    public class ConsultaModel
    {
        public int? ID { get; set; }
        public int? PacienteID { get; set; }
        public string? NomeCompleto { get; set; }
        public string? Telefone { get; set; }
        public string? Genero { get; set; }
        public DateTime? DataNascimento { get; set; }
        public int? EspecialidadeLista { get; set; }
        public int? EspecialidadeID { get; set; }
        public int? EspecialistaID { get; set; }
        public int? PessoaJuridicaID { get; set; }
        public string? Especialista { get; set; }
        public DateTime? DataAtendimento { get; set; }
        public string SituacaoID { get; set; } = "R";
        public string? Situacao { get; set; }
        public string? Especialidade { get; set; }
        public string? EspecialidadeIDs { get; set; }
        public int AreaID { get; set; }
        public string? Area { get; set; }
        public int? TipoID { get; set; }
        public string? Tipo { get; set; }
        public string? Observacao { get; set; }
        public decimal? Custo { get; set; }
    }
}
