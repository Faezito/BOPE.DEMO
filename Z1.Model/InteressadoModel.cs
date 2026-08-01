using System.ComponentModel.DataAnnotations;
using Z1.Model;

public class InteressadoModel : PessoaModel
{
    [Required(ErrorMessage = "Selecione se a pessoa tem ou não interesse em estudo bíblico")]
    public bool? Interessado { get; set; }
    public string? InteressadoTxt { get; set; }
    public int[]? DiasEstudoIDs { get; set; }
    public int EstudoID { get; set; }
    public string? DiasEstudoIDsString { get; set; }
    public string? DiasEstudo { get; set; }
    public string? Projeto { get; set; }
    public int? ProjetoIndicacaoID { get; set; }
    public int? ProfessorID { get; set; }
    public string? Professor { get; set; }
    public int? SituacaoID { get; set; }
    public string? SituacaoCor { get; set; }
    public List<EnderecoModel> Enderecos { get; set; } = new List<EnderecoModel>();
}