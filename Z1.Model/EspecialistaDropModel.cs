namespace Z1.Model
{
    public class EspecialistaDropModel
    {
        public List<PessoaJuridicaModel> Pj {  get; set; } = new List<PessoaJuridicaModel>();
        public List<EspecialidadeModel> Especialidades { get; set; } = new List<EspecialidadeModel>();
    }
}
