using System.ComponentModel.DataAnnotations;

namespace mvcLab.ViewModels
{
    public class RoleVM
    {
        [Required(ErrorMessage = "Role name is required")]
        [Display(Name = "Role Name")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Role name must be between 3 and 50 characters")]
        public string RoleName { get; set; }
    }
}