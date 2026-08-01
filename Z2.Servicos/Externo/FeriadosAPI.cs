using Microsoft.Extensions.Configuration;
using Z1.Model;
using Z1.Model.APIs;
using Z2.Servicos.Lib;

namespace Z2.Servicos.Externo
{
    public interface IFeriadosAPI
    {
        Task<List<DataEspecialModel>> FeriadosNacionais();
        Task<List<DataEspecialModel>> FeriadosEstaduais(string? uf = "RJ");

    }
    public class FeriadosAPI : IFeriadosAPI
    {
        private IClientFactoryGet _get;
        private IConfiguration _config;
        private int _Ano = DateTime.Today.Year;

        public FeriadosAPI(IClientFactoryGet get, IConfiguration config)
        {
            _get = get;
            _config = config;
        }

        public async Task<List<DataEspecialModel>> FeriadosEstaduais(string? uf = "RJ")
        {
            var url = $"{_config.GetValue<string>("APIs:FeriadosAPI")}";
            var endpoint = $"api/v1/feriados/estado/{uf}?ano={_Ano}";
            var token = _config.GetValue<string>("Tokens:FeriadosAPI");
            var estado = await _get.Get<FeriadosEstaduaisResponseDTO>(url, endpoint, token);
            return ExtrairFeriadosEstaduais(estado);
        }

        public Task<List<DataEspecialModel>> FeriadosNacionais()
        {
            throw new NotImplementedException();
        }

        private List<DataEspecialModel> ExtrairFeriadosEstaduais(FeriadosEstaduaisResponseDTO estado)
        {
            var feriados = new List<DataEspecialModel>();
            foreach (var feriado in estado.Feriados)
            {
                var data = DateTime.Parse(feriado.Data!);
                var res = new DataEspecialModel
                {
                    Data = data.Date,
                    Descricao = feriado.Nome,
                    Feriado = true,
                    Dia = data.Day,
                    Mes = data.Month,
                    Tipo = TipoDataComemorativa.Nacional,
                    Regra = TipoRegraData.Fixa
                };
                feriados.Add(res);
            }
            return feriados;
        }
    }
}
