using System.Threading.Tasks;
using WebApplication10.Data.Entities;

namespace WebApplication10.Services.Implementations
{
    public interface IUserRepositoryService
    {
        Task<User> Authenticate(string username, string password);
        Task RegisterUser(User newUser);
    }
}
