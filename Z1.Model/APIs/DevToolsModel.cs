using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Z1.Model.APIs
{
    public class DevToolsChamadoModel
    {
        public int? id { get; set; }
        public string? titulo { get; set; }
        public string? descricao { get; set; }
        public int? status { get; set; }
        public int? prioridade { get; set; }
        public int? sistemaId { get; set; }
        public int? usuarioId { get; set; }
        public int? usuarioLogado { get; set; }
        public DateTime? dataAbertura { get; set; }
        public DateTime? dataFechamento { get; set; }
        public DateTime? dataAlteracao { get; set; }
    }

    public class DevToolsUpdateModel
    {
        public int? id { get; set; }
        public int sistemaId { get; set; } = 2;
        public string titulo { get; set; }
        public string texto { get; set; }
        public DateTime? dataAtualizacao { get; set; }
    }
}
