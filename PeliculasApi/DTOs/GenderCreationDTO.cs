using PeliculasApi.Validations;
using System.ComponentModel.DataAnnotations;

namespace PeliculasApi.DTOs
{
    public class GenderCreationDTO
    {
        [Required(ErrorMessage = "{0} field is required")]
        [StringLength(15, ErrorMessage = "{0} field must have minimun 10 characters or less")]
        [FirstLetterUpperCase]
        public required string Name { get; set; }
    }
}
