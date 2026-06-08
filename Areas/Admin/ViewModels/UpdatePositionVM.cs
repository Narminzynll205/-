using System.ComponentModel.DataAnnotations;

namespace WebApplication10.Areas.Admin.ViewModels
{
    public class UpdatePositionVM
    {



        public int Id { get; set; }
        [Required(ErrorMessage = "name is required")]
        [StringLength(20, ErrorMessage = "name can max 20 elements")]
        [MinLength(2, ErrorMessage = "name can min 2 elements")]
        public string Name { get; set; }
    }
}
