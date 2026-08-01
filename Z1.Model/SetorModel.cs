using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Z1.Model
{
    public class SetorModel : BaseModel
    {
        public int Id { get; set; }
        [Display(Name = "Nome do Departamento")]
        public string Nome { get; set; }
        [Display(Name = "Departamento Pai")]
        public int? PaiId { get; set; }
        public SetorModel? Pai { get; set; }
        public ICollection<SetorModel> Filhos { get; set; } = [];
        [Display(Name = "Posição hierárquica")]
        public int? Hierarquia { get; set; }
        [Display(Name = "Responsável")]
        public int ResponsavelId { get; set; }
        [Display(Name = "Cor")]
        public string? Cor { get; set; }

        [NotMapped]
        public UsuarioModel? Responsavel { get; set; }
    }
}
