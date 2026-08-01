namespace Z5.API.Repository.Entidades
{
    public class Paciente
    {
        public int PacienteId { get; set; }
        public string? NomeCompleto { get; set; }
        public string Genero { get; set; } = null!;
        public string? Telefone { get; set; }
        public DateTime? DataNascimento { get; set; }
    }
}
