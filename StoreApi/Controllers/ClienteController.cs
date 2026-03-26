using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using StoreApi.Contracts.Cliente;

namespace StoreApi.Controllers
{
    [ApiController]
    [Route("api/clientes")]
    public class ClienteController : Controller
    {
        private readonly ClienteService _clienteService;

        public ClienteController(ClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var clientes = await _clienteService.getAll();
            var lstClients = new List<ClienteResponse>();
            foreach (var cliente in clientes)
            {
                lstClients.Add(new ClienteResponse
                {
                    Id = cliente.Id,
                    Nombre = cliente.Nombre,
                    Email = cliente.Email,
                    Telefono = cliente.Telefono,
                    fechaRegistro = cliente.fechaRegistro
                });
            }

            return Ok(lstClients);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var cliente = await _clienteService.getById(id);

            if(cliente == null)
                return NotFound();

            var clientResp = new ClienteResponse
            {
                Id = cliente.Id,
                Nombre = cliente.Nombre,
                Email = cliente.Email,
                Telefono = cliente.Telefono,
                fechaRegistro = cliente.fechaRegistro
            };

            return Ok(clientResp);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateClienteRequest clienteRequest)
        {
            var client = new Cliente
            {
                Nombre = clienteRequest.Nombre,
                Email = clienteRequest.Email,
                Telefono = clienteRequest.Telefono
            };

            await _clienteService.Add(client);
            return CreatedAtAction(nameof(Get), new { id = client.Id }, client);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] CreateClienteRequest clienteRequest)
        {
            var cliente = await _clienteService.getById(id);
            if (cliente == null)
            {
                return NotFound();
            }

            cliente.Nombre = clienteRequest.Nombre;
            cliente.Email = clienteRequest.Email;
            cliente.Telefono = clienteRequest.Telefono;

            if (id != cliente.Id) return BadRequest();

            await _clienteService.Update(cliente);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _clienteService.Delete(id);
            return NoContent();
        }
    }
}
