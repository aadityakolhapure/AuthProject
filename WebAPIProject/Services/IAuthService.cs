using WebAPIProject.Dto;

namespace WebAPIProject.Services
{
    public interface IAuthService
    {
        Task<Tuple<int, string>> LoginUser(UserDto dto);
        Task<Tuple<int, string>> RegisterUser(UserDto dto);

    }
}
