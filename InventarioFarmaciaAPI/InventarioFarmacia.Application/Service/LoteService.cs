using InventarioFarmacia.Application.Contract;
using InventarioFarmacia.Application.Core;
using InventarioFarmacia.Application.Dtos.Lote;
using InventarioFarmacia.Infrastructure.Exceptions;
using InventarioFarmacia.Infrastructure.Interfaces;
using InventarioFarmacia.Infrastructure.Models;

namespace InventarioFarmacia.Application.Service
{
    public class LoteService : BaseService, ILoteService
    {
        public override string ObtenerModulo() => "Lotes";

        private readonly ILoteRepository _repo;

        public LoteService(ILoteRepository repo)
        {
            _repo = repo;
        }

        public async Task<ServiceResult> GetAll()
        {
            var lista = await _repo.ListarAsync();
            return Ok(lista.Select(ToDto).ToList(), "Lotes obtenidos.");
        }

        public async Task<ServiceResult> GetById(int id)
        {
            var model = await _repo.ObtenerAsync(id);
            return model is null ? Fail("El lote no existe.") : Ok(ToDto(model));
        }

        public async Task<ServiceResult> Add(LoteDto dto)
        {
            try
            {
                var creado = await _repo.CrearAsync(ToModel(dto));
                return Ok(ToDto(creado), "Lote creado correctamente.");
            }
            catch (LoteException ex) { return Fail(ex.Message); }
        }

        public async Task<ServiceResult> Update(int id, LoteDto dto)
        {
            try
            {
                await _repo.ActualizarAsync(id, ToModel(dto));
                return Ok(null, "Lote actualizado correctamente.");
            }
            catch (LoteException ex) { return Fail(ex.Message); }
        }

        public async Task<ServiceResult> Remove(int id)
        {
            try
            {
                await _repo.EliminarAsync(id);
                return Ok(null, "Lote eliminado correctamente.");
            }
            catch (LoteException ex) { return Fail(ex.Message); }
        }

        private static LoteDto ToDto(LoteModel m) => new()
        {
            Id = m.Id,
            NumeroLote = m.NumeroLote,
            FechaVencimiento = m.FechaVencimiento,
            Cantidad = m.Cantidad,
            MedicamentoId = m.MedicamentoId
        };

        private static LoteModel ToModel(LoteDto d) => new()
        {
            Id = d.Id,
            NumeroLote = d.NumeroLote,
            FechaVencimiento = d.FechaVencimiento,
            Cantidad = d.Cantidad,
            MedicamentoId = d.MedicamentoId
        };
    }
}