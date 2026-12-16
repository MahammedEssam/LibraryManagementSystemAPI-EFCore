using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.DAL.Entities;
using LibraryManagement.DAL.Exceptions;

namespace LibraryManagement.DAL
{
    public class BookDAL
    {
        private readonly LibraryDbContext _context;
        public BookDAL(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<List<Book>> GetAllBooksAsync()
        {
            return await _context.Books
                .Include(b => b.Author)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _context.Books
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.BookId == id);
        }

        public async Task<int> AddBookAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return book.BookId;
        }

        public async Task<bool> UpdateBookAsync(Book book)
        {
            var existing = await _context.Books.FindAsync(book.BookId);
            if (existing == null) return false;

            existing.Title = book.Title;
            existing.Isbn = book.Isbn;
            existing.AuthorId = book.AuthorId;
            existing.TotalCopies = book.TotalCopies;
            existing.AvailableCopies = book.AvailableCopies;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return false;

            _context.Books.Remove(book);

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }

            catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException sqlEx && sqlEx.Number == 547)
            {
                throw new BusinessException("لا يمكن حذف هذا الكتاب لوجود استعارات مرتبطة به.");
            }
        }

        public async Task<bool> HasActiveLoansAsync(int bookId)
        {
            return await _context.Loans
                .AnyAsync(l => l.BookId == bookId && l.ReturnDate == null);
        }
    }
}
