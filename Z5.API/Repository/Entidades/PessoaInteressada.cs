namespace Z5.API.Repository.Entidades
{
    public class PessoaInteressada
    {
        public int PessoaId { get; set; }
        public string NomeCompleto { get; set; } = null!;
        public string? Email { get; set; }
        public string? Cpf { get; set; }
        public string? Telefone { get; set; }
        public string Genero { get; set; } = null!;

        public DateTime DataNascimento { get; set; }

        public string? FotoPerfilUrl { get; set; }
        public string? FotoPerfilPublicId { get; set; }

        public int? ProjetoIndicacaoId { get; set; }
        public int? EstudoId { get; set; }
        public bool Interessado { get; set; }
        public int? ProfessorId { get; set; }
        public string? Usuario { get; set; }
        public DateTime DataCriacao { get; set; }
        public int? UsuarioLogado { get; set; }
        public string? Bairro { get; set; }
        public int? StatusCivilId { get; set; }

        public string? Deletado { get; set; }
        public DateTime? DataDeletado { get; set; }
    }
}