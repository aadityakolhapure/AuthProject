using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPIProject.Dto;
using WebAPIProject.GenericResponse;
using WebAPIProject.Model;
using WebAPIProject.Services;

namespace WebAPIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController(IEmployeeService _employeeService) : ControllerBase
    {
        [HttpGet("GetAllEmployee")]
        public async Task<IActionResult> GetAllEmployee()
        {
            try
            {
                var result = await _employeeService.GetAllEmployeeAsync();

                if (!result.Item2.Any())
                {
                    return NotFound(ResponseData<List<EmployeeDto>>.Failure(null, "Employee data not found"));
                }
                return Ok(ResponseData<List<EmployeeDto>>.Success(result.Item2, "Employee data found"));

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost("AddEmployee")]
        public async Task<IActionResult> AddEmployee([FromBody] EmployeeDto employee)
        {
            try
            {
                var result = await _employeeService.CreateUser(employee);

                if (result.Item1 == 0)
                {
                    return NotFound(ResponseData<string>.Failure(null, result.Item2));
                }
                return Ok(ResponseData<string>.Success(null, result.Item2));
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update(EmployeeDto emp)
        {
            try
            {
                var result = await _employeeService.Update(emp);

                if (result.Item1 == 0)
                {
                    return NotFound(ResponseData<string>.Failure(null, result.Item2));
                }
                return Ok(ResponseData<string>.Success(null, result.Item2));
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpDelete("DeleteEmployee")]
        public async Task<IActionResult> Delete([FromQuery] string email)
        {
            try
            {
                var result = await _employeeService.Delete(email);
                if (result == null) {
                    return NotFound(ResponseData<string>.Failure(null, result.Item2));
                }
                return Ok(ResponseData<string>.Success(null, result.Item2));
            }
            catch (Exception ex) {
                throw;
            }
        }
    }
}
