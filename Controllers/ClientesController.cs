
using Microsoft.AspNetCore.Mvc;
using PetShopApiNovo.Models;
using System.Linq;

namespace PetShopApiNovo.Controllers
{
    [ApiController]
    [Route("api/clientes")]
    public class ClientesController : ControllerBase
    {
        // GET: api/clientes
        [HttpGet]
        public IActionResult ListarClientes()
        {
            return Ok(DadosEmMemoria.Clientes);
        }

        // POST: api/clientes
        [HttpPost]
        public IActionResult CadastrarCliente(Cliente cliente)
        {
            cliente.Id = DadosEmMemoria.Clientes.Count == 0
                ? 1
                : DadosEmMemoria.Clientes.Max(c => c.Id) + 1;

            DadosEmMemoria.Clientes.Add(cliente);

            return StatusCode(201, cliente);
        }
    }
}
