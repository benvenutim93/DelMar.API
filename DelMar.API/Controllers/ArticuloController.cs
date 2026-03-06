using DelMar.API.DAL.Interfaces;
using DelMar.API.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DelMar.API.Controllers
{
    [Route("api/[controller]")]
    [Controller]
    public class ArticuloController : ControllerBase
    {
        private readonly IDelMarUOW _unitOfWork;

        public ArticuloController(IDelMarUOW unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var articulos = await _unitOfWork.Articulos.GetAllAsync();
            return Ok(articulos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var articulo = await _unitOfWork.Articulos.GetById(id);

            return articulo == null ? NotFound() : Ok(articulo);
        }

        [HttpPost]
        public async Task<IActionResult> Create([Required][FromBody]Articulo articulo)
        {
            await _unitOfWork.Articulos.InsertAsync(articulo);
            await _unitOfWork.SaveAsync(); 
            return Ok(articulo);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            await _unitOfWork.Articulos.DeleteAsync(id);
            return Ok(id);
        }
    }
}
