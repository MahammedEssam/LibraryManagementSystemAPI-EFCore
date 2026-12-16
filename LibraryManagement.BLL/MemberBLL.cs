using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryManagement.DAL;
using LibraryManagement.DAL.Entities;
using LibraryManagement.DAL.Exceptions;
using LibraryManagement.BLL.DTOs;
using System.Net.Mail;

namespace LibraryManagement.BLL
{
    public class MemberBLL
    {
        private readonly MemberDAL _memberDAL;
        public MemberBLL(MemberDAL memberDAL)
        {
            _memberDAL = memberDAL;
        }

        public async Task<List<MemberDto>> GetAllMembersAsync()
        {
            var members = await _memberDAL.GetAllMembersAsync();

            return members.Select(m => new MemberDto
            {
                MemberId = m.MemberId,
                Name = m.Name,
                Email = m.Email,
                Phone = m.PhoneNumber,
                JoinDate = m.JoinDate,
            }).ToList();
        }

        public async Task<MemberDto?> GetMemberByIdAsync(int id)
        {
            var m = await _memberDAL.GetMemberByIdAsync(id);
            if (m == null) return null;

            return new MemberDto
            {
                MemberId = m.MemberId,
                Name = m.Name,
                Email = m.Email,
                Phone = m.PhoneNumber,
                JoinDate = m.JoinDate,
            };
        }

        public async Task<int> AddMemberAsync(SaveMemberDto dto)
        {
            ValidateMember(dto);

            if(await _memberDAL.EmailExistsAsync(dto.Email))
            {
                throw new BusinessException("البريد الإلكتروني مستخدم بالفعل.");
            }

            var member = new Member
            { 
                Name = dto.Name,
                Email = dto.Email,
                PhoneNumber = dto.Phone,
                JoinDate = DateTime.UtcNow
            };

            return await _memberDAL.AddMemberAsync(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, SaveMemberDto dto)
        {
            ValidateMember(dto);

            if(await _memberDAL.EmailExistsAsync(dto.Email, id))
            {
                throw new BusinessException("البريد الإلكتروني مستخدم بالفعل بواسطة عضو آخر.");
            }

            var member = new Member 
            {
                MemberId = id,
                Name = dto.Name,
                Email = dto.Email,
                PhoneNumber = dto.Phone
            };

            return await _memberDAL.UpdateMemberAsync(member);
        }

        public async Task<bool> DeleteMemberAsync(int id)
        {
            var hasActiveLoans = await _memberDAL.HasActiveLoansAsync(id);

            if(hasActiveLoans)
                throw new BusinessException("لا يمكن حذف العضو لوجود استعارات نشطة عليه حالياً.");

            return await _memberDAL.DeleteMemberAsync(id);
        }

        private void ValidateMember(SaveMemberDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new BusinessException("اسم العضو مطلوب.");
            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new BusinessException("البريد الإلكتروني مطلوب.");
            if (!IsValidEmail(dto.Email))
                throw new BusinessException("تنسيق البريد الإلكتروني غير صحيح.");
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var mailAddress = new MailAddress(email);
                return mailAddress.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}