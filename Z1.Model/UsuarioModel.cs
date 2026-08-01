using BOPE.Libraries.Login;
using System.ComponentModel.DataAnnotations;
using Z4.Bibliotecas;

namespace Z1.Model
{
    public class UsuarioModel : PessoaModel
    {
        public int? TotalRegistros { get; set; }
        public int? SituacaoID { get; set; }
        public string? Situacao { get; set; }
        public string? SituacaoCor { get; set; }
        public string? Senha { get; set; }
        public string? ConfirmacaoSenha { get; set; }
        public string? Tipo { get; set; }
        [Required(ErrorMessage = "O campo Cargo precisa ser preenchido.")]
        public int? TipoID { get; set; }
        public bool? SenhaTemporaria { get; set; }
        public int? EstudoID { get; set; }
        public string? EstudoBiblico { get; set; }
        public int[]? DiasEstudoIDs { get; set; }
        public string? DiasEstudoIDsString { get; set; }
        public string? DiasEstudo { get; set; }
        public string? Projeto { get; set; }
        public int? ProjetoIndicacaoID { get; set; }
        public int? ProfessorID { get; set; }
        public string? Professor { get; set; }
        public int? interessadoId { get; set; }
        public bool? Empresa { get; set; }
        public bool? CestaBasica { get; set; }
        public DateTime? UltimaSessao { get; set; }
        public DateTime? DataSituacaoAlterada { get; set; }
        public int? SituacaoAnteriorID { get; set; }
        public bool? EstudaEmCasa { get; set; }
        public bool? EstudaRemoto { get; set; }
        public int Licao { get; set; }
        public string? LocalEstudo { get { return EstudaEmCasa == true ? "Casa" : "Igreja"; }}
        public List<EnderecoModel> Enderecos { get; set; } = new List<EnderecoModel>();


        public void DadosPadrao()
        {
            if (string.IsNullOrWhiteSpace(Telefone))
            {
                Telefone = KeyGenerator.GetUniqueNumber(11);
            }

            if (string.IsNullOrWhiteSpace(CPF))
            {
                CPF = KeyGenerator.GetUniqueNumber(11);
            }

            if (string.IsNullOrWhiteSpace(Usuario))
            {
                Usuario = ManipularModels.GerarUsuario(NomeCompleto);
            }

            if (string.IsNullOrWhiteSpace(Email))
            {
                Email = Usuario + "@bopemail.com";
            }

            TipoID = TipoID ?? 20;

            if (TipoID == 20 && !ProfessorID.HasValue)
                throw new Exception("Selecione um professor para o aluno.");

            EstudaEmCasa = EstudaEmCasa ?? false;
            EstudaRemoto = EstudaEmCasa ?? false;

            ProfessorID = TipoID == 20 && !ProfessorID.HasValue ? UsuarioLogado : ProfessorID;
        }
    }

    public class UsuarioDropModel
    {
        public int id { get; set; }
        public string text { get; set; }
    }
}
