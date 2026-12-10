using InventarioFarmacia.Application.Contract;
using InventarioFarmacia.Application.Dtos.Lote;
using Microsoft.AspNetCore.Mvc;

namespace InventarioFarmaciaAPI.Controllers
{
    [ApiController]
    [Route("api/servicios/lotes")]
    public class LotesServiceController : ControllerBase
    {
        private readonly ILoteService _service;

        public LotesServiceController(ILoteService service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAll());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var r = await _service.GetById(id);
            return r.Success ? Ok(r) : NotFound(r);
        }

        [HttpPost]
        public async Task<IActionResult> Add(LoteDto dto)
        {
            var r = await _service.Add(dto);
            return r.Success ? Ok(r) : BadRequest(r);

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, LoteDto dto)
        {
            var r = await _service.Update(id, dto);
            return r.Success ? Ok(r) : BadRequest(r);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(int id)
        {
            var r = await _service.Remove(id);
            return r.Success ? Ok(r) : BadRequest(r);
        }
    }

}