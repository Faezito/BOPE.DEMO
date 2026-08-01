using Microsoft.EntityFrameworkCore;
using Z1.Model;
using Z1.Model.AgendaInterna;
using Z2.Servicos.Lib;
using Z3.DataAccess.Database;
using Z4.Bibliotecas;

namespace Z2.Servicos.AgendaInterna
{
    public interface IEventoServicos : ICRUDGenerico<EventoModel>
    {
        Task Cadastro(EventoModel dto);
        Task<List<EventoModel>> ListarEventosDoMes(AgendaDTO pesquisa);
        Task DeletarSemExcluir(int id);
        Task<EventoModel> ObterEventoPorId(int id);
    }

    public class EventoServicos : CRUDGenerico<EventoModel>, IEventoServicos
    {
        private readonly IDataEspecialServicos _dataEspecialServicos;
        public EventoServicos(BopeDbContext db, IDataEspecialServicos dataEspecialServicos) : base(db)
        {
            _dataEspecialServicos = dataEspecialServicos;
        }

        public async Task<List<EventoModel>> ListarEventosDoMes(AgendaDTO pesquisa)
        {
            List<EventoModel> eventosAgenda = new();
            var eventos = await (
                        from e in _db.Set<EventoModel>()
                        join s in _db.Set<SetorModel>()
                            on e.SetorId equals s.Id
                        where ((e.DataInicio >= pesquisa.DataInicio)
                        || (e.DataFim <= pesquisa.DataFim))
                        select new EventoModel
                        {
                            Id = e.Id,
                            Descricao = e.Descricao,
                            Setor = s,
                            DataInicio = e.DataInicio,
                            DataFim = e.DataFim,
                            Inicio = TimeOnly.FromDateTime(e.DataInicio),
                            Fim = TimeOnly.FromDateTime(e.DataFim)
                        })
                    .ToListAsync();

            eventosAgenda.AddRange(eventos);
            eventosAgenda.AddRange(await ListarDatasEspeciais(pesquisa.Ano));
            return eventosAgenda;
        }

        private async Task<List<EventoModel>> ListarDatasEspeciais(int Ano)
        {
            List<EventoModel> datasEspeciaisRet = new();
            var datasEspeciais = await _dataEspecialServicos.ListarDatasCompletas();
            foreach (var data in datasEspeciais)
            {
                var evt = new EventoModel
                {
                    Id = data.Id,
                    Descricao = data.Descricao,
                    DataInicio = new DateTime(Ano, data.Mes.Value, data.Dia.Value),
                    DataFim = new DateTime(Ano, data.Mes.Value, data.Dia.Value),
                    Inicio = new TimeOnly(0, 0, 0),
                    Fim = new TimeOnly(23, 59, 59),
                    SetorId = 0,
                    Setor = new SetorModel()
                };
                datasEspeciaisRet.Add(evt);
            }
            return datasEspeciaisRet;
        }

        public async Task Cadastro(EventoModel dto)
        {
            await ValidarData(dto);
            if (dto.DataInicio.Date != dto.DataFim.Date)
            {
                var eventos = DividirDias(dto);
                await InserirBulk(eventos);
                return;
            }

            if (dto.Id != 0)
                await Atualizar(dto);
            else
                await Inserir(dto);
        }

        public async Task DeletarSemExcluir(int id)
        {
            var evento = await ObterPorId(id);
            if (evento != null)
            {
                evento.DataDeletado = DateTime.Now;
                await Atualizar(evento);
            }
        }

        private async Task ValidarData(EventoModel evento)
        {
            if (evento.DataFim < evento.DataInicio)
                throw new Exception("A data final do evento não pode ser anterior à data inicial.");

            var existeConflito = await _db.Set<EventoModel>()
                .AsNoTracking()
                .AnyAsync(x =>
                    x.Id != evento.Id &&
                    evento.DataInicio < x.DataFim &&
                    evento.DataFim > x.DataInicio);

            if (existeConflito)
                throw new Exception("A data selecionada já está em uso.");
        }

        private List<EventoModel> DividirDias(EventoModel dto)
        {
            var eventos = new List<EventoModel>();

            var dataIni = dto.DataInicio;
            var dataFim = dto.DataFim;
            var horaIni = TimeOnly.FromDateTime(dataIni);
            var horaFim = TimeOnly.FromDateTime(dataFim);

            for (DateTime data = dataIni.Date; data <= dataFim.Date; data = data.AddDays(1))
            {
                var evento = dto.Clonar();
                evento.DataInicio = data.Add(horaIni.ToTimeSpan());
                evento.DataFim = data.Add(horaFim.ToTimeSpan());
                eventos.Add(evento);
            }

            return eventos;
        }

        public async Task<EventoModel> ObterEventoPorId(int id)
        {
            var evento = await (
                    from e in _db.Set<EventoModel>()
                    join s in _db.Set<SetorModel>()
                        on e.SetorId equals s.Id
                    where e.Id == id
                    select new EventoModel
                    {
                        Id = e.Id,
                        Descricao = e.Descricao,
                        Setor = s,
                        DataInicio = e.DataInicio,
                        DataFim = e.DataFim,
                        Inicio = TimeOnly.FromDateTime(e.DataInicio),
                        Fim = TimeOnly.FromDateTime(e.DataFim)
                    })
                    .FirstOrDefaultAsync();

            return evento ?? new();
        }
    }
}
