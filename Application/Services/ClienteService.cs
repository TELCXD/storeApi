using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ClienteService
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public async Task<IEnumerable<Cliente>> getAll()
        {
            return await _clienteRepository.getAll();
        }

        public async Task<Cliente?> getById(int Id)
        {
            return await _clienteRepository.getById(Id);
        }

        public async Task Add(Cliente cliente)
        {
            cliente.fechaRegistro = DateTime.Now;
            await _clienteRepository.Add(cliente);
        }

        public async Task Update(Cliente cliente)
        {
            cliente.fechaRegistro = DateTime.Now;
            await _clienteRepository.Update(cliente);
        }

        public async Task Delete(int Id)
        {
            await _clienteRepository.Delete(Id);
        }
    }
}
