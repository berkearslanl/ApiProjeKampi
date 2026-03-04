using ApiProjeKampi.WebApi.Context;
using ApiProjeKampi.WebApi.Dtos.EventDtos;
using ApiProjeKampi.WebApi.Entities;
using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProjeKampi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly ApiContext _context;
        private readonly IMapper _mapper;
        private readonly IValidator<YummyEvent> _validator;

        public EventsController(ApiContext context, IMapper mapper, IValidator<YummyEvent> validator)
        {
            _context = context;
            _mapper = mapper;
            _validator = validator;
        }
        [HttpGet]
        public IActionResult EventList()
        {
            var values = _context.YummyEvents.ToList();
            return Ok(_mapper.Map<List<ResultEventDto>>(values));
        }
        [HttpDelete]
        public IActionResult DeleteEvent(int id)
        {
            var value = _context.YummyEvents.Find(id);
            _context.YummyEvents.Remove(value);
            _context.SaveChanges();
            return Ok("Silme işlemi başarılı");
        }
        [HttpGet("GetEvent")]
        public IActionResult GetEvent(int id)
        {
            var value = _context.YummyEvents.Find(id);
            return Ok(_mapper.Map<GetByIdEventDto>(value));
        }
        [HttpPost]
        public IActionResult CreateEvent(CreateEventDto createEventDto)
        {
            var value = _mapper.Map<YummyEvent>(createEventDto);
            var validationResult = _validator.Validate(value);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));
            }
            else
            {
                createEventDto.Status = true;
                _context.YummyEvents.Add(value);
                _context.SaveChanges();
                return Ok("Ekleme işlemi başarılı");
            }
        }
        [HttpPut]
        public IActionResult UpdateEvent(UpdateEventDto updateEventDto)
        {
            var value = _mapper.Map<YummyEvent>(updateEventDto);
            var validationResult = _validator.Validate(value);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));
            }
            else
            {
                _context.YummyEvents.Update(value);
                _context.SaveChanges();
                return Ok("Güncelleme işlemi başarılı");
            }
        }
    }
}
