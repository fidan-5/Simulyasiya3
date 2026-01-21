using System.ComponentModel.DataAnnotations;

namespace Simulation_3.ViewModels.Account
{
    public class LoginVM
    {
        [Required]
        [MaxLength(40,ErrorMessage ="Max 40 symbol!")]
        public string EmailOrUserName { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
