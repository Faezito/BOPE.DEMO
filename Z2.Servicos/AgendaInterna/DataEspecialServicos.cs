using Z1.Model;
using Z2.Servicos.Externo;
using Z2.Servicos.Lib;
using Z3.DataAccess.Database;

namespace Z2.Servicos.AgendaInterna
{
    public interface IDataEspecialServicos : ICRUDGenerico<DataEspecialModel>
    {
        Task Cadastro(DataEspecialModel model);
        Task Deletar(int id);
        Task<List<DataEspecialModel>> AtualizarFeriadosEstaduais();
        Task<List<DataEspecialModel>> ListarDatasCompletas();
    }
    public class DataEspecialServicos : CRUDGenerico<DataEspecialModel>, IDataEspecialServicos
    {
        private readonly IFeriadosAPI _feriadosAPI;

        public DataEspecialServicos(BopeDbContext db, IFeriadosAPI feriadosAPI) : base(db)
        {
            _feriadosAPI = feriadosAPI;
        }
        public async Task Cadastro(DataEspecialModel model)
        {
            if (model.Id != 0)
            {
                await Atualizar(model);
            }
            else
            {
                await Inserir(model);
            }
        }

        public async Task<List<DataEspecialModel>> ListarDatasCompletas()
        {
            var datas = await Listar();
            if (!datas.Any(x => x.Mes == 12 && x.Dia == 25))
            {
                var estaduais = await AtualizarFeriadosEstaduais();
                datas.AddRange(estaduais);
            }
            return datas;
        }

        public async Task<List<DataEspecialModel>> AtualizarFeriadosEstaduais()
        {
            var feriadosEstaduais = await _feriadosAPI.FeriadosEstaduais();
            feriadosEstaduais.AddRange(CalcularFeriadosVariaveis());
            await InserirBulk(feriadosEstaduais);
            return feriadosEstaduais;
        }

        private List<DataEspecialModel> CalcularFeriadosVariaveis()
        {
            var feriadosVariaveis = new List<DataEspecialModel>();
            var anoAtual = DateTime.Now.Year;
            var pascoa = CalcularPascoa(anoAtual);
            feriadosVariaveis.Add(new DataEspecialModel
            {
                Descricao = "Páscoa",
                Data = pascoa,
                Feriado = true,
                Ativo = true,
                Mes = pascoa.Month,
                Dia = pascoa.Day
            });
            var diaDasMaes = CalcularSegundoDomingo(anoAtual, 5);
            feriadosVariaveis.Add(new DataEspecialModel
            {
                Descricao = "Dia das Mães",
                Data = diaDasMaes,
                Feriado = true,
                Ativo = true,
                Mes = diaDasMaes.Month,
                Dia = diaDasMaes.Day
            });
            var diaDosPais = CalcularSegundoDomingo(anoAtual, 8);
            feriadosVariaveis.Add(new DataEspecialModel
            {
                Descricao = "Dia dos Pais",
                Data = diaDosPais,
                Feriado = true,
                Ativo = true,
                Mes = diaDosPais.Month,
                Dia = diaDosPais.Day
            });
            return feriadosVariaveis;
        }

        private DateTime CalcularPascoa(int ano)
        {
            int a = ano % 19;
            int b = ano / 100;
            int c = ano % 100;
            int d = b / 4;
            int e = b % 4;
            int f = (b + 8) / 25;
            int g = (b - f + 1) / 3;
            int h = (19 * a + b - d - g + 15) % 30;
            int i = c / 4;
            int k = c % 4;
            int l = (32 + 2 * e + 2 * i - h - k) % 7;
            int m = (a + 11 * h + 22 * l) / 451;

            int mes = (h + l - 7 * m + 114) / 31;
            int dia = ((h + l - 7 * m + 114) % 31) + 1;

            return new DateTime(ano, mes, dia);
        }

        private DateTime CalcularSegundoDomingo(int ano, int mes)
        {
            DateTime primeiroDia = new DateTime(ano, mes, 1);

            while (primeiroDia.DayOfWeek != DayOfWeek.Sunday)
            {
                primeiroDia = primeiroDia.AddDays(1);
            }
            return primeiroDia.AddDays(7);
        }
    }
}
