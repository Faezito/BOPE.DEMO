namespace Z5.API.Services
{
    public interface IOfuscarServices
    {
        dynamic Ofuscar(string tabela, dynamic item);
    }

    public class OfuscarServices : IOfuscarServices
    {
        public dynamic Ofuscar(string tabela, dynamic item)
        {
            IDictionary<string, object> dados = item;

            if (tabela == "dbo.Pessoas" || tabela == "interessado.PessoasInteressadas")
            {
                dados["Nome"] = NomeAleatorio();
                dados["CPF"] = "00000000000";
                dados["Telefone"] = "00000000000";
                dados["Email"] = $"{NomeAleatorio().Replace(" ", ".").ToLower()}@teste.com";
            }

            if (tabela == "atendimento.Pacientes")
            {
                dados["Nome"] = NomeAleatorio();
                dados["Telefone"] = "00000000000";
            }

            if (tabela == "dbo.Enderecos" || tabela == "interessado.Enderecos")
            {
                dados["Rua"] = "Rua dos Bobos";
                dados["Numero"] = "0";
                dados["Complemento"] = "Casa";
                dados["Bairro"] = "Bairro Teste";
                dados["Cidade"] = "Cidade Teste";
                dados["Estado"] = "Estado Teste";
                dados["CEP"] = "00000000";
            }

            if (tabela == "dbo.PessoasJuridicas")
            {
                dados["RazaoSocial"] = "Empresa Teste LTDA";
                dados["CNPJ"] = "00000000000000";
                dados["Telefone"] = "00000000000";
                dados["Email"] = $"{NomeAleatorio().Replace(" ", ".").ToLower()}@teste.com";
            }

            return dados;
        }
        private string NomeAleatorio()
        {
            string[] nomes = {
                "Chandler Bing", "Rachel Green", "Ross Geller", "Ted Evelyn Mosby", "Barney Stinson", "Dean Winchester", "Charlie Harper",
                "River Song", "Amy Pond", "Jake Peralta", "Amy Santiago", "Claire Dunphy", "Phil Dunphy", "Hayley Dunphy", "Gloria Prichett"
            };
            Random rand = new Random();
            return nomes[rand.Next(nomes.Length)];
        }
    }
}


