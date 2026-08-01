using Z4.Bibliotecas;

namespace Z1.Model
{
    public class EnderecoModel
    {
        public int? ID { get; set; }
        public int? PessoaID { get; set; }
        public string? Tipo { get; set; }
        public int? TipoID { get; set; }
        public string? CEP { get; set; }
        public string EnderecoCompleto => string.IsNullOrWhiteSpace(Rua) ? string.Empty : $"{Rua}, {Numero} - {Bairro}, {Cidade} - {Estado}, {CEP}";
        public string EnderecoReduzido => string.IsNullOrWhiteSpace(Rua) ? string.Empty : $"{Rua}, {Numero} - {Bairro}, {Cidade}";
        public string EnderecoMapsURL => string.IsNullOrWhiteSpace(Rua) ? string.Empty : $"https://www.google.com/maps/search/?api=1&query={Uri.EscapeDataString(EnderecoCompleto)}";
        public string? Rua { get; set; }
        public string? Numero { get; set; }
        public string? Bairro { get; set; }
        public string? Cidade { get; set; }
        public string? Estado { get; set; }
        public string? Pais { get; set; }
        public string? UF { get; set; }
        public string? Regiao { get; set; }
        public string? Complemento { get; set; }
        public string? Referencia { get; set; }


        public static EnderecoModel ExtrairEndereco(int? pessoaId, IEnderecoModel enderecoOriginal)
        {
            var endereco = new EnderecoModel()
            {
                Rua = enderecoOriginal.Rua ?? "Sem Rua",
                CEP = enderecoOriginal.CEP ?? "00000000",
                Numero = enderecoOriginal.Numero ?? "1",
                Bairro = enderecoOriginal.Bairro ?? "Sem Bairro",
                Cidade = enderecoOriginal.Cidade ?? "Rio de Janeiro",
                Estado = enderecoOriginal.Estado ?? "Rio de Janeiro",
                UF = enderecoOriginal.UF ?? "RJ",
                TipoID = enderecoOriginal.TipoID ?? 1,
                Regiao = enderecoOriginal.Regiao ?? "Sudeste",
                PessoaID = enderecoOriginal.PessoaID ?? pessoaId
            };
            return endereco;
        }

        public void NormalizarEndereco()
        {
            Rua ??= "Rua Sem Nome";
            CEP = string.IsNullOrWhiteSpace(CEP) ? "0000000" : ManipularModels.LimparNumeros(CEP);
            Numero ??= "1";
            Bairro ??= "Bairro Desconecido";
            Cidade ??= "Rio de Janeiro";
            Estado ??= "Rio de Janeiro";
            UF ??= "RJ";
            TipoID ??= 1;
            Regiao ??= "Sudeste";
        }

        public void NormalizarCEP()
        {
            CEP = string.IsNullOrWhiteSpace(CEP) ? "0000000" : ManipularModels.LimparNumeros(CEP);
        }
    }
    public interface IEnderecoModel
    {
        public int? ID { get; set; }
        public int? PessoaID { get; set; }
        public string? EnderecoCompleto { get; set; }
        public string? EnderecoReduzido { get; set; }
        public string? Tipo { get; set; }
        public int? TipoID { get; set; }
        public string? CEP { get; set; }
        public string? EnderecoMapsURL { get; set; }
        public string? Rua { get; set; }
        public string? Numero { get; set; }
        public string? Bairro { get; set; }
        public string? Cidade { get; set; }
        public string? Estado { get; set; }
        public string? Pais { get; set; }
        public string? UF { get; set; }
        public string? Regiao { get; set; }
        public string? Complemento { get; set; }
        public string? Referencia { get; set; }

    }
}
