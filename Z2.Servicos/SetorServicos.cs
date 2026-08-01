using Z1.Model;
using Z2.Servicos.Lib;
using Z3.DataAccess.Database;

namespace Z2.Servicos
{
    public interface ISetorServicos : ICRUDGenerico<SetorModel>
    {
        Task Cadastro(SetorModel dto);
        Task<List<SetorModel>> ListarSetores();
    }
    public class SetorServicos : CRUDGenerico<SetorModel>, ISetorServicos
    {
        private readonly IUsuarioServicos _usuarioServicos;
        public SetorServicos(BopeDbContext db, IUsuarioServicos usuarioServicos) : base(db)
        {
            _usuarioServicos = usuarioServicos;
        }

        public async Task Cadastro(SetorModel dto)
        {
            if (dto.Id == 0)
            {
                await Inserir(dto);
            }
            else
            {
                await Atualizar(dto);
            }
        }

        public async Task<List<SetorModel>> ListarSetores()
        {
            var usuarios = await _usuarioServicos.Listar(new UsuarioRQModel());
            var setores = await Listar();

            foreach (var setor in setores)
            {
                setor.Responsavel = usuarios.FirstOrDefault(x => x.PessoaID == setor.ResponsavelId);
            }

            return setores;
        }
    }
}
