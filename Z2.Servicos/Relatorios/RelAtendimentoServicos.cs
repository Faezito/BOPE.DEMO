using Z1.Model.Relatorios;
using Z3.DataAccess.Relatorios;

namespace Z2.Servicos.Relatorios
{
    public interface IRelAtendimentoServicos
    {
        Task<DashboardAtendimentoModel> DashboardAtendimentos(int mes, int ano);
    }

    public class RelAtendimentoServicos : IRelAtendimentoServicos
    {
        private readonly IRelAtendimentoDataAccess _repo;
        public RelAtendimentoServicos(IRelAtendimentoDataAccess repo)
        {
            _repo = repo;
        }

        private List<GraficoModel> RelAreas(List<RelAtendimentoModel> lst)
        {
            var totalAtendimentos = lst.Count();

            var ret = lst.GroupBy(x => x.AreaID)
                .Select(group => new GraficoModel
                {
                    xAxis = group.First().Area,
                    Total = group.Count(),
                    Porcentagem = (group.Count() / totalAtendimentos).ToString("P0")

                })
            .ToList();

            return ret;
        }
        private List<GraficoModel> RelEspecialidades(List<RelAtendimentoModel> lst)
        {
            var totalAtendimentos = lst.Count();

            var ret = lst.GroupBy(x => x.EspecialidadeID)
                .Select(group => new GraficoModel
                {
                    xAxis = group.First().Especialidade,
                    Total = group.Count(),
                    Porcentagem = (group.Count() / totalAtendimentos).ToString("P0")

                })
            .ToList();

            return ret;
        }
        private List<GraficoModel> RelFaixaEtaria(List<RelAtendimentoModel> lst)
        {
            var totalAtendimentos = lst.Count();

            var ret = lst.GroupBy(x => x.FaixaEtaria)
                .Select(g => new GraficoModel
                {
                    Faixas = g.Key,
                    Homens = g.Count(x => x.Genero == "M"),
                    Mulheres = g.Count(x => x.Genero == "F"),
                })
            .ToList();

            return ret;
        }

        private List<GraficoModel> RelGenero(List<RelAtendimentoModel> lst)
        {
            var totalAtendimentos = lst.Count();

            var ret = lst.GroupBy(x => x.GeneroTxt)
                .Select(g => new GraficoModel
                {
                    xAxis = g.Key,
                    Total = g.Count()
                })
            .ToList();

            return ret;
        }

        private async Task<List<RelAtendimentoModel>> Listar(int mes, int ano)
        {
            var lst = await _repo.Listar(mes, ano); return lst;
        }

        public async Task<DashboardAtendimentoModel> DashboardAtendimentos(int mes, int ano)
        {
            DashboardAtendimentoModel ret = new();

            var lst = await Listar(mes, ano);
            var graficoAreas = RelAreas(lst);
            var graficoEspecialidades = RelEspecialidades(lst);
            var graficoFaixaEtaria = RelFaixaEtaria(lst);
            var graficoGeneros = RelGenero(lst);

            ret.GraficoAreas = graficoAreas;
            ret.GraficoEspecializacoes = graficoEspecialidades;
            ret.GraficoFaixaEtaria = graficoFaixaEtaria;
            ret.GraficoGenero = graficoGeneros;
            ret.Atendimentos = lst.ToList();

            return ret;
        }
    }
}
