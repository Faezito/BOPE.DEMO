using Newtonsoft.Json;

namespace Z1.Model.Interno
{
    public class LogDeErroModel
    {
        public int Id { get; set; }
        public string? Erro { get; set; }
        public DateTime DataErro { get; set; } = DateTime.Now.AddHours(-5);
        public string? ErroUrl { get; set; }
        public string? ErroJson { get; set; }
    }
}
