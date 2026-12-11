
using Microsoft.AspNetCore.Mvc;
using PetShopApiNovo.Models;
using System.Linq;

namespace PetShopApiNovo.Controllers
{
    [ApiController]
    [Route("api/pets")]
    public class PetsController : ControllerBase
    {
        // GET: api/pets
        [HttpGet]
        public IActionResult ListarPets()
        {
            return Ok(DadosEmMemoria.Pets);
        }

        // POST: api/pets
        [HttpPost]
        public IActionResult CadastrarPet(Pet pet)
        {
            // Verifica se o cliente existe
            bool clienteExiste = DadosEmMemoria.Clientes
                .Any(c => c.Id == pet.ClienteId);

            if (!clienteExiste)
            {
                return BadRequest("Cliente não encontrado.");
            }

            // Gera o ID automaticamente
            pet.Id = DadosEmMemoria.Pets.Count == 0
                ? 1
                : DadosEmMemoria.Pets.Max(p => p.Id) + 1;

            // Adiciona o pet à lista
            DadosEmMemoria.Pets.Add(pet);

            return StatusCode(201, pet);
        }

        // GET: api/pets/cliente/{clienteId}
        [HttpGet("cliente/{clienteId}")]
        public IActionResult ListarPetsPorCliente(int clienteId)
        {
            var pets = DadosEmMemoria.Pets
                .Where(p => p.ClienteId == clienteId)
                .ToList();

            return Ok(pets);
        }
    }
}
