using Microsoft.EntityFrameworkCore;

namespace EFCoreWithAsp.netCore.Models
{
    public class Department
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; }
        public ICollection<Employee> Employees { get; set; }
        //collection navigation property to represent the one-to-many relationship with Employee
    }
}
