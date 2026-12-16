namespace LibraryManagement.BLL.DTOs
{
    public class SaveBookDto
    {
        public string Title { get; set; } = string.Empty;
        public int AuthorId { get; set; }
        public string Isbn { get; set; } = string.Empty;
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
    }
}
