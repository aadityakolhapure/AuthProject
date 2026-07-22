using WebAPIProject.Data;
using WebAPIProject.Dto;
using Microsoft.EntityFrameworkCore;
using WebAPIProject.Model;

namespace WebAPIProject.Services
{
    public class EmployeeService(AppDbContext _context) : IEmployeeService
    {
        public async Task<Tuple<int, List<EmployeeDto>>> GetAllEmployeeAsync()
        {
            // Mapping is done from Employee to EmployeeDto.
            // We do not return the Employee entity directly because it may contain
            // sensitive or unnecessary fields. Instead, we create an EmployeeDto
            // containing only the fields that should be sent to the client.

            try
            {
                List<EmployeeDto> emp = new List<EmployeeDto>();

                var employees = await _context.Employees.ToListAsync();

                foreach (var item in employees)
                {
                    EmployeeDto dto = new EmployeeDto
                    {
                        Id = item.Id,
                        Name = item.Name,
                        CreatedDate = item.CreatedDate,
                        LastModifiedDate = item.LastModifiedDate,
                        DOB = item.DOB,
                        Department = item.Department,
                        Position = item.Position,
                        EmailAddress = item.EmailAddress
                    };

                    emp.Add(dto);
                }

                return new Tuple<int, List<EmployeeDto>>(1, emp);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Tuple<int, string>> CreateUser(EmployeeDto emp)
        {
            try
            {
                var exist = await _context.Employees.AnyAsync(e => e.EmailAddress == emp.EmailAddress);
                if (exist)
                {
                    return new Tuple<int, string>(0, "Employee already exist with same email address!");
                }
                //dto to model mapping
                var employee = new Employee
                {
                    Id = Guid.NewGuid(),
                    Name = emp.Name,
                    EmailAddress = emp.EmailAddress,
                    Department = emp.Department,
                    Position = emp.Position,
                    DOB = emp.DOB,
                    CreatedDate = DateTime.Now,
                    LastModifiedDate = null
                };

                await _context.AddAsync(employee);
                await _context.SaveChangesAsync();

                return new Tuple<int, string>(1, "Employee Created Successfully!!");

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Tuple<int, string>> Update(EmployeeDto emp)
        {
            try
            {
                var existing = await _context.Employees.FirstOrDefaultAsync(e => e.EmailAddress == emp.EmailAddress);
                if (existing == null)
                {
                    return new Tuple<int, string>(0, "Employee not exist!");
                }

                //update 
                existing.Name = string.IsNullOrWhiteSpace(emp.Name) ? existing.Name : emp.Name;
                existing.EmailAddress = string.IsNullOrWhiteSpace(emp.EmailAddress) ? existing.EmailAddress : emp.EmailAddress;
                existing.Department = string.IsNullOrWhiteSpace(emp.Department) ? existing.Department : emp.Department;
                existing.Position = string.IsNullOrWhiteSpace(emp.Position) ? existing.Position : emp.Position;
                existing.DOB = emp.DOB ?? existing.DOB;
                //existing.CreatedDate= emp.CreatedDate;
                existing.LastModifiedDate = DateTime.Now;

                _context.Employees.Update(existing);
                await _context.SaveChangesAsync();

                return new Tuple<int, string>(1, "Employee data updated successfully!");
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Tuple<int, string>> Delete(string email)
        {
            try
            {
                var exist = await _context.Employees.FirstOrDefaultAsync(e => e.EmailAddress == email);
                if (exist == null)
                {
                    return new Tuple<int, string>(0, "Employee not exist!!");
                }

                _context.Employees.Remove(exist);
                await _context.SaveChangesAsync();
                return new Tuple<int, string>(1, "Employee deleted successfully");
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
