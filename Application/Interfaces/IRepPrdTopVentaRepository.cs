using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IRepPrdTopVentaRepository
    {
        Task<IEnumerable<PrdTopVentas>> getAll(DateTime from, DateTime to);

    }
}
