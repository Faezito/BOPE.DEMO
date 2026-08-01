using System.ComponentModel.DataAnnotations.Schema;

namespace Z1.Model
{
    public class BaseModel
    {
        public int? UsuarioLogado { get; set; }
        [NotMapped]
        public string? UsuarioLogadoString { get; set; }
        public DateTime? DataAlteracao { get; set; } = DateTime.Now;
        public DateTime? DataCriacao { get; set; } = DateTime.Now;
        public DateTime? DataDeletado { get; set; }
    }
}
