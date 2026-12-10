using InventarioFarmacia.Application.Contract;
using InventarioFarmacia.Application.Dtos.Movimiento;
using Microsoft.AspNetCore.Mvc;

namespace InventarioFarmaciaAPI.Controllers
{
    [ApiController]
    [Route("api/servicios/movimientos")]
    public class MovimientosServiceController : ControllerBase
    {
        private readonly IMovimientoService _service;

        public MovimientosServiceController(IMovimientoService service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAll());

        [HttpGet("lote/{loteId}")]
        public async Task<IActionResult> GetByLote(int loteId) => Ok(await _service.GetAll(loteId));

        [HttpPost]
        public async Task<IActionResult> Add(MovimientoDto dto)
        {
            var r = await _service.Add(dto);
            return r.Success ? Ok(r) : BadRequest(r);
        }
    }
}