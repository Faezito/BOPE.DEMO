namespace Z1.Model
{
    public class AtendimentoRQModel
    {
        private DateTime? _dataFim;

        public int? ID { get; set; }
        public int? PacienteID { get; set; }
        public int? EspecialistaID { get; set; }
        public int? EspecialidadeID { get; set; }
        public int? AreaID { get; set; }
        public DateTime? DataIni { get; set; }
        public DateTime? DataFim { get => _dataFim; set => _dataFim = value?.AddDays(1).AddSeconds(-1); }
    }
}
