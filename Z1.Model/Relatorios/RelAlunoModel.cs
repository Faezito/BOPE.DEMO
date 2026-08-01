namespace Z1.Model.Relatorios
{
    public class DashboardAlunoModel
    {
        public List<AlunoRelModel> Alunos { get; set; } = new();
        public int TotalEstudando { get; set; }
        public int DesistentesMes { get; set; }
        public List<GraficoModel> GraficoGenero { get; set; } = new();
        public List<GraficoModel> GraficoEstudos { get; set; } = new();
        public List<GraficoModel> GraficoCestaBasica { get; set; } = new();
        public List<GraficoModel> GraficoEstudaEmCasa { get; set; } = new();
        public List<GraficoModel> GraficoStatusCivil { get; set; } = new();
        public List<GraficoModel> GraficoProjeto { get; set; } = new();
        public List<GraficoModel> GraficoFaixaEtaria { get; set; } = new();
        public List<GraficoModel> GraficoSituacao { get; set; } = new();
    }

    public class AlunoRelModel
    {
        public int PessoaID { get; set; }
        public string NomeCompleto { get; set; }
        public string Genero { get; set; }
        public string GeneroTxt { get; set; }
        public int? Idade { get; set; }
        public string? FaixaEtaria { get; set; }
        public string? EtapaVida { get; set; }
        public DateTime DataNascimento { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime DataAlteracao { get; set; }
        public int ProjetoIndicacaoID { get; set; }
        public string ProjetoIndicacaoNome { get; set; }
        public int EstudoID { get; set; }
        public string Estudo { get; set; }
        public int SituacaoID { get; set; }
        public string Situacao { get; set; }
        public string SituacaoCor { get; set; }
        public bool CestaBasica { get; set; }
        public string StatusCivil { get; set; }
        public bool EstudaEmCasa { get; set; }
        public string EstudaEmCasaTxt { get; set; }
        public string Bairro { get; set; }
    }
}
