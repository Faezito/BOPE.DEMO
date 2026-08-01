using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using Z4.Bibliotecas;

namespace Z1.Model
{
    public class PessoaModel : BaseModel
    {
        public int? PessoaID { get; set; }
        [Required(ErrorMessage = "O campo Nome Completo precisa ser preenchido.")]
        public string? NomeCompleto { get; set; }
        public string? Usuario { get; set; }
        public string? Email { get; set; }
        public string? CPF { get; set; }
        public string? Telefone { get; set; }
        [Required(ErrorMessage = "Selecione um gênero")]
        public string? Genero { get; set; }
        public string? GeneroTxt { get; set; }
        public string? FotoPerfilURL { get; set; }
        public string? FotoPerfilPublicID { get; set; }
        public IFormFile? Foto { get; set; }

        [Required(ErrorMessage = "O campo Data de Nascimento precisa ser preenchido.")]
        [Range(typeof(DateTime), "1753-01-01", "9999-12-31",
        ErrorMessage = "A Data de Nascimento deve estar entre 01/01/1753 e 31/12/9999.")]
        public DateTime DataNascimento { get; set; }
        public int? StatusCivilID { get; set; }
        public string? StatusCivil { get; set; }


        public void Normalizar()
        {
            if (!string.IsNullOrWhiteSpace(CPF))
                CPF = ManipularModels.LimparNumeros(CPF);

            if (!string.IsNullOrWhiteSpace(Telefone))
                Telefone = ManipularModels.LimparNumeros(Telefone);

            NomeCompleto = ManipularModels.FormatarNomeCompleto(NomeCompleto);
        }
    }
}
