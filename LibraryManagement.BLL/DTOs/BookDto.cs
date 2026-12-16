namespace LibraryManagement.BLL.DTOs
{
    public class BookDto
    {
        public int BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Isbn { get; set; } = string.Empty;
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public int AuthorId { get; set; }
        public string AuthorName { get; set; } = string.Empty; // لجلب اسم المؤلف مباشرة بدون كائنات متداخلة
    }
}
