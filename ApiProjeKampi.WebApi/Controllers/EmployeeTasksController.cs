using ApiProjeKampi.WebApi.Context;
using ApiProjeKampi.WebApi.Dtos.EmployeeTaskDtos;
using ApiProjeKampi.WebApi.Entities;
using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProjeKampi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeTasksController : ControllerBase
    {
        private readonly ApiContext _context;
        private readonly IMapper _mapper;
        private readonly IValidator<EmployeeTask> _validator;

        public EmployeeTasksController(ApiContext context, IMapper mapper, IValidator<EmployeeTask> validator)
        {
            _context = context;
            _mapper = mapper;
            _validator = validator;
        }
        [HttpGet]
        public IActionResult EmployeeTaskList()
        {
            var values = _context.EmployeeTasks.ToList();
            return Ok(_mapper.Map<List<ResultEmployeeTaskDto>>(values));
        }
        [HttpDelete]
        public IActionResult DeleteEmployeeTask(int id)
        {
            var value = _context.EmployeeTasks.Find(id);
            _context.EmployeeTasks.Remove(value);
            _context.SaveChanges();
            return Ok("Silme işlemi başarılı");
        }
        [HttpGet("GetEmployeeTask")]
        public IActionResult GetEmployeeTask(int id)
        {
            var value = _context.EmployeeTasks.Find(id);
            return Ok(_mapper.Map<GetEmployeeTaskByIdDto>(value));
        }
        [HttpPost]
        public IActionResult CreateEmployeeTask(CreateEmployeeTaskDto createEmployeeTaskDto)
        {
            var value = _mapper.Map<EmployeeTask>(createEmployeeTaskDto);
            var validationResult = _validator.Validate(value);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));
            }
            else
            {
                _context.EmployeeTasks.Add(value);
                _context.SaveChanges();
                return Ok("Ekleme işlemi başarılı");
            }
        }
        [HttpPut]
        public IActionResult UpdateEmployeeTask(UpdateEmployeeTaskDto updateEmployeeTaskDto)
        {
            var value = _mapper.Map<EmployeeTask>(updateEmployeeTaskDto);
            var validationResult = _validator.Validate(value);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));
            }
            else
            {
                _context.EmployeeTasks.Update(value);
                _context.SaveChanges();
                return Ok("Güncelleme işlemi başarılı");
            }
        }
    }
}
