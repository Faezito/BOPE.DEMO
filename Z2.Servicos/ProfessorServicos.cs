using Microsoft.Extensions.Caching.Memory;
using Z1.Model;
using Z3.DataAccess;

namespace Z2.Servicos
{
    public interface IProfessorServicos
    {
        Task<int?> AdicionarChamada(ChamadaCadastroModel model);
        Task<ChamadaModel> Obter(int Id);
        Task DeletarChamada(int id);
        Task<List<ChamadaModel>> ListarPresenca(ChamadaRQModel model);
        Task<List<UsuarioModel>> ListarProfessoresDrop();
    }

    public class ProfessorServicos : IProfessorServicos
    {
        private readonly IProfessorDataAccess _daProfessor;
        private readonly IPresencaServicos _presencaServicos;
        private readonly IMemoryCache _cache;

        public ProfessorServicos(IProfessorDataAccess daProfessor, IPresencaServicos presencaServicos, IMemoryCache cache)
        {
            _daProfessor = daProfessor;
            _presencaServicos = presencaServicos;
            _cache = cache;
        }

        private static string KeyProfessoresDrop() => "ProfessoresDrop";

        public async Task<int?> AdicionarChamada(ChamadaCadastroModel model)
        {
            var chamadaId = await _daProfessor.AdicionarChamada(model);
            var presenca = await _presencaServicos.ObterPresencaPorPessoaID(model.PessoaID.Value);

            if (presenca == null)
            {
                await _presencaServicos.InserirRegistro(new PresencaModel
                {
                    PessoaID = model.PessoaID.Value,
                    Presencas = model.Presente == true ? 1 : 0,
                    Faltas = model.Presente == false ? 1 : 0,
                    DataAlteracao = DateTime.Now,
                    UsuarioLogado = model.UsuarioLogado
                });
            }
            else
            {
                if (model.Presente == true)
                {
                    presenca.Presencas += 1;
                    if (presenca.Presencas >= 4) presenca.Faltas = 0;
                }
                else
                {
                    presenca.Faltas += 1;
                    if (presenca.Faltas >= 3) presenca.DataDesclassificado = DateTime.Now;
                }

                presenca.DataAlteracao = DateTime.Now;
                presenca.UsuarioLogado = model.UsuarioLogado;
                await _presencaServicos.AtualizarRegistro(presenca);
            }

            return chamadaId;
        }

        public async Task DeletarChamada(int id)
        {
            var chamada = await Obter(id);
            var presenca = await _presencaServicos.ObterPresencaPorPessoaID(chamada.PessoaID.Value);

            if (presenca != null)
            {
                if (chamada.Presente == true)
                {
                    presenca.Presencas -= 1;
                }
                else
                {
                    presenca.Faltas -= 1;
                    presenca.DataDesclassificado = null;
                    await _presencaServicos.AtualizarDesclassificado(presenca);
                }
                presenca.DataAlteracao = DateTime.Now;
                await _presencaServicos.AtualizarRegistro(presenca);
            }

            await _daProfessor.DeletarChamada(id);
        }

        public async Task<List<ChamadaModel>> ListarPresenca(ChamadaRQModel model)
        {
            return await _daProfessor.ListarPresenca(model);
        }

        public async Task<List<UsuarioModel>> ListarProfessoresDrop()
        {
            if(_cache.TryGetValue(KeyProfessoresDrop(), out List<UsuarioModel>? cachedProfessores))
                return cachedProfessores ?? new();

            var professores = await _daProfessor.ListarProfessoresDrop();
            _cache.Set(KeyProfessoresDrop(), professores, TimeSpan.FromHours(2));

            return professores ?? new List<UsuarioModel>();
        }

        public async Task<ChamadaModel> Obter(int Id)
        {
            var chamadas = await ListarPresenca(new ChamadaRQModel { ID = Id });
            return chamadas.SingleOrDefault();
        }
    }
}