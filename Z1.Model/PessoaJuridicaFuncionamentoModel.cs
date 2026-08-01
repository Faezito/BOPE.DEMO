namespace Z1.Model
{
    public class Funcionamento
    {
        public int? EspecialistaID { get; set; }
        public int? PessoaJuridicaID { get; set; }
        public int? DiaID { get; set; }
        public TimeSpan? ManhaAbertura { get; set; }
        public TimeSpan? ManhaFechamento { get; set; }
        public TimeSpan? TardeAbertura { get; set; }
        public TimeSpan? TardeFechamento { get; set; }
    }
}
