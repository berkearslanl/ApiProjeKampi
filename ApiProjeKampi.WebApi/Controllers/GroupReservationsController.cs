using ApiProjeKampi.WebApi.Context;
using ApiProjeKampi.WebApi.Dtos.GroupReservationDtos;
using ApiProjeKampi.WebApi.Entities;
using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProjeKampi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GroupReservationsController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ApiContext _context;
        private readonly IValidator<GroupReservation> _validator;

        public GroupReservationsController(IMapper mapper, ApiContext context, IValidator<GroupReservation> validator)
        {
            _mapper = mapper;
            _context = context;
            _validator = validator;
        }
        [HttpGet]
        public IActionResult GroupReservationList()
        {
            var values = _context.GroupReservations.ToList();
            return Ok(_mapper.Map<List<ResultGroupReservationDto>>(values));
        }
        [HttpDelete]
        public IActionResult DeleteGroupReservation(int id)
        {
            var value = _context.GroupReservations.Find(id);
            _context.GroupReservations.Remove(value);
            _context.SaveChanges();
            return Ok("Silme işlemi başarılı!");
        }
        [HttpGet("GetGroupReservation")]
        public IActionResult GetGroupReservation(int id)
        {
            var value = _context.GroupReservations.Find(id);
            return Ok(_mapper.Map<ResultGroupReservationDto>(value));
        }
        [HttpPost]
        public IActionResult CreateGroupReservation(CreateGroupReservationDto createGroupReservationDto)
        {
            var value = _mapper.Map<GroupReservation>(createGroupReservationDto);
            var validationResult = _validator.Validate(value);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));
            }
            else
            {
                _context.GroupReservations.Add(value);
                _context.SaveChanges();
                return Ok("Ekleme işlemi başarılı!");
            }
        }
        [HttpPut]
        public IActionResult UpdateGroupReservation(UpdateGroupReservationDto updateGroupReservationDto)
        {
            var value = _mapper.Map<GroupReservation>(updateGroupReservationDto);
            var validationResult = _validator.Validate(value);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));
            }
            else
            {
                _context.GroupReservations.Update(value);
                _context.SaveChanges();
                return Ok("Güncelleme işlemi başarılı!");
            }
        }
    }
}
