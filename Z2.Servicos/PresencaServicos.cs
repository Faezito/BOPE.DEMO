using Z1.Model;
using Z3.DataAccess;

namespace Z2.Servicos
{
    public interface IPresencaServicos
    {
        Task<List<CestaBasicaBeneficiarioModel>> ListarPresencas();
        Task<PresencaModel?> ObterPresencaPorPessoaID(int pessoaID);
        Task InserirRegistro(PresencaModel presenca);
        Task AtualizarRegistro(PresencaModel presenca);
        Task AtualizarDesclassificado(PresencaModel presenca);
        Task RemoverRegistro(int pessoaID);
        Task ZerarPresencas(PresencaModel presenca);
        Task ZerarFaltas(PresencaModel presenca);
    }

    public class PresencaServicos : IPresencaServicos
    {
        private readonly IPresencaDataAccess _daPresenca;
        public PresencaServicos(IPresencaDataAccess daPresenca)
        {
            _daPresenca = daPresenca;
        }

        public async Task AtualizarDesclassificado(PresencaModel presenca)
        {
            await _daPresenca.AtualizarDesclassificado(presenca);
        }

        public async Task AtualizarRegistro(PresencaModel presenca)
        {
            if (presenca.Presencas >= 4)
            {
                await _daPresenca.ZerarFaltas(presenca);
            }

            await _daPresenca.AtualizarRegistro(presenca);
        }

        public async Task InserirRegistro(PresencaModel presenca)
        {
            await _daPresenca.InserirRegistro(presenca);
        }

        public async Task<List<CestaBasicaBeneficiarioModel>> ListarPresencas()
        {
            return await _daPresenca.ListarPresencas();
        }

        public async Task<PresencaModel?> ObterPresencaPorPessoaID(int pessoaID)
        {
            return await _daPresenca.ObterPresencaPorPessoaID(pessoaID);
        }

        public async Task RemoverRegistro(int pessoaID)
        {
            await _daPresenca.RemoverRegistro(pessoaID);
        }

        public async Task ZerarFaltas(PresencaModel presenca)
        {
            await _daPresenca.ZerarFaltas(presenca);
        }

        public async Task ZerarPresencas(PresencaModel presenca)
        {
            await _daPresenca.ZerarPresencas(presenca);
        }
    }
}
