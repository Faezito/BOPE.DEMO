using BOPE.Z1.Model.Entidades;
using Microsoft.AspNetCore.Mvc;
using Z5.API.Services;

namespace Z5.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfuscarController(IPessoaServices pessoaServices, IPessoaInteressadaServices pessoaInteressadaServices, IEnderecoServices enderecoServices) : ControllerBase
    {
        private IPessoaServices pessoaServices = pessoaServices;
        private IPessoaInteressadaServices pessoaInteressadaServices = pessoaInteressadaServices;
        private IEnderecoServices enderecoServices = enderecoServices;

        [HttpGet("listar")]
        public async Task<IActionResult> Listar()
        {
            var lst = await pessoaServices.Listar();
            return Ok(lst);
        }

        [HttpGet("OfuscarPessoas")]
        public async Task<IActionResult> OfuscarPessoas()
        {
            var lst = await pessoaServices.OfuscarTabela();
            return Ok(lst);
        }

        [HttpGet("OfuscarInteressados")]
        public async Task<IActionResult> OfuscarInteressados()
        {
            var lst = await pessoaInteressadaServices.OfuscarTabela();
            return Ok(lst);
        }

        [HttpGet("OfuscarPacientes")]
        public async Task<IActionResult> OfuscarPacientes()
        {
            var lst = await pessoaServices.OfuscarPacientes();
            return Ok(lst);
        }

        [HttpGet("OfuscarEnderecos")]
        public async Task<IActionResult> OfuscarEnderecos()
        {
            await enderecoServices.OfuscarEnderecos();
            return Ok();
        }
    }
}
