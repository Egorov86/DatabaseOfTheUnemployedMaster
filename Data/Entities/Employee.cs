using System.ComponentModel.DataAnnotations;

namespace WebApplication10.Data.Entities
{
    public class Employee : Entity
    {
        [Required(ErrorMessage = "Имя обязательно")]
        [MaxLength(50)]
        [RegularExpression(@"^[^0-9]*$", ErrorMessage = "Нельзя вводить цифры в поле Имя.")]
        public required string LastName { get; set; }

        [Required(ErrorMessage = "Фамилия обязательна")]
        [MaxLength(50)]
        [RegularExpression(@"^[^0-9]*$", ErrorMessage = "Нельзя вводить цифры в поле Фамилия.")]
        public required string FirstName { get; set; }

        [MaxLength(50)]
        public required string MiddleName { get; set; }

        [MaxLength(100)]
        public required string Education { get; set; }

        [MaxLength(100)]
        public required string Profession { get; set; }

        [EmailAddress(ErrorMessage = "Некорректный адрес электронной почты")]
        public required string Email { get; set; }

        [Range(0, 60, ErrorMessage = "Опыт должен быть от 0 до 60 лет")]
        public required int WorkExperience { get; set; } = 0;

        public DateTime DateOfBirth { get; set; }

        [MaxLength(100)]
        public required string Address { get; set; }

        [Range(18, 70, ErrorMessage = "Возраст должен быть от 18 до 70 лет")]
        public int YearsOld { get; set; }

        [Phone]
        [RegularExpression(@"\d+", ErrorMessage = "В номере телефона допускаются только цифры")]
        public required string PhoneNumber { get; set; }
    }
}
