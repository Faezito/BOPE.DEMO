using System.ComponentModel.DataAnnotations;

namespace Z1.Model
{
    public class BairroModel
    {
        public int? ID { get; set; }

        [Required(ErrorMessage = "Digite o nome do bairro")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "O nome do bairro deve conter entre 3 e 150 caracteres")]
        public string Nome { get; set; }
        public int? CongregacaoID { get; set; }
    }
}