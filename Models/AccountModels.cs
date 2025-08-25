using System.ComponentModel.DataAnnotations;

namespace WebApplication10.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Необходимо ввести имя пользователя")]
        public required string Username { get; set; }

        [Required(ErrorMessage = "Необходимо ввести пароль")]
        [DataType(DataType.Password)]
        public required string Password { get; set; }
    }

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Необходимо ввести имя пользователя")]
        public required string Username { get; set; }

        [Required(ErrorMessage = "Необходимо ввести email")]
        [EmailAddress(ErrorMessage = "Некорректный адрес электронной почты")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Необходимо ввести пароль")]
        [DataType(DataType.Password)]
        public required string Password { get; set; }
    }
}
