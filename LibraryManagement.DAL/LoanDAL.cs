using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.DAL.Entities;
using LibraryManagement.DAL.Exceptions;

namespace LibraryManagement.DAL
{
    public class LoanDAL
    {
        private readonly LibraryDbContext _context;

        public LoanDAL(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<List<Loan>> GetAllLoansAsync()
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Loan?> GetLoanByIdAsync(int id)
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.LoanId == id);
        }

        public async Task<int> BorrowBookAsync(int bookId, int memberId, int borrowDays)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. قفل صف الكتاب وصف العضو لمنع التنافس (Race Conditions)
                var book = await _context.Books
                    .FromSqlInterpolated($"SELECT * FROM Books WITH (UPDLOCK) WHERE BookId = {bookId}")
                    .FirstOrDefaultAsync();

                if (book == null)
                    throw new BusinessException("الكتاب غير موجود.");

                var member = await _context.Members
                    .FromSqlInterpolated($"SELECT * FROM Members WITH (UPDLOCK) WHERE MemberId = {memberId}")
                    .FirstOrDefaultAsync();

                if (member == null)
                    throw new BusinessException("العضو غير موجود.");

                // 2. التحقق من توفر نسخ
                if (book.AvailableCopies <= 0)
                    throw new BusinessException("لا توجد نسخ متاحة لهذا الكتاب حالياً.");

                // 3. التحقق من عدم استعارة نفس الكتاب حالياً بشكل نشط
                bool alreadyBorrowedSameBook = await _context.Loans
                    .AnyAsync(l => l.MemberId == memberId && l.BookId == bookId && l.ReturnDate == null);

                if (alreadyBorrowedSameBook)
                    throw new BusinessException("لا يمكن استعارة نفس الكتاب أكثر من مرة وهو قيد الاستعارة حالياً.");

                // 4. التحقق من الحد الأقصى للاستعارات النشطة (3 استعارات)
                int activeLoansCount = await _context.Loans
                    .CountAsync(l => l.MemberId == memberId && l.ReturnDate == null);

                if (activeLoansCount >= 3)
                    throw new BusinessException("لقد وصل العضو للحد الأقصى للاستعارات النشطة (3 استعارات).");

                // 5. إنشاء سجل الاستعارة وتحديث النسخ المتاحة
                var now = DateTime.UtcNow;
                var loan = new Loan
                {
                    BookId = bookId,
                    MemberId = memberId,
                    LoanDate = now,
                    DueDate = now.AddDays(borrowDays),
                    ReturnDate = null,
                    Status = 1
                };

                book.AvailableCopies -= 1;

                _context.Loans.Add(loan);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return loan.LoanId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> ReturnBookAsync(int loanId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // قفل صف الاستعارة لضمان عدم إرجاعها مرتين بشكل متزامن
                var loan = await _context.Loans
                    .FromSqlInterpolated($"SELECT * FROM Loans WITH (UPDLOCK) WHERE LoanId = {loanId}")
                    .FirstOrDefaultAsync();

                if (loan == null)
                    return false;

                if (loan.ReturnDate != null || loan.Status == 2)
                    throw new BusinessException("تم إرجاع هذا الكتاب مسبقاً.");

                // قفل صف الكتاب لتحديث AvailableCopies بأمان
                var book = await _context.Books
                    .FromSqlInterpolated($"SELECT * FROM Books WITH (UPDLOCK) WHERE BookId = {loan.BookId}")
                    .FirstOrDefaultAsync();

                if (book == null)
                    throw new BusinessException("الكتاب المرتبط بالاستعارة غير موجود.");

                loan.ReturnDate = DateTime.UtcNow;
                loan.Status = 2;
                book.AvailableCopies += 1;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}