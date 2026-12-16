using LibraryManagement.BLL;
using LibraryManagement.DAL.Exceptions;
using LibraryManagement.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace LibraryManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly AuthorBLL _authorBLL;
        public AuthorsController(AuthorBLL authorBLL)
        {
            _authorBLL = authorBLL;
        }

        [HttpGet]
        public async Task<ActionResult> GetAll() => Ok(await _authorBLL.GetAllAuthors());

        [HttpGet("{id:int}")]
        public async Task<ActionResult> GetById(int id)
        {
            var author = await _authorBLL.GetAuthorById(id);
            return author == null ? NotFound(new { Message = "Author not found." }) : Ok(author);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Author author)
        {
            var result = await _authorBLL.AddAuthor(author);
            if (!result.IsValid) return BadRequest(new {Message = result.Message});

            author.AuthorId = result.NewId;
            return CreatedAtAction(nameof(GetById), new { id = author.AuthorId }, author);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Author author)
        {
            author.AuthorId = id;
            var result = await _authorBLL.UpdateAuthor(id, author);
            if (! result.IsValid) return BadRequest(new { Message = result.Message});

            return Ok(new { Message = result.Message });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {

            var result = await _authorBLL.DeleteAuthor(id);
            if (!result.IsSuccess) return BadRequest(new { Message = result.Message });

            return Ok(new { Message = result.Message });
            
        }
    }
}
