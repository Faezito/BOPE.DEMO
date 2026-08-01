namespace BOPE.Z1.Model.Entidades;

public class PessoaJuridica
{
    public int PessoaJuridicaId { get; set; }

    public string? NomeFantasia { get; set; }

    public string? NomeEmpresarial { get; set; }

    public string? Registro { get; set; }

    public string? Cnpj { get; set; }

    public string? Telefone { get; set; }

    public string? Email { get; set; }

    public int AreaId { get; set; }

    public bool Ativo { get; set; }

    public string? Endereco { get; set; }

    public string? Bairro { get; set; }

    public string? Cidade { get; set; }

    public string? Estado { get; set; }

    public string? Uf { get; set; }

    public string? Regiao { get; set; }

    public string? Cep { get; set; }

    public int UsuarioLogado { get; set; }

    public DateTime DataAlteracao { get; set; }

    public DateTime? DataDeletado { get; set; }
}