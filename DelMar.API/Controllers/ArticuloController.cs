using DelMar.API.DTOs;
using DelMar.API.Services;
using DelMar.API.Services.Interfaces;
using DelMar.API.Validadores.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DelMar.API.Controllers
{
    [Route("api/[controller]")]
    [Controller]
    public class ArticuloController : ControllerBase
    {
        private readonly IArticuloValidador _validador;
        private readonly IArticuloService _articuloService;

        public ArticuloController(IArticuloValidador validador, IArticuloService articuloService)
        {
            _validador = validador;
            _articuloService = articuloService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var articulos = _articuloService.GetAllAsync();
            return Ok(articulos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var articulo = await _articuloService.GetByIdAsync(id);

            return articulo == null ? NotFound() : Ok(articulo);
        }

        [HttpPost]
        public async Task<IActionResult> Create([Required][FromBody] ArticuloDTO model)
        {
            if (!_validador.Validar(model))
            {
                return BadRequest("Alguno de los campos es inválido");
            }

            var articulo = _articuloService.InsertAsync(model);
            return Ok(articulo);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var eliminado = await _articuloService.DeleteAsync(id);
            return eliminado ? Ok(id) : NotFound(id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] ArticuloDTO model)
        {
            var articulo = _articuloService.GetByIdAsync(id);

            if (articulo == null)
            {
                return NotFound(id);
            }
            await _articuloService.UpdateAsync(model);
            return Ok(model);
        }
    }
}
