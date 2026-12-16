using System.Threading.Tasks;
using LibraryManagement.BLL;
using LibraryManagement.BLL.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoansController : ControllerBase
    {
        private readonly LoanBLL _loanBLL;

        public LoansController(LoanBLL loanBLL)
        {
            _loanBLL = loanBLL;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var loans = await _loanBLL.GetAllLoansAsync();
            return Ok(loans);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var loan = await _loanBLL.GetLoanByIdAsync(id);
            if (loan == null)
                return NotFound(new { Message = "سجل الاستعارة غير موجود." });

            return Ok(loan);
        }

        [HttpPost("borrow")]
        public async Task<IActionResult> Borrow([FromBody] BorrowBookDto dto)
        {
            var newLoanId = await _loanBLL.BorrowBookAsync(dto);
            var created = await _loanBLL.GetLoanByIdAsync(newLoanId);
            return CreatedAtAction(nameof(GetById), new { id = newLoanId }, created);
        }

        [HttpPut("{id:int}/return")]
        public async Task<IActionResult> ReturnBook(int id)
        {
            var returned = await _loanBLL.ReturnBookAsync(id);
            if (!returned)
                return NotFound(new { Message = "سجل الاستعارة غير موجود." });

            return Ok(new { Message = "Book returned successfully." });
        }
    }
}