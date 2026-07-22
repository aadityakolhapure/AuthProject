using WebAPIProject.Dto;

namespace WebAPIProject.Services
{
    public interface IEmployeeService
    {
        Task<Tuple<int, List<EmployeeDto>>> GetAllEmployeeAsync();
        Task<Tuple<int, string>> CreateUser(EmployeeDto emp);
        Task<Tuple<int, string>> Update(EmployeeDto emp);
        Task<Tuple<int, string>> Delete(string email);
    }
}
