using ApiProjeKampi.WebApi.Context;
using ApiProjeKampi.WebApi.Dtos.GaleryDtos;
using ApiProjeKampi.WebApi.Entities;
using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProjeKampi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GaleriesController : ControllerBase
    {
        private readonly ApiContext _context;
        private readonly IMapper _mapper;

        public GaleriesController(ApiContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult GaleryList()
        {
            var values = _context.Galeries.ToList();
            return Ok(_mapper.Map<List<ResultGaleryDto>>(values));
        }
        [HttpDelete]
        public IActionResult DeleteGalery(int id)
        {
            var value = _context.Galeries.Find(id);
            _context.Galeries.Remove(value);
            _context.SaveChanges();
            return Ok("Silme işlemi başarılı");
        }
        [HttpGet("GetGalery")]
        public IActionResult GetGalery(int id)
        {
            var value = _context.Galeries.Find(id);
            return Ok(_mapper.Map<GetByIdGaleryDto>(value));
        }
        [HttpPost]
        public IActionResult CreateGalery(CreateGaleryDto createGaleryDto)
        {
            var value = _mapper.Map<Galery>(createGaleryDto);
            _context.Galeries.Add(value);
            _context.SaveChanges();
            return Ok("Ekleme işlemi başarılı");

        }
        [HttpPut]
        public IActionResult UpdateGalery(UpdateGaleryDto updateGaleryDto)
        {
            var value = _mapper.Map<Galery>(updateGaleryDto);
            _context.Galeries.Update(value);
            _context.SaveChanges();
            return Ok("Güncelleme işlemi başarılı");

        }
    }
}
