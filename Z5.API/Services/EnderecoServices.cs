using Z5.API.Repository;
using Z5.API.Repository.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Z5.API.Services
{
    public interface IEnderecoServices : ICRUDGenerico<Endereco>
    {
        Task OfuscarEnderecos();
    }
    public class EnderecoServices : CRUDGenerico<Endereco>, IEnderecoServices
    {
        public EnderecoServices(AppDbContext db) : base(db)
        {
        }

        public async Task OfuscarEnderecos()
        {
            var enderecos = await _db.Enderecos.ToListAsync();
            var enderecosInteressados = await _db.Set<EnderecoInteressado>().ToListAsync();

            foreach (var endereco in enderecos)
            {
                endereco.Rua = "Rua dos Alfeneiros";
                endereco.Numero = "4";
                endereco.Bairro = "Candelária";
                endereco.Cidade = "Albuquerque";
            }

            foreach (var endereco in enderecosInteressados)
            {
                endereco.Rua = "Rua dos Santos";
                endereco.Numero = "5";
                endereco.Bairro = "São José";
                endereco.Cidade = "Gotham City";
            }

            await Salvar();
        }
    }
}
