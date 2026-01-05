namespace PeliculasApi.DTOs
{
    public class PaginationDTO
    {
        public int Page { get; set; } = 1;
        private int RecordsPerPage { get; set; } = 10;
        private readonly int maxRecordsPerPage = 50;

        public int RecordsPerPageValue
        {
            get { return RecordsPerPage; }
            set
            {
                RecordsPerPage = (value > maxRecordsPerPage) ? maxRecordsPerPage : value;
            }
        }
    }
}
