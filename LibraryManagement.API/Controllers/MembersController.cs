using LibraryManagement.BLL;
using LibraryManagement.BLL.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : ControllerBase
    {
        private readonly MemberBLL _memberBLL;

        public MembersController(MemberBLL memberBLL)
        {
            _memberBLL = memberBLL;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var members = await _memberBLL.GetAllMembersAsync();
            return Ok(members);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var member = await _memberBLL.GetMemberByIdAsync(id);
            if (member == null) 
                return NotFound(new { Message = "العضو غير موجود." });
            return Ok(member);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SaveMemberDto dto)
        {
            var newId = await _memberBLL.AddMemberAsync(dto);
            var created = await _memberBLL.GetMemberByIdAsync(newId);
            return CreatedAtAction(nameof(GetById), new {id = newId}, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] SaveMemberDto dto)
        {
            var updated = await _memberBLL.UpdateMemberAsync(id, dto);
            if (!updated)
                return NotFound(new { Message = "العضو غير موجود لتحديثه." });

            return Ok(new { Message = "Member updated successfully." });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _memberBLL.DeleteMemberAsync(id);
            if (!deleted)
                return NotFound(new { Message = "العضو غير موجود للحذف." });

            return Ok(new { Message = "Member deleted successfully." });
        }
    }
}