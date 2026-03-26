using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class RepPrdTopVentaService
    {
        private readonly IRepPrdTopVentaRepository _IRepPrdTopVentaRepository;

        public RepPrdTopVentaService(IRepPrdTopVentaRepository repPrdTopVentaRepository)
        {
            _IRepPrdTopVentaRepository = repPrdTopVentaRepository;
        }

        public async Task<IEnumerable<PrdTopVentas>> getAll(DateTime from, DateTime to)
        {
            return await _IRepPrdTopVentaRepository.getAll(from, to);
        }
    }
}
