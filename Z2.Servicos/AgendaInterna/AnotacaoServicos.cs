using Microsoft.EntityFrameworkCore;
using Z1.Model.Entidades;
using Z2.Servicos.Lib;
using Z3.DataAccess.Database;
using Z4.Bibliotecas;

namespace Z2.Servicos.AgendaInterna
{
    public interface IAnotacaoServicos : ICRUDGenerico<AnotacaoAgenda>
    {
        Task<AnotacaoAgenda?> Obter(int id);
        Task<List<AnotacaoAgenda>> Listar(int mes, int ano);
        Task Cadastro(AnotacaoAgenda dto);
    }

    public class AnotacaoServicos : CRUDGenerico<AnotacaoAgenda>, IAnotacaoServicos
    {
        public AnotacaoServicos(BopeDbContext db) : base(db)
        {
        }

        public async Task Cadastro(AnotacaoAgenda dto)
        {
            dto.Data = dto.Data.Date;

            if(dto.Id != 0)
                await Inserir(dto);
            else
                await Atualizar(dto);
        }

        public async Task<List<AnotacaoAgenda>> Listar(int mes, int ano)
        {
            var dataIni = new DateTime(ano, mes, 1).AddDays(-15).Date;
            var dataFim = DateTimeExt.UltimoDiaDoMes(dataIni).AddDays(15).Date;

            var notas = await _db.Set<AnotacaoAgenda>().Where(x => x.Data >= dataIni && x.Data <= dataFim).ToListAsync();
            return notas;
        }

        public Task<AnotacaoAgenda?> Obter(int id)
        {
            return _db.Set<AnotacaoAgenda>().FirstOrDefaultAsync(x=> x.Id == id);
        }
    }
}
