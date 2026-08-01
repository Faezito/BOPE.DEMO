using System.ComponentModel.DataAnnotations;
using Z4.Bibliotecas;

namespace Z1.Model
{
    public class UsuarioCadastroModel : UsuarioModel, IEnderecoModel
    {
        public bool EnviaSenhaPorEmail { get; set; }
        public string? EnderecoCompleto { get; set; }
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
        public int? ID { get; set; }
        public string? EnderecoReduzido { get; set; }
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
}
