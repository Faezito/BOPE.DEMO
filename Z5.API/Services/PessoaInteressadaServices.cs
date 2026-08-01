using BOPE.Z1.Model.Entidades;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Z5.API.Repository;
using Z5.API.Repository.Entidades;

namespace Z5.API.Services
{
    public interface IPessoaInteressadaServices : ICRUDGenerico<PessoaInteressada>
    {
        Task<List<PessoaInteressada?>> OfuscarTabela();
    }

    public class PessoaInteressadaServices : CRUDGenerico<PessoaInteressada>, IPessoaInteressadaServices
    {
        private readonly IGeminiServicos _gemini;
        public PessoaInteressadaServices(AppDbContext db, IGeminiServicos gemini) : base(db)
        {
            _gemini = gemini;
        }

        public async Task<List<PessoaInteressada?>> OfuscarTabela()
        {
            var pessoasOriginais = await _db.PessoasInteressadas.Where(x=>x.DataDeletado == null).ToListAsync();
            var Ids = pessoasOriginais.Select(x => x.PessoaId).ToList();
            var IdsString = string.Join(",", Ids);

            string prompt = @$"
Retorne apenas uma lista Json, mais nada, apenas a lista pura.
Para cada PessoaId na {IdsString}
Gere uma lista de objetos Json, contendo uma personagem falsa, de algum filme, desenho ou série famosa, utilizando o schema a seguir. Coloque o PessoaId no PessoaId, para CPF, CEP e Telefone, use apenas caracteres '0000000'
{{
  ""pessoaId"": 0,
  ""nomeCompleto"": ""string"",
  ""email"": ""string"",
  ""telefone"": ""string"",
  ""genero"": ""string"",
}}
";
            var pessoasJson = await _gemini.Prompt(prompt, 1);

            var pessoasNovas = JsonConvert.DeserializeObject<List<PessoaInteressada>>(pessoasJson);

            foreach (var pessoa in pessoasOriginais)
            {
                var fake = pessoasNovas
                    .First(x => x.PessoaId == pessoa.PessoaId);

                pessoa.NomeCompleto = fake.NomeCompleto;
                pessoa.Email = fake.Email;
                pessoa.Telefone = fake.Telefone;
            }

            await _db.SaveChangesAsync();

            return pessoasNovas;
        }
    }
}
