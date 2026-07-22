using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebAPIProject.Data;
using WebAPIProject.Dto;

namespace WebAPIProject.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Tuple<int, string>> LoginUser(UserDto dto)
        {
            try
            {
                if (dto == null) {
                    return new Tuple<int, string>(1, "Please fill all details!");
                }
                var existingUser = await _context.AccountUsers.FirstOrDefaultAsync(e => e.Email == dto.Email);

                if (existingUser == null)
                {
                    return new Tuple<int, string>(0, "User not exist");
                }
                //if (existingUSer.Password != dto.Password)
                //{
                //    return new Tuple<int, string>(1, "Password incorrect");
                //}
                var passwordHasher = new PasswordHasher<string>();
                var verifyPassword = passwordHasher.VerifyHashedPassword(dto.Email,existingUser.Password, dto.Password);
                if(verifyPassword == PasswordVerificationResult.Success)
                {
                    return new Tuple<int, string>(2, "Login Successful");
                }
                else if (verifyPassword == PasswordVerificationResult.SuccessRehashNeeded)
                {
                    existingUser.Password = PasswordHasing(dto);
                    _context.AccountUsers.Update(existingUser);
                    await _context.SaveChangesAsync();
                    return new Tuple<int, string>(2, "Login Successful");
                }
                else if(verifyPassword == PasswordVerificationResult.Failed)
                {
                    return new Tuple<int, string>(3, "Password incorrect");
                }
                return new Tuple<int, string>(4, "");

            }
            catch (Exception ex)
            {
                //return new Tuple<int, string>(3, "Something went wrong");
                throw;
            }
        }

        public async Task<Tuple<int, string>> RegisterUser(UserDto dto)
        {
            try
            {
                var existingUSer = await _context.AccountUsers.AnyAsync(e => e.Email == dto.Email);
                //anyasync return bool 

                if (existingUSer)
                {
                    return new Tuple<int, string>(0, "User already exist, Register new User!");
                }

                _context.AccountUsers.Add(new Model.User
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    Email = dto.Email,
                    Password = PasswordHasing(dto)
                });

                await _context.SaveChangesAsync();
                return new Tuple<int, string>(1, "User Register Successfully!!");
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private string PasswordHasing(UserDto dto)
        {
            var passwordhash = new PasswordHasher<string>();
            var hash = passwordhash.HashPassword(dto.Email, dto.Password);

            return hash;
        }
    }
}
