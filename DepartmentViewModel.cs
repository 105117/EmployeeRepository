using System.ComponentModel.DataAnnotations;

namespace EFCoreWithAsp.netCore.ViewModels
{
    public class DepartmentViewModel
    {
        public int DepartmentId { get; set; }

        [Required(ErrorMessage ="Department Name Required")]
        public string Name { get; set; }
            
    }
}
