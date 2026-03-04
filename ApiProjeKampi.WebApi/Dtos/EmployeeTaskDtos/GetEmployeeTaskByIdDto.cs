using ApiProjeKampi.WebApi.Entities;

namespace ApiProjeKampi.WebApi.Dtos.EmployeeTaskDtos
{
    public class GetEmployeeTaskByIdDto
    {
        public int EmployeeTaskId { get; set; }
        public string TaskName { get; set; }
        public byte TaskStatusValue { get; set; }
        public DateTime AssignDate { get; set; }//görevin atanma tarihi
        public DateTime DueDate { get; set; }//bitiş tarihi
        public string Priority { get; set; }
        public string TaskStatus { get; set; }
        public int ChefId { get; set; }
        public Chef Chef { get; set; }
    }
}
