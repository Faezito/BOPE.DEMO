using Microsoft.EntityFrameworkCore;
using Z3.DataAccess.Database;

namespace Z2.Servicos.Lib
{
    public interface ICRUDGenerico<TEntity> where TEntity : class
    {
        Task<List<TEntity>> Listar();
        Task<TEntity?> ObterPorId(int id);
        Task Inserir(TEntity entidade);
        Task InserirBulk(IEnumerable<TEntity> lst);
        Task Atualizar(TEntity entidade);
        Task Deletar(TEntity entidade);
        Task Deletar(int id);
        Task Salvar();
    }

    public class CRUDGenerico<TEntity> : ICRUDGenerico<TEntity> where TEntity : class
    {
        protected readonly BopeDbContext _db;
        public CRUDGenerico(BopeDbContext db)
        {
            _db = db;
        }

        public async Task<List<TEntity>> Listar()
        {
            return await _db.Set<TEntity>()
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task Inserir(TEntity entidade)
        {
            _db.Set<TEntity>().Add(entidade);
            await Salvar();
        }

        public async Task Atualizar(TEntity entidade)
        {
            _db.Set<TEntity>().Update(entidade);
            await Salvar();
        }

        public async Task Deletar(TEntity entidade)
        {
            _db.Set<TEntity>().Remove(entidade);
            await Salvar();
        }
        public async Task Salvar()
        {
            await _db.SaveChangesAsync();
        }

        public async Task InserirBulk(IEnumerable<TEntity> lst)
        {
            _db.Set<TEntity>().AddRange(lst);
            await Salvar();
        }

        public async Task<TEntity?> ObterPorId(int id)
        {
            return await _db.Set<TEntity>().FindAsync(id);
        }

        public async Task Deletar(int id)
        {
            var obj = await ObterPorId(id);
            if (obj != null)
                await Deletar(obj);
        }
    }
}