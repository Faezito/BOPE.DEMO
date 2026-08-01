using Z1.Model.Entidades;

namespace Z1.Model.AgendaInterna
{
    public class DiaAgenda
    {
        public DateOnly Data { get; set; }

        public DayOfWeek DiaSemana => Data.DayOfWeek;

        public bool EhHoje => Data == DateOnly.FromDateTime(DateTime.Today);

        public bool EhDoMesAtual { get; set; }

        public bool TemEvento => Eventos.Count > 0;

        public List<EventoModel> Eventos { get; set; } = [];
        public List<AnotacaoAgenda> Anotacoes { get; set; } = [];
    }

    public class AgendaDTO
    {
        public int Mes {  get; set; }
        public int Ano {  get; set; }
        public DateTime DataInicio => new DateTime(Ano, Mes - 1, 15);
        public DateTime DataFim => new DateTime(Ano, Mes + 1, 15);
        public int SetorId {  get; set; }
    }
}