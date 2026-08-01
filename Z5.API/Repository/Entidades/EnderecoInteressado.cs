namespace Z5.API.Repository.Entidades
{
    public class EnderecoInteressado
    {
        public int Id { get; set; }
        public int PessoaId { get; set; }
        public string Cep { get; set; } = null!;
        public string? Numero { get; set; }
        public string Rua { get; set; } = null!;
        public string Bairro { get; set; } = null!;
        public string Cidade { get; set; } = null!;
        public string Uf { get; set; } = null!;
        public string Estado { get; set; } = null!;
        public string Pais { get; set; } = null!;
        public string? Complemento { get; set; }
        public string Regiao { get; set; } = null!;
        public string? Referencia { get; set; }
        public DateTime? DataDeletado { get; set; }

        public PessoaInteressada? Pessoa { get; set; }
    }
}