using LibraryManagement.DAL;
using LibraryManagement.DAL.Entities;
using System.Threading.Tasks;

namespace LibraryManagement.BLL
{
    public class AuthorBLL
    {
        private readonly AuthorDAL _authorDAL;
        public AuthorBLL(AuthorDAL authorDAL)
        {
            _authorDAL = authorDAL;
        }
        public async Task<List<Author>> GetAllAuthors() => await _authorDAL.GetAllAuthorsAsync();
        public async Task<Author?> GetAuthorById(int id)
        {
            if(id <= 0) return null;
            return await _authorDAL.GetAuthorByIdAsync(id);
        }
        public async Task<(bool IsValid, string Message, int NewId)> AddAuthor(Author author)
        {
            if (string.IsNullOrWhiteSpace(author.Name)) 
                return(false, "Author name is required.", 0);

            int newId = await _authorDAL.AddAuthorAsync(author);
            return (true, "Author added successfully.", newId);
        }
        public async Task<(bool IsValid, string Message)> UpdateAuthor(int id, Author author)
        {
            if (id <= 0 || id != author.AuthorId)
                return (false, "Invalid Author ID.");

            if (string.IsNullOrWhiteSpace(author.Name))
                return (false, "Author name is required.");

            if(await _authorDAL.GetAuthorByIdAsync(id) == null)
                return (false, "Author not found.");

            bool updated = await _authorDAL.UpdateAuthorAsync(author);
            return updated ? (true, "Author updated successfully.") : (false, "Failed to update author.");
        }
        public async Task<(bool IsSuccess, string Message)> DeleteAuthor(int id)
        {
            if (id <= 0) return (false, "Invalid Author ID.");

            if (await _authorDAL.GetAuthorByIdAsync(id) == null)
                return (false, "Author not found.");

            // Protect deletion and prevent deletion if there are linked books
            if (await _authorDAL.HasBooksAsync(id)) 
                return (false, "Cannot delete author because there are books linked to this author.");

            bool deleted = await _authorDAL.DeleteAuthorAsync(id);
            return deleted ? (true, "Author deleted successfully.") : (false, "Failed to delete author.");
        }

    }
}
