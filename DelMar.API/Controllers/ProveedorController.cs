using DelMar.API.DTOs;
using DelMar.API.Services.Interfaces;
using DelMar.API.Validadores.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DelMar.API.Controllers
{
    [Route("api/[controller]")]
    [Controller]
    public class ProveedorController : ControllerBase
    {
        private readonly IProveedorService _proveedorService;
        private readonly IProveedorValidador _validador;

        public ProveedorController(IProveedorService service, IProveedorValidador validador)
        {
            _proveedorService = service;
            _validador = validador;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categorias = await _proveedorService.GetAllAsync();
            return Ok(categorias);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var categoria = await _proveedorService.GetByIdAsync(id);

            return categoria == null ? NotFound() : Ok(categoria);
        }

        [HttpPost]
        public async Task<IActionResult> Create([Required][FromBody] ProveedorDTO model)
        {
            if (!_validador.Validar(model))
            {
                return BadRequest("Alguno de los campos es inválido");
            }

            var inserted = _proveedorService.InsertAsync(model);
            return Ok(inserted);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var deleted = await _proveedorService.DeleteAsync(id);
            return deleted ? Ok(id) : NotFound(id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] ProveedorDTO model)
        {
            var proveedor = _proveedorService.GetByIdAsync(id);

            if (proveedor == null)
            {
                return NotFound(id);
            }
            await _proveedorService.UpdateAsync(model);
            return Ok(model);
        }
    }
}
