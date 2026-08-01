namespace Z1.Model
{
    public class PacienteConsultaModel : BaseModel
    {
        public int? PacienteID { get; set; }
        public string? NomeCompleto { get; set; }
        public string? Genero { get; set; }
        public string? GeneroTxt => Genero switch
        {
            "M" => "Masculino",
            "F" => "Feminino",
            "O" => "Outro",
            _ => null
        };
        public string? Telefone { get; set; }
        public DateTime? DataNascimento { get; set; }
        public DateTime? DataAtendimento { get; set; }
        public DateTime? UltimoAtendimento { get; set; }
        public List<ConsultaModel> Atendimentos { get; set; } = new List<ConsultaModel>();
        public List<AtendimentoModel> Consultas { get; set; } = new();
    }
}
