using System.ComponentModel.DataAnnotations;

namespace ApiProjeKampi.WebApi.Entities
{
    public class EmployeeTask
    {
        [Key]
        public int EmployeeTaskId { get; set; }
        public string TaskName { get; set; }
        public byte TaskStatusValue { get; set; }
        public DateTime AssignDate { get; set; }//görevin atanma tarihi
        public DateTime DueDate { get; set; }//bitiş tarihi
        public string Priority { get; set; }
        public string TaskStatus { get; set; }

        //çoka çok ilişki
        public List<EmployeeTaskChef> EmployeeTaskChefs { get; set; }
    }
}
