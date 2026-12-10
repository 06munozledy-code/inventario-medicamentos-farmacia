using InventarioFarmacia.Application.Core;
using InventarioFarmacia.Application.Dtos.Movimiento;

namespace InventarioFarmacia.Application.Contract
{
    public interface IMovimientoService
    {
        Task<ServiceResult> GetAll();
        Task<ServiceResult> GetAll(int loteId); // sobrecarga
        Task<ServiceResult> Add(MovimientoDto dto);
    }
}