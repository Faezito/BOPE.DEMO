namespace Z1.Model.Relatorios
{
    public class RelAtendimentoModel
    {
        public DateTime? DataAtendimento { get; set; }
		public DateTime? DataNascimento { get; set; }
        public string? Genero { get; set; }
		public int? Idade { get; set; }
        public string? GeneroTxt { get; set; }
        public string? FaixaEtaria { get; set; }
        public string? EtapaVida { get; set; }
        public int? EspecialidadeID { get; set; }
        public string? Especialidade { get; set; }
        public int? AreaID { get; set; }
        public string? Area { get; set; }
        public string? SituacaoID { get; set; }
        public string? Situacao { get; set; }
        public string? SituacaoCor { get; set; }
    }

    public class DashboardAtendimentoModel
    {
        public List<GraficoModel> GraficoAreas { get; set; } = new();
        public List<GraficoModel> GraficoEspecializacoes { get; set; } = new();
        public List<GraficoModel> GraficoFaixaEtaria { get; set; } = new();
        public List<GraficoModel> GraficoGenero { get; set; } = new();
        public List<RelAtendimentoModel> Atendimentos { get; set; } = new();
    }
}
