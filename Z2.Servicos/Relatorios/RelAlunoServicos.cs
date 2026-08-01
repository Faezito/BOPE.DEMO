using Z1.Model.Relatorios;
using Z3.DataAccess.Relatorios;

namespace Z2.Servicos.Relatorios
{
    public interface IRelAlunoServicos
    {
        Task<DashboardAlunoModel> Dashboard();
    }
    public class RelAlunoServicos : IRelAlunoServicos
    {
        private readonly IRelAlunosDataAccess _relAlunosDataAccess;
        public RelAlunoServicos(IRelAlunosDataAccess relAlunosDataAccess)
        {
            _relAlunosDataAccess = relAlunosDataAccess;
        }

        public async Task<DashboardAlunoModel> Dashboard()
        {
            var hoje = DateTime.Now;

            var lstAlunos = await _relAlunosDataAccess.ListarAlunos();
            var totalAlunos = lstAlunos.Count();
            var desistentesMes = lstAlunos.Count(x => x.SituacaoID == 9 && x.DataAlteracao.Month == hoje.Month);

            DashboardAlunoModel ret = new();

            var graficoFaixaEtaria = RelFaixaEtaria(lstAlunos, totalAlunos);
            var graficoGeneros = RelGenero(lstAlunos, totalAlunos);
            var graficoEstudos = RelEstudos(lstAlunos, totalAlunos);
            var graficoBairros = RelBairros(lstAlunos, totalAlunos);
            var graficoProjeto = RelProjetos(lstAlunos, totalAlunos);
            var graficoCestaBasica = RelCestaBasica(lstAlunos, totalAlunos);
            var graficoEstudaEmCasa = RelEstudaEmCasa(lstAlunos, totalAlunos);
            var graficoStatusCivil = RelStatusCivil(lstAlunos, totalAlunos);
            var graficoSituacao = RelSituacao(lstAlunos, totalAlunos);

            ret.GraficoProjeto = graficoProjeto;
            ret.GraficoCestaBasica = graficoCestaBasica;
            ret.GraficoEstudaEmCasa = graficoEstudaEmCasa;
            ret.GraficoSituacao = graficoSituacao;
            ret.GraficoStatusCivil = graficoStatusCivil;
            ret.GraficoEstudos = graficoEstudos;
            ret.GraficoFaixaEtaria = graficoFaixaEtaria;
            ret.GraficoGenero = graficoGeneros;
            ret.TotalEstudando = lstAlunos.Count(x => x.SituacaoID == 4);
            ret.DesistentesMes = desistentesMes;
            ret.Alunos = lstAlunos.ToList();

            return ret;
        }

        private List<GraficoModel> RelCestaBasica(List<AlunoRelModel> lst, int totalAlunos)
        {
            var ret = lst.GroupBy(x => x.CestaBasica)
                .Select(group => new GraficoModel
                {
                    xAxis = group.Key ? "Sim" : "Não",
                    Total = group.Count(),
                    Porcentagem = (group.Count() / totalAlunos).ToString("P0")
                })
            .ToList();

            return ret;
        }

        private List<GraficoModel> RelEstudaEmCasa(List<AlunoRelModel> lst, int totalAlunos)
        {
            var ret = lst.GroupBy(x => x.EstudaEmCasaTxt)
                .Select(group => new GraficoModel
                {
                    xAxis = group.Key,
                    Total = group.Count(),
                    Porcentagem = (group.Count() / totalAlunos).ToString("P0")
                })
            .ToList();

            return ret;
        }
        private List<GraficoModel> RelStatusCivil(List<AlunoRelModel> lst, int totalAlunos)
        {
            var ret = lst.GroupBy(x => x.StatusCivil)
                .Select(group => new GraficoModel
                {
                    xAxis = group.Key,
                    Total = group.Count(),
                    Porcentagem = (group.Count() / totalAlunos).ToString("P0")
                })
            .ToList();

            return ret;
        }
        private List<GraficoModel> RelBairros(List<AlunoRelModel> lst, int totalAlunos)
        {
            var ret = lst.GroupBy(x => x.Bairro)
                .Select(group => new GraficoModel
                {
                    xAxis = group.Key,
                    Total = group.Count(),
                    Porcentagem = (group.Count() / totalAlunos).ToString("P0")
                })
            .ToList();

            return ret;
        }
        private List<GraficoModel> RelEstudos(List<AlunoRelModel> lst, int totalAlunos)
        {
            var ret = lst.GroupBy(x => x.Estudo)
                .Select(group => new GraficoModel
                {
                    xAxis = group.Key,
                    Total = group.Count(),
                    Porcentagem = (group.Count() / totalAlunos).ToString("P0")

                })
            .ToList();

            return ret;
        }
        private List<GraficoModel> RelFaixaEtaria(List<AlunoRelModel> lst, int totalAlunos)
        {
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
        private List<GraficoModel> RelGenero(List<AlunoRelModel> lst, int totalAlunos)
        {
            var ret = lst.GroupBy(x => x.GeneroTxt)
                .Select(g => new GraficoModel
                {
                    xAxis = g.Key,
                    Total = g.Count()
                })
            .ToList();

            return ret;
        }
        private List<GraficoModel> RelSituacao(List<AlunoRelModel> lst, int totalAlunos)
        {
            var ret = lst.GroupBy(x => x.Situacao)
                .Select(g => new GraficoModel
                {
                    xAxis = g.Key,
                    Total = g.Count()
                })
            .ToList();

            return ret;
        }
        private List<GraficoModel> RelProjetos(List<AlunoRelModel> lst, int totalAlunos)
        {
            var ret = lst.GroupBy(x => x.ProjetoIndicacaoNome)
                .Select(g => new GraficoModel
                {
                    xAxis = g.Key,
                    Total = g.Count()
                })
            .ToList();

            return ret;
        }
    }
}
