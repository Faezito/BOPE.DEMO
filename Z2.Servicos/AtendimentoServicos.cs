using Microsoft.Extensions.Caching.Memory;
using System.Transactions;
using Z1.Model;
using Z3.DataAccess;
using Z4.Bibliotecas;

namespace Z2.Servicos
{
    public interface IAtendimentoServicos
    {
        Task<List<AtendimentoModel>> ListarAtendimentos(AtendimentoRQModel model);
        Task<AtendimentoModel> Obter(AtendimentoRQModel model);
        Task<int?> Cadastrar(AtendimentoModel model);
        Task<int?> Atualizar(AtendimentoModel model);
        public Task<List<Funcionamento>> ListarFuncionamento(AtendimentoModel model);
        Task Deletar(AtendimentoModel model);
        Task FinalizarCancelarAtendimento(AtendimentoModel model);

        Task<PacienteConsultaModel> ObterPaciente(int PacienteID);
        Task<List<PacienteConsultaModel>> ListarPacientes();
        Task<List<PacienteConsultaModel>> ListarPacientes(AtendimentoRQModel model);
    }

    public class AtendimentoServicos : IAtendimentoServicos
    {
        private readonly IAtendimentoDataAccess _atendimentos;
        private readonly IEspecialidadeServicos _especialidade;
        private readonly IPessoaJuridicaServicos _sePJ;
        private readonly IMemoryCache _cache;

        public AtendimentoServicos(IAtendimentoDataAccess atendimentos, IEspecialidadeServicos especialidade, IPessoaJuridicaServicos sePJ,
            IMemoryCache cache)
        {
            _atendimentos = atendimentos;
            _especialidade = especialidade;
            _sePJ = sePJ;
            _cache = cache;
        }

        private static string KeyAreasAtuacao() => "areas";
        private static string KeyPacientes() => "pacientes";

        public async Task<int?> Cadastrar(AtendimentoModel model)
        {
            if (model.DataAtendimento < DateTime.Now) throw new Exception("Data inválida.");
            if (model.Especialidades.Count() <= 0) throw new Exception("Selecione uma especialidade ou especialista.");

            model.Telefone = ManipularModels.LimparNumeros(model.Telefone);
            model.DataAtendimento = model.DataAtendimento?.AddHours(9);

            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                try
                {
                    model.SituacaoID = "R";  // R - Reserva, C - Confirmado, E - Excluido, F - Finalizado, A - Ausente, J - Justificado

                    if (!model.PacienteID.HasValue)
                    {
                        model.PacienteID = await _atendimentos.InserirPaciente(model);
                        _cache.Remove(KeyPacientes());
                    }

                    foreach (var especialidade in model.Especialidades)
                    {
                        if (especialidade > 4000)
                        {
                            var especialista = await _sePJ.Obter(especialidade);
                            model.EspecialistaID = especialista.PessoaJuridicaID;
                            model.EspecialidadeID = especialista.EspecialidadeID;
                            model.AreaID = especialista.AreaID.Value;
                        }
                        else
                        {
                            var especialista = await _especialidade.Obter(especialidade);
                            model.EspecialistaID = null;
                            model.EspecialidadeID = especialista.ID;
                            model.AreaID = especialista.AreaID.Value;
                        }
                        await _atendimentos.Inserir(model);
                    }
                    scope.Complete();
                    return model.PacienteID;
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        public async Task<int?> Atualizar(AtendimentoModel model)
        {
            if (model.DataAtendimento < DateTime.Now) throw new Exception("Data inválida.");
            if (model.Especialidades.Count() <= 0) throw new Exception("Selecione uma especialidade ou especialista.");

            model.Telefone = ManipularModels.LimparNumeros(model.Telefone);
            model.DataCriacao = DateTime.Now;

            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                try
                {
                    await _atendimentos.DeletarAtendimentos(model);

                    foreach (var especialidade in model.Especialidades)
                    {
                        if (especialidade > 4000)
                        {
                            var especialista = await _sePJ.Obter(especialidade);
                            model.EspecialistaID = especialista.PessoaJuridicaID;
                            model.EspecialidadeID = especialista.EspecialidadeID;
                            model.AreaID = especialista.AreaID.Value;
                        }
                        else
                        {
                            var especialista = await _especialidade.Obter(especialidade);
                            model.EspecialistaID = null;
                            model.EspecialidadeID = especialista.ID;
                            model.AreaID = especialista.AreaID.Value;
                        }
                        await _atendimentos.Inserir(model);
                    }
                    scope.Complete();
                    return model.PacienteID;
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        public async Task Deletar(AtendimentoModel model)
        {
            await _atendimentos.Deletar(model);
        }

        public async Task<List<AtendimentoModel>> ListarAtendimentos(AtendimentoRQModel model)
        {
            var atendimentos = await _atendimentos.ListarAtendimento(model);
            var especialidades = await _especialidade.Listar(new EspecialidadeModel());

            foreach (var atendimento in atendimentos)
            {
                atendimento.Especialidades = atendimento.EspecialidadeIDs.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => int.Parse(x)).ToList();
                atendimento.EspecialidadesLista = especialidades.Where(x => atendimento.Especialidades.Contains(x.ID.Value)).ToList();
            }

            return atendimentos;
        }

        public async Task<List<PacienteConsultaModel>> ListarPacientes(AtendimentoRQModel model)
        {
            var pacientes = await _atendimentos.ListarPacientes();
            var consultas = await _atendimentos.ListarAtendimentos(model);
            var consultasIDs = consultas.Select(x => x.PacienteID).Distinct().ToList();
            pacientes = pacientes.Where(x => consultasIDs.Contains(x.PacienteID)).ToList();

            var especialidades = await _especialidade.Listar(new EspecialidadeModel());

            foreach (var paciente in pacientes)
            {
                paciente.Consultas = consultas.Where(x => x.PacienteID == paciente.PacienteID).ToList();
            }

            return pacientes;
        }

        public async Task<List<Funcionamento>> ListarFuncionamento(AtendimentoModel model)
        {
            return await _atendimentos.ListarFuncionamento(model);
        }

        public async Task<AtendimentoModel> Obter(AtendimentoRQModel model)
        {
            var lst = await ListarAtendimentos(model);
            var atendimento = lst.FirstOrDefault(x => x.ID == model.ID);
            return atendimento;
        }

        public async Task<PacienteConsultaModel> ObterPaciente(int PacienteID)
        {
            var paciente = await _atendimentos.ObterPaciente(PacienteID);
            if (paciente == null) throw new Exception("Paciente não encontrado!");

            paciente.Atendimentos = await _atendimentos.ListarAtendimentosPaciente(PacienteID);
            return paciente;
        }

        public async Task FinalizarCancelarAtendimento(AtendimentoModel model)
        {
            await _atendimentos.Atualizar(model);
        }

        public async Task<List<PacienteConsultaModel>> ListarPacientes()
        {
            if (_cache.TryGetValue(KeyPacientes(), out List<PacienteConsultaModel>? cache))
                return cache;

            var pacientes = await _atendimentos.ListarPacientes();
            var consultas = await _atendimentos.ListarAtendimentos(new AtendimentoRQModel());
            foreach (var paciente in pacientes)
                paciente.Consultas = consultas.Where(c => c.PacienteID == paciente.PacienteID).ToList();

            _cache.Set(KeyPacientes(), pacientes, TimeSpan.FromDays(3));
            return pacientes;
        }
    }
}
