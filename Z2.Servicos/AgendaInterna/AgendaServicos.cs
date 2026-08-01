using Z1.Model.AgendaInterna;

namespace Z2.Servicos.AgendaInterna
{
    public interface IAgendaServicos
    {
        Task<AgendaMesViewModel> MontarAgenda(AgendaDTO pesquisa);
    }
    public class AgendaServicos : IAgendaServicos
    {
        private DateTime _hoje = DateTime.Today;
        private IEventoServicos _eventos;
        private IAnotacaoServicos _anotacoes;

        public AgendaServicos(IEventoServicos eventos, IAnotacaoServicos anotacoes)
        {
            _eventos = eventos;
            _anotacoes = anotacoes;
        }

        public async Task<AgendaMesViewModel> MontarAgenda(AgendaDTO pesquisa)
        {
            var eventos = await _eventos.ListarEventosDoMes(pesquisa);
            var eventosPorDia = eventos
                    .GroupBy(e => DateOnly.FromDateTime(e.DataInicio))  
                    .ToDictionary(g => g.Key, g => g.ToList());

            var primeiroDiaMes = new DateOnly(pesquisa.Ano, pesquisa.Mes, 1);

            int deslocamento = (int)primeiroDiaMes.DayOfWeek;

            var inicioCalendario = primeiroDiaMes.AddDays(-deslocamento);
            var anotacoes = await _anotacoes.Listar(pesquisa.Mes, pesquisa.Ano);

            var dias = Enumerable.Range(0, 42)
                .Select(i =>
                {
                    var data = inicioCalendario.AddDays(i);

                    return new DiaAgenda
                    {
                        Data = data,
                        EhDoMesAtual = data.Month == pesquisa.Mes,
                        Eventos = eventosPorDia.GetValueOrDefault(data, []),
                        Anotacoes = anotacoes.Where(x => x.Data == data.ToDateTime(new TimeOnly(0))).ToList(),
                    };
                })
                .ToList();

            AgendaMesViewModel agenda = new AgendaMesViewModel
            {
                Mes = pesquisa.Mes,
                Ano = pesquisa.Ano,
                Dias = dias
            };
            return agenda;
        }
    }
}
