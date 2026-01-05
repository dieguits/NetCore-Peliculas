using PeliculasApi.Validations;
using System.ComponentModel.DataAnnotations;

namespace PeliculasApi.DTOs
{
    public class GenderDTO
    {
        public int Id { get; set; }
        public required string Name { get; set; }
    }
}
