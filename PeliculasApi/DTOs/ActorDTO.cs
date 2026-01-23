namespace PeliculasApi.DTOs
{
    public class ActorDTO
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required DateTime DateOfBirth { get; set; }
        public IFormFile? Picture { get; set; }
    }
}
