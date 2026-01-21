using System.ComponentModel.DataAnnotations;

namespace Simulation_3.ViewModels.Account
{
    public class RegisterVM
    {
        [Required]
        [MaxLength(40,ErrorMessage ="Max 40 symbol!")]
        public string FullName { get; set; }
        [Required]
        [MaxLength(20, ErrorMessage = "Max 20 symbol!")]
        public string UserName { get; set; }
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }
    }
}
