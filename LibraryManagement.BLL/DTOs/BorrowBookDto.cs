namespace LibraryManagement.BLL.DTOs
{
    public class BorrowBookDto
    {
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public int BorrowDays { get; set; } = 14;
    }
}
