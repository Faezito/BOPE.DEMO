using System.Transactions;
using System.Web.Helpers;
using Z1.Model;
using Z2.Services.Externo;
using Z3.DataAccess;

namespace Z2.Servicos
{
    public interface ICestaBasicaServicos
    {
        public Task<int?> Cadastro(CestaBasicaModel model);
        public Task AdicionarEstoque(CestaBasicaModel model);
        public Task<List<CestaBasicaModel>> Listar();
        public Task<CestaBasicaModel> Obter(int id);
        public Task DeletarCesta(int id);
        public Task DeletarEntrega(int id, int usuarioId);

        public Task<CestaBasicaEntregaViewModel> ListarEntregas(DateTime? data, bool? colaboradores);
        Task<List<CestaBasicaBeneficiarioModel>> ListarCestasEntregues(int? tipoId = null);
        public Task<CestaBasicaBeneficiarioModel> ObterBeneficiario(int id);
        public Task<int?> RegistrarSaida(CestaEntregaModel model);
    }
    public class CestaBasicaServicos : ICestaBasicaServicos
    {
        #region CTOR
        private readonly ICestaBasicaDataAccess _cestaBasicaDA;
        private readonly IEmailServicos _email;
        private readonly IPresencaServicos _presencaServicos;

        public CestaBasicaServicos(ICestaBasicaDataAccess cestaBasicaDA, IEmailServicos email, IPresencaServicos presencaServicos)
        {
            _cestaBasicaDA = cestaBasicaDA;
            _email = email;
            _presencaServicos = presencaServicos;
        }
        #endregion

        public async Task AdicionarEstoque(CestaBasicaModel model)
        {
            await _cestaBasicaDA.AdicionarEstoque(model);
        }
        public async Task<int?> Cadastro(CestaBasicaModel model)
        {
            if (model.ID.HasValue)
            {
                int? id = await _cestaBasicaDA.Atualizar(model);
                var alteracoes = await AnalisarMudancas(model);
                return id.Value;
            }
            return await _cestaBasicaDA.Inserir(model);
        }
        public async Task DeletarCesta(int id)
        {
            await _cestaBasicaDA.DeletarCesta(id);
        }
        public async Task DeletarEntrega(int id, int usuarioId)
        {
            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                try
                {
                    var entregues = await ListarCestasEntregues();
                    var cestaEntregue = entregues.FirstOrDefault(x => x.ID == id);

                    await _cestaBasicaDA.AdicionarEstoque(new CestaBasicaModel
                    {
                        ID = cestaEntregue.CestaID,
                        Quantidade = 1,
                        UsuarioLogado = usuarioId,
                        DataAlteracao = DateTime.Now
                    });

                    var presenca = await _presencaServicos.ObterPresencaPorPessoaID(cestaEntregue.PessoaID.Value);
                    presenca.Presencas += 4;
                    await _presencaServicos.AtualizarRegistro(presenca);

                    await _cestaBasicaDA.DeletarEntrega(id);

                    scope.Complete();
                }
                catch (Exception ex)
                {
                    scope.Dispose();
                    throw ex;
                }
            }
        }
        public async Task<List<CestaBasicaModel>> Listar()
        {
            return await _cestaBasicaDA.Listar();
        }
        public async Task<CestaBasicaModel> Obter(int id)
        {
            return await _cestaBasicaDA.Obter(id);
        }
        public async Task<CestaBasicaEntregaViewModel> ListarEntregas(DateTime? data, bool? colaboradores)
        {
            CestaBasicaEntregaViewModel model = new CestaBasicaEntregaViewModel();
            model.Cestas = await Listar();
            var entregues = await ListarCestasEntregues();

            if (colaboradores == true)
            {
                model.Beneficiarios = await _cestaBasicaDA.ListarBeneficiariosPJ();
                model.Entregues = entregues.Where(x => x.TipoID < 20).ToList();
            }
            else
            {
                model.Desclassificados = await _cestaBasicaDA.ListarDesclassificados();
                model.Entregues = entregues.Where(x => x.TipoID == 20).ToList();
                model.Beneficiarios = await _presencaServicos.ListarPresencas();
            }

            return model;
        }
        public async Task<int?> RegistrarSaida(CestaEntregaModel model)
        {
            using (var scope = new TransactionScope(TransactionScopeOption.Required, TransactionScopeAsyncFlowOption.Enabled))
            {
                try
                {
                    CestaBasicaModel cesta = await _cestaBasicaDA.Obter(model.CestaID.Value);
                    await _cestaBasicaDA.RegistrarSaida(model);
                    await _cestaBasicaDA.RemoverEstoque(cesta);
                    var presenca = await _presencaServicos.ObterPresencaPorPessoaID(model.PessoaID.Value);
                    if (presenca != null)
                    {
                        presenca.Presencas -= 4;
                        await _presencaServicos.AtualizarRegistro(presenca);
                    }

                    scope.Complete();
                    return cesta.ID.Value;
                }
                catch (Exception ex)
                {
                    scope.Dispose();
                    throw ex;
                }
            }
        }
        public async Task<CestaBasicaBeneficiarioModel> ObterBeneficiario(int id)
        {
            //var lst = await ListarEntregas(null, null);
            var lst = await _presencaServicos.ListarPresencas();
            lst.AddRange(await _cestaBasicaDA.ListarBeneficiariosPJ());
            var pessoa = lst.FirstOrDefault(x => x.PessoaID == id);

            return pessoa;
        }
        public async Task<List<CestaBasicaBeneficiarioModel>> ListarCestasEntregues(int? tipoId = null)
        {
            return await _cestaBasicaDA.ListarCestasEntregues(tipoId);
        }
        private async Task<string> AnalisarMudancas(CestaBasicaModel model)
        {
            CestaBasicaModel antiga = await Obter(model.ID.Value);
            List<string> mudancas = new List<string>();
            string alteracoes = string.Empty;

            if (antiga.Descricao != model.Descricao
                || antiga.Custo != model.Custo
                || antiga.Quantidade != model.Quantidade
                || antiga.EstoqueMin != model.EstoqueMin
                || antiga.Itens != model.Itens
                )
            {
                if (antiga.Descricao != model.Descricao)
                    mudancas.Add($"Descrição alterada: {antiga.Descricao} -> {model.Descricao}");

                if (antiga.Custo != model.Custo)
                    mudancas.Add($"Custo alterado: {antiga.Custo} -> {model.Custo}");

                if (antiga.Quantidade != model.Quantidade)
                    mudancas.Add($"Quantidade alterada: {antiga.Quantidade} -> {model.Quantidade}");

                if (antiga.EstoqueMin != model.EstoqueMin)
                    mudancas.Add($"Estoque mínimo alterado: {antiga.EstoqueMin} -> {model.EstoqueMin}");

                if (antiga.Itens != model.Itens)
                    mudancas.Add($"Itens alterados: {antiga.Itens} -> {model.Itens}");

                alteracoes = string.Join("<br />", mudancas);
                await _email.EnviarCestaPorEmail(model, alteracoes);
            }
            return alteracoes;
        }

    }
}
