using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryManagement.DAL;
using LibraryManagement.DAL.Entities;
using LibraryManagement.DAL.Exceptions;
using LibraryManagement.BLL.DTOs;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.BLL
{
    public class BookBLL
    {
        private readonly BookDAL _bookDAL;
        private readonly AuthorDAL _authorDAL;

        public BookBLL(BookDAL bookDAL, AuthorDAL authorDAL)
        {
            _bookDAL = bookDAL;
            _authorDAL = authorDAL;
        }

        public async Task<List<BookDto>> GetAllBooksAsync()
        {
            var books = await _bookDAL.GetAllBooksAsync();

            return books.Select(b => new BookDto
            {
                BookId = b.BookId,
                Title = b.Title,
                Isbn = b.Isbn,
                TotalCopies = b.TotalCopies,
                AvailableCopies = b.AvailableCopies,
                AuthorId = b.AuthorId,
                AuthorName = b.Author?.Name ?? string.Empty
            }).ToList();
        }

        public async Task<BookDto?> GetBookByIdAsync(int id)
        {
            var b = await _bookDAL.GetBookByIdAsync(id);
            if (b == null) return null;

            return new BookDto
            {
                BookId = b.BookId,
                Title = b.Title,
                Isbn = b.Isbn,
                TotalCopies = b.TotalCopies,
                AvailableCopies = b.AvailableCopies,
                AuthorId = b.AuthorId,
                AuthorName = b.Author?.Name ?? string.Empty
            };
        }

        public async Task<int> AddBookAsync(SaveBookDto dto)
        {
            ValidateBook(dto);

            // التأكد أن المؤلف موجود
            var authorExists = await _authorDAL.AuthorExistsAsync(dto.AuthorId);
            if (!authorExists)
                throw new BusinessException("المؤلف غير موجود بالنظام.");

            var book = new Book
            {
                Title = dto.Title,
                Isbn = dto.Isbn,
                AuthorId = dto.AuthorId,
                TotalCopies = dto.TotalCopies,
                AvailableCopies= dto.AvailableCopies,
            };

            return await _bookDAL.AddBookAsync(book);
        }

        public async Task<bool> UpdateBookAsync(int id, SaveBookDto dto)
        {
            var existingBook = await _bookDAL.GetBookByIdAsync(id);
            if (existingBook == null)
                throw new BusinessException("الكتاب غير موجود.");

            ValidateBook(dto);

            var authorExists = await _authorDAL.AuthorExistsAsync(dto.AuthorId);
            if (!authorExists)
                throw new BusinessException("المؤلف غير موجود بالنظام.");

            existingBook.Title = dto.Title;
            existingBook.Isbn = dto.Isbn;
            existingBook.AuthorId = dto.AuthorId;
            existingBook.TotalCopies = dto.TotalCopies;
            existingBook.AvailableCopies = dto.AvailableCopies;

            return await _bookDAL.UpdateBookAsync(existingBook);
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            var hasActiveLoans = await _bookDAL.HasActiveLoansAsync(id);
            if (hasActiveLoans)
                throw new BusinessException("لا يمكن حذف الكتاب لوجود استعارات نشطة عليه حالياً.");

            return await _bookDAL.DeleteBookAsync(id);
        }

        private void ValidateBook(SaveBookDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new BusinessException("عنوان الكتاب مطلوب.");
            if (string.IsNullOrWhiteSpace(dto.Isbn))
                throw new BusinessException("رقم الـ ISBN مطلوب.");
            if (dto.TotalCopies < 0 || dto.AvailableCopies < 0)
                throw new BusinessException("عدد النسخ لا يمكن أن يكون بالسالب.");
            if (dto.AvailableCopies > dto.TotalCopies)
                throw new BusinessException("النسخ المتاحة لا يمكن أن تتجاوز الإجمالي.");
        }
    }
}
