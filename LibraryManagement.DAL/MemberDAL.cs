using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.DAL.Entities;
using LibraryManagement.DAL.Exceptions;

namespace LibraryManagement.DAL
{
    public class MemberDAL
    {
        private readonly LibraryDbContext _context;

        public MemberDAL(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<List<Member>> GetAllMembersAsync()
        {
            return await _context.Members.AsNoTracking().ToListAsync();
        }

        public async Task<Member?> GetMemberByIdAsync(int id)
        {
            return await _context.Members.FindAsync(id);
        }

        public async Task<int> AddMemberAsync(Member member)
        {
            _context.Members.Add(member);

            try
            {
                await _context.SaveChangesAsync();
                return member.MemberId;
            }
            catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
            {
                throw new BusinessException("البريد الإلكتروني مسجل مسبقاً لشخص آخر.");
            }
        }

        public async Task<bool> UpdateMemberAsync(Member member)
        {
            var existing = await _context.Members.FindAsync(member.MemberId);

            if (existing == null) return false;

            existing.Name = member.Name;
            existing.Email = member.Email;
            existing.PhoneNumber = member.PhoneNumber;

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
            {
                throw new BusinessException("البريد الإلكتروني مسجل مسبقاً لشخص آخر.");
            }
        }

        public async Task<bool> DeleteMemberAsync(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null) return false;

            _context.Members.Remove(member);

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException sqlEX && sqlEX.Number == 547)
            {
                throw new BusinessException("لا يمكن حذف هذا العضو لوجود سجلات استعارة تاريخية مرتبطة به.");
            }
        }

        public async Task<bool> HasActiveLoansAsync(int memberId)
        {
            return await _context.Loans.AnyAsync(l => l.MemberId == memberId && l.ReturnDate == null);
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        {
            return await _context.Members
                .AnyAsync(m => m.Email == email && (!excludeId.HasValue || m.MemberId != excludeId.Value));
        }

        private bool IsUniqueConstraintViolation (DbUpdateException ex)
        {
            if(ex.InnerException is Microsoft.Data.SqlClient.SqlException sqlEx)
            {
                return sqlEx.Number == 2627 || sqlEx.Number == 2601;
            }
            return false;
        }
    }
}