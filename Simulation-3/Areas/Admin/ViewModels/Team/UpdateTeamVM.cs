using System.ComponentModel.DataAnnotations;

namespace Simulation_3.Areas.Admin.ViewModels.Team
{
    public class UpdateTeamVM
    {
        
        [MaxLength(20, ErrorMessage = "Max 20 symbol!")]
        public string Name { get; set; }
        
        [MaxLength(20, ErrorMessage = "Max 20 symbol!")]
        public string Job { get; set; }
        public string Image { get; set; }
        
        public IFormFile? Photo { get; set; }
    }
}
