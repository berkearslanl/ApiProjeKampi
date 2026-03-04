using ApiProjeKampi.WebApi.Context;
using ApiProjeKampi.WebApi.Dtos.ChefDtos;
using ApiProjeKampi.WebApi.Entities;
using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProjeKampi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChefsController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ApiContext _context;
        private readonly IValidator<Chef> _validator;

        public ChefsController(IMapper mapper, ApiContext context, IValidator<Chef> validator)
        {
            _mapper = mapper;
            _context = context;
            _validator = validator;
        }
        [HttpGet]
        public IActionResult ChefList()
        {
            var values = _context.Chefs.ToList();
            return Ok(_mapper.Map<List<ResultChefDto>>(values));
        }
        [HttpDelete]
        public IActionResult DeleteChef(int id)
        {
            var value = _context.Chefs.Find(id);
            _context.Chefs.Remove(value);
            _context.SaveChanges();
            return Ok("Şef başarıyla silindi.");
        }
        [HttpGet("GetChef")]
        public IActionResult GetChef(int id)
        {
            var value = _context.Chefs.Find(id);
            return Ok(_mapper.Map<ResultChefDto>(value));
        }
        [HttpPost]
        public IActionResult CreateChef(CreateChefDto createChefDto)
        {
            var value = _mapper.Map<Chef>(createChefDto);
            var validationResult = _validator.Validate(value);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));
            }
            else
            {
                _context.Chefs.Add(value);
                _context.SaveChanges();
                return Ok("Şef başarıyla eklendi.");
            }
        }
        [HttpPut]
        public IActionResult UpdateChef(UpdateChefDto updateChefDto)
        {
            var value = _mapper.Map<Chef>(updateChefDto);
            var validationResult = _validator.Validate(value);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));
            }
            else
            {
                _context.Chefs.Update(value);
                _context.SaveChanges();
                return Ok("Şef başarıyla güncellendi.");
            }
        }
    }
}