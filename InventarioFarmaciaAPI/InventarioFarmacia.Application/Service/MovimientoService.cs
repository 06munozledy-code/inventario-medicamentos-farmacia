using InventarioFarmacia.Application.Contract;
using InventarioFarmacia.Application.Core;
using InventarioFarmacia.Application.Dtos.Movimiento;
using InventarioFarmacia.Infrastructure.Exceptions;
using InventarioFarmacia.Infrastructure.Interfaces;
using InventarioFarmacia.Infrastructure.Models;

namespace InventarioFarmacia.Application.Service
{
    public class MovimientoService : BaseService, IMovimientoService
    {
        public override string ObtenerModulo() => "Movimientos";

        private readonly IMovimientoInventarioRepository _repo;

        public MovimientoService(IMovimientoInventarioRepository repo)
        {
            _repo = repo;

        }

        public async Task<ServiceResult> GetAll()
        {
            var lista = await _repo.ListarAsync();
            return Ok(lista.Select(ToDto).ToList(), "Movimientos obtenidos.");
        }

        public async Task<ServiceResult> GetAll(int loteId)
        {
            var lista = await _repo.ListarAsync();
            var filtrados = lista.Where(m => m.LoteId == loteId).Select(ToDto).ToList();
            return Ok(filtrados, "Movimientos del lote obtenidos.");
        }

        public async Task<ServiceResult> Add(MovimientoDto dto)

        {
            try
            {
                var creado = await _repo.CrearAsync(new MovimientoInventarioModel
                {
                    TipoMovimiento = dto.TipoMovimiento,
                    Cantidad = dto.Cantidad,
                    Observacion = dto.Observacion,
                    LoteId = dto.LoteId
                });
                return Ok(ToDto(creado), "Movimiento registrado.");
            }
            catch (MovimientoInventarioException ex) { return Fail(ex.Message); }
        }

        private static MovimientoDto ToDto(MovimientoInventarioModel m) => new()
        {
            Id = m.Id,
            TipoMovimiento = m.TipoMovimiento,
            Cantidad = m.Cantidad,

            Fecha = m.Fecha,
            Observacion = m.Observacion,
            LoteId = m.LoteId
        };
    }
}