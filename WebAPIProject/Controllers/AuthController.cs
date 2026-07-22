using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WebAPIProject.Dto;
using WebAPIProject.GenericResponse;
using WebAPIProject.Services;

namespace WebAPIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] UserDto dto)
        {
            try
            {
                var result = await _authService.LoginUser(dto);
                if (result.Item1 == 0)
                {
                    return NotFound(ResponseData<string>.Failure(null, result.Item2));
                }
                if (result.Item1 == 3)
                {
                    return BadRequest(ResponseData<string>.Failure(null, result.Item2));
                }
                if (result.Item1 == 1)
                {
                    return BadRequest(ResponseData<string>.Failure(null, result.Item2));
                }

                return Ok(ResponseData<string>.Success(null, result.Item2));
            }
            catch (Exception e)
            {
                throw;
            }
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(UserDto dto_)
        {
            try
            {
                var result = await _authService.RegisterUser(dto_);
                if (result.Item1 == 0)
                {
                    return Ok(ResponseData<string>.Failure(null, result.Item2));
                }
                return Ok(ResponseData<string>.Success(null, result.Item2));
            }
            catch(Exception ex)
            {
                throw;
            }

        }
    }
}
