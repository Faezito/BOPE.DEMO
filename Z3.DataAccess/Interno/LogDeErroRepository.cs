using Microsoft.EntityFrameworkCore;
using Z1.Model.Interno;
using Z3.DataAccess.Database;

namespace Z3.DataAccess.Interno
{
    public interface ILogDeErroRepository
    {
        Task LogarErro(LogDeErroModel log);
        Task<List<LogDeErroModel>> Listar();
        Task<LogDeErroModel?> Obter(int id);
        Task Deletar(LogDeErroModel log);
    }

    public class LogDeErroRepository : ILogDeErroRepository
    {
        private BopeDbContext _db;
        public LogDeErroRepository(BopeDbContext db) => _db = db;

        public async Task LogarErro(LogDeErroModel log)
        {
            _db.Add(log);
            await _db.SaveChangesAsync();
        }

        public async Task<List<LogDeErroModel>> Listar()
        {
            return await _db.LogsDeErro.AsNoTracking().ToListAsync();
        }

        public async Task<LogDeErroModel?> Obter(int id)
        {
            return await _db.LogsDeErro.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task Deletar(LogDeErroModel log)
        {
            _db.LogsDeErro.Remove(log);
            await _db.SaveChangesAsync();
        }
    }
}
