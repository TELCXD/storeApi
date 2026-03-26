using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class RepPrdTopVentaRepository : IRepPrdTopVentaRepository
    {
        private readonly AppDbContext _context;

        public RepPrdTopVentaRepository(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public async Task<IEnumerable<PrdTopVentas>> getAll(DateTime from, DateTime to)
        {
            DateTime FechaIni = Convert.ToDateTime(from.ToString("yyyy-MM-dd"));
            DateTime FechaFn = Convert.ToDateTime(to.ToString("yyyy-MM-dd"));

            var sql = $@"select TOP 5 
                                c.Id, 
                                c.Sku, 
                                c.Nombre, 
                                SUM(b.Cantidad) AS Cantidad, 
                                SUM(a.Total) Total
                                from pedidos a
                                inner join detallePedidos b
                                on a.Id = b.PedidoId
                                inner join productos c
                                on c.Id = b.ProductoId
                                where a.Estado = 'Confirmado'
                                and 
                                (a.Fecha BETWEEN CONVERT(DATETIME,@FechaIni+' 00:00:00',120) AND CONVERT(DATETIME,@FechaFn+' 23:59:59',120))
                                group by 
                                    c.Id, 
                                    c.Sku, 
                                    c.Nombre
                                order by 
                                    Cantidad desc";

            var topVentas = await _context.Database.SqlQueryRaw<PrdTopVentas>(
                sql,
                new SqlParameter("@FechaIni", FechaIni),
                new SqlParameter("@FechaFn", FechaFn)
            ).ToListAsync();

            return topVentas;
        }
    }
}
