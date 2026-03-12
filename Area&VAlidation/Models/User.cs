using Area_VAlidation.Validations;
using Newtonsoft.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace Area_VAlidation.Models
{
    public class User
    {
        [Required(ErrorMessage = "please enter Id")]
        [Range(0, int.MaxValue)]
        public int Id { get; set; }
        [MinLength(3,ErrorMessage ="name should have more than 3 characters")]
        [MaxLength(20,ErrorMessage = "name should have less than 20 characters")]
        public string Name { get; set; }

        [StringLength(30,MinimumLength =3,ErrorMessage = "name should have more than 3 & less than 30 characters")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        ErrorMessage = "Enter valid email address")]
        public string Email { get; set; }
        public string Password { get; set; }

        [MinAgeValidationAttributes(18)]
        public int Age { get; set; }

    }
}
