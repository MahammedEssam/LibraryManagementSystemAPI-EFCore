using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.DAL.Entities;
using LibraryManagement.DAL.Exceptions;

namespace LibraryManagement.DAL
{
    public class AuthorDAL
    {
        private readonly LibraryDbContext _context;
        public AuthorDAL(LibraryDbContext context)
        {
            _context = context;
        }
        public async Task<List<Author>> GetAllAuthorsAsync()
        {
            return await _context.Authors.AsNoTracking().ToListAsync();
        }
        public async Task<Author?> GetAuthorByIdAsync(int id)
        {
            return await _context.Authors.FindAsync(id);
        }
        public async Task<int> AddAuthorAsync(Author author)
        {
            _context.Authors.Add(author);
            await _context.SaveChangesAsync();
            return author.AuthorId;
        }
        public async Task<bool> UpdateAuthorAsync(Author author)
        {
            var existing = await _context.Authors.FindAsync(author.AuthorId);
            if (existing == null) return false;

            existing.Name = author.Name;
            existing.Nationality = author.Nationality;

            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteAuthorAsync(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null) return false;

            _context.Authors.Remove(author);

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 547 })
            {
                throw new BusinessException("لا يمكن حذف هذا المؤلف لوجود كتب مرتبطة به.");
            }
        }

        // Check for books by Author to prevent deletion
        public async Task<bool> HasBooksAsync(int authorId)
        {
            return await _context.Books.AnyAsync(b => b.AuthorId == authorId);
        }

        public async Task<bool> AuthorExistsAsync(int autherId)
        {
            return await _context.Authors.AnyAsync(a => a.AuthorId == autherId);
        }
    }
}
