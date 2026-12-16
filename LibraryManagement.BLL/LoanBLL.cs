using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryManagement.BLL.DTOs;
using LibraryManagement.DAL;
using LibraryManagement.DAL.Entities;
using LibraryManagement.DAL.Exceptions;

namespace LibraryManagement.BLL
{
    public class LoanBLL
    {
        private readonly LoanDAL _loanDAL;

        public LoanBLL(LoanDAL loanDAL)
        {
            _loanDAL = loanDAL;
        }

        public async Task<List<LoanDto>> GetAllLoansAsync()
        {
            var loans = await _loanDAL.GetAllLoansAsync();
            return loans.Select(MapToDto).ToList();
        }

        public async Task<LoanDto?> GetLoanByIdAsync(int id)
        {
            var loan = await _loanDAL.GetLoanByIdAsync(id);
            return loan == null ? null : MapToDto(loan);
        }

        public async Task<int> BorrowBookAsync(BorrowBookDto dto)
        {
            if (dto.BookId <= 0)
                throw new BusinessException("معرّف الكتاب غير صالح.");

            if (dto.MemberId <= 0)
                throw new BusinessException("معرّف العضو غير صالح.");

            if (dto.BorrowDays <= 0 || dto.BorrowDays > 60)
                throw new BusinessException("مدة الاستعارة يجب أن تكون أكبر من صفر و اصغر من 60.");

            return await _loanDAL.BorrowBookAsync(dto.BookId, dto.MemberId, dto.BorrowDays);
        }

        public async Task<bool> ReturnBookAsync(int loanId)
        {
            if (loanId <= 0)
                throw new BusinessException("معرّف الاستعارة غير صالح.");

            return await _loanDAL.ReturnBookAsync(loanId);
        }

        private static LoanDto MapToDto(Loan loan)
        {
            return new LoanDto
            {
                LoanId = loan.LoanId,
                BookId = loan.BookId,
                BookTitle = loan.Book?.Title ?? string.Empty,
                MemberId = loan.MemberId,
                MemberName = loan.Member?.Name ?? string.Empty,
                LoanDate = loan.LoanDate,
                DueDate = loan.DueDate,
                ReturnDate = loan.ReturnDate,
                Status = loan.Status
            };
        }
    }
}