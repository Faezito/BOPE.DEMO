namespace Z1.Model.AgendaInterna
{
    public class AgendaMes
    {
        public int Ano { get; set; }
        public int Mes { get; set; }

        public List<DiaAgenda> Dias { get; set; } = [];
    }
}