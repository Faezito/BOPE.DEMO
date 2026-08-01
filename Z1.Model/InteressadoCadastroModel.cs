using BOPE.Libraries.Login;
using System.ComponentModel.DataAnnotations;
using Z1.Model;
using Z4.Bibliotecas;

public class InteressadoCadastroModel : InteressadoModel, IEnderecoModel
{
    public string? EnderecoCompleto { get; set; }
    public string? EnderecoEncoded { get; set; }
    public string? CEP { get; set; }
    public string? EnderecoMapsURL { get; set; }
    public string? Rua { get; set; }
    public string? Numero { get; set; }

    [Required(ErrorMessage = "Selecione um bairro.", AllowEmptyStrings = false)]
    public string? Bairro { get; set; }
    public string? Cidade { get; set; }
    public string? Estado { get; set; }
    public string? Pais { get; set; } = "Brasil";
    public string? UF { get; set; }
    public string? Regiao { get; set; }
    public string? Complemento { get; set; }
    public string? Referencia { get; set; }
    public int? EnderecoTipoID { get; set; } = 1;
    public int? ID { get; set; } // ID do endereço
    public int? TipoID { get; set; } // TipoID do endereço
    public string? EnderecoReduzido { get; set; }
    public string? Tipo { get; set; } // Tipo do endereço (residencial, comercial, etc.)


    public void DadosPadrao()
    {
        if (string.IsNullOrWhiteSpace(Telefone))
        {
            Telefone = KeyGenerator.GetUniqueNumber(11);
        }

        if (string.IsNullOrWhiteSpace(CPF))
        {
            CPF = KeyGenerator.GetUniqueNumber(11);
        }

        if (string.IsNullOrWhiteSpace(Usuario))
        {
            Usuario = ManipularModels.GerarUsuario(NomeCompleto);
        }

        if (string.IsNullOrWhiteSpace(Email))
        {
            Email = Usuario + "@bopemail.com";
        }
    }

    public void NormalizaEndereco()
    {
        Cidade ??= "Rio de Janeiro";
        Estado ??= "Rio de Janeiro";
        Regiao ??= "Sudeste";
        UF ??= "RJ";
        Numero ??= "S/N";
        Rua ??= "Rua Exemplo";
        CEP = string.IsNullOrWhiteSpace(CEP) ? "00000000" : ManipularModels.LimparNumeros(CEP);
    }
}
