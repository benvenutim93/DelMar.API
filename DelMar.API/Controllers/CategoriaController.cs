using DelMar.API.DAL.Interfaces;
using DelMar.API.DTOs;
using DelMar.API.Models;
using DelMar.API.Services;
using DelMar.API.Services.Interfaces;
using DelMar.API.Validadores.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DelMar.API.Controllers
{
    [Route("api/[controller]")]
    [Controller]
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;
        private readonly ICategoriaValidador _validador;
        public CategoriaController(ICategoriaService service, ICategoriaValidador validador)
        {
            _categoriaService = service;
            _validador = validador;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categorias = await _categoriaService.GetAllAsync();
            return Ok(categorias);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var categoria = await _categoriaService.GetByIdAsync(id);

            return categoria == null ? NotFound() : Ok(categoria);
        }

        [HttpPost]
        public async Task<IActionResult> Create([Required][FromBody] ProveedorDTO model)
        {
            if (!_validador.Validar(model))
            {
                return BadRequest("Alguno de los campos es inválido");
            }

            var inserted = _categoriaService.InsertAsync(model);
            return Ok(inserted);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var deleted = await _categoriaService.DeleteAsync(id);
            return deleted ? Ok(id) : NotFound(id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] ProveedorDTO model)
        {
            var categoria = _categoriaService.GetByIdAsync(id);

            if(categoria == null)
            {
                return NotFound(id);
            }
            await _categoriaService.UpdateAsync(model);
            return Ok(model);
        }
    }
}
