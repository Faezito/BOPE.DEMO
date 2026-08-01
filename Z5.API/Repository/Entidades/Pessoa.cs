namespace BOPE.Z1.Model.Entidades;

public class Pessoa
{
    public int PessoaId { get; set; }

    public string NomeCompleto { get; set; } = null!;
    public string Usuario { get; set; } = null!;
    public string? Email { get; set; }
    public string Senha { get; set; } = null!;
    public string? CPF { get; set; }
    public string? Telefone { get; set; }
    public string Genero { get; set; } = null!;

    public int? TipoId { get; set; }

    public DateOnly DataNascimento { get; set; }

    public DateTime DataCriacao { get; set; }
    public DateTime? DataDeletado { get; set; }
    public DateTime? DataAlteracao { get; set; }
    public DateTime? DataSituacaoAlterada { get; set; }

    public int? SituacaoAnteriorId { get; set; }
    public int? SituacaoId { get; set; }

    public int UsuarioLogado { get; set; }

    public string? FotoPerfilUrl { get; set; }
    public string? FotoPerfilPublicId { get; set; }

    public int? ProjetoIndicacaoId { get; set; }
    public int? EstudoId { get; set; }

    public DateTime? UltimaSessao { get; set; }

    public bool? SenhaTemporaria { get; set; }
    public bool? EstudaEmCasa { get; set; }
    public bool EstudaRemoto { get; set; }
    public bool? CestaBasica { get; set; }

    public int? StatusCivilId { get; set; }
}