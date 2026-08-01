namespace Z1.Model
{
    public class PresencaModel : BaseModel
    {
        public int Id { get; set; }
        public int PessoaID { get; set; }
        public int Presencas { get; set; }
        public int Faltas { get; set; }
        public bool RecebeCesta { get; set; }
        public DateTime? DataDesclassificado { get; set; }
    }
}
