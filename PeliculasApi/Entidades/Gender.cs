using PeliculasApi.Validations;
using System.ComponentModel.DataAnnotations;

namespace PeliculasApi.Entidades
{
    public class Gender
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "{0} field is required")]
        [StringLength(15, ErrorMessage = "{0} field must have minimun 10 characters or less")]
        [FirstLetterUpperCase]
        public required string Name { get; set; }
    }
}
