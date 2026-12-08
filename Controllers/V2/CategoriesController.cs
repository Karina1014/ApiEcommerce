using ApiEcommerce.Constants;
using ApiEcommerce.Models.Dtos;
using ApiEcommerce.Repository;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;

namespace ApiEcommerce.Controllers.V2
{

    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("2.0")]
    [ApiController]
    [Authorize(Roles= "admin")]

    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public CategoriesController(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetCategoriesOrderById()
        {
            var categories = _categoryRepository.GetCategories().OrderBy(cat => cat.IdCategory);
            var categoriesDto = new List<CategoryDto>();
            foreach (var category in categories)
            {
                categoriesDto.Add(_mapper.Map<CategoryDto>(category));
            }
            return Ok(categoriesDto);
        }

        [AllowAnonymous]
        [HttpGet("{IdCategory:int}", Name = "GetCategoryV2")]
        //[ResponseCache(Duration = 10)]
        [ResponseCache(CacheProfileName = CacheProfiles.Default10)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetCategory(int IdCategory)
        {
            System.Console.WriteLine($"Buscando categoria con el id {IdCategory} a las {DateTime.Now} ");
            var category = _categoryRepository.GetCategory(IdCategory);
            System.Console.WriteLine($"Categoria encontrada con ID {IdCategory}"); 
            if (category == null)
            {
                return NotFound($"La categoria con el id {IdCategory} no existe");
            } 
            var CategoryDto = _mapper.Map<CategoryDto>(category);
            return Ok(CategoryDto);
        }

        //Metodo post
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult CreateCategory([FromBody]CreateCategoryDto createCategoryDto)
        {
            if (createCategoryDto == null)
            {
                return BadRequest(ModelState);
            }
            if (_categoryRepository.CategoryExists(createCategoryDto.Name))
            {
                ModelState.AddModelError("CustomError","La Categoria ya EXISTE");
                return BadRequest(ModelState);
            }
            var category = _mapper.Map<Category>(createCategoryDto);
            if(!_categoryRepository.CreateCategory(category))
            {
                ModelState.AddModelError("CustomError",$"Algo Salio mal al guardar el registro{category.Name}");
                return StatusCode(500,ModelState);
            }
            return CreatedAtRoute("GetCategoryV2", new { id = category.IdCategory }, category);
        }

        //Metodo modificar categoria
        [HttpPatch("{IdCategory=int}", Name = "UpdateCategoryV2")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult UpdateCategory(int IdCategory,[FromBody]CreateCategoryDto updateCategoryDto)
        {
            if (updateCategoryDto == null)
            {
                return BadRequest(ModelState);
            }
            if (_categoryRepository.CategoryExists(updateCategoryDto.Name))
            {
                ModelState.AddModelError("CustomError","La Categoria ya EXISTE");
                return BadRequest(ModelState);
            }
            var category = _mapper.Map<Category>(updateCategoryDto);
            if(!_categoryRepository.CreateCategory(category))
            {
                ModelState.AddModelError("CustomError",$"Algo Salio mal al actualizar el registro{category.Name}");
                return StatusCode(500,ModelState);
            }
            return NoContent();
        }

         //Metodo Eliminar
        [HttpDelete("{IdCategory=int}", Name = "DeleteCategoryV2")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult DeleteCategory(int IdCategory)
        {
            if (!_categoryRepository.CategoryExists(IdCategory))
            {
                return NotFound($"La categoria con el id{IdCategory} no existe");
            }
            var category = _categoryRepository.GetCategory(IdCategory);
            if (category == null)
            {
                return NotFound($"La categoria con el id{IdCategory} no existe");
            }
            if(!_categoryRepository.DeleteCategory(category) )
            {
                ModelState.AddModelError("CustomError",$"Algo Salio mal al actualizar el registro{category.Name}");
                return StatusCode(500,ModelState);
            }
            return NoContent();
        }
    }

    
}
