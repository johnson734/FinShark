using FinShark.Api.DTOs.Auth;
using FinShark.Api.Models;
using FinShark.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Rewrite;
using Microsoft.EntityFrameworkCore;

namespace FinShark.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController:ControllerBase
    {
        private readonly UserManager<AppUser> userManager;
        private readonly ITokenService tokenService;
        private readonly Microsoft.AspNetCore.Identity.SignInManager<AppUser> signInManager;

        public AuthController(UserManager<AppUser> userManager,ITokenService tokenService ,SignInManager<AppUser> signInManager)
        {
            this.userManager = userManager;
            this.tokenService = tokenService;
            this.signInManager = signInManager;
        }



        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            { 
                //AppUser

                var appUser = new AppUser
                {
                    UserName = dto.UserName,
                    Email = dto.Email
                };

               var CreateUser= await userManager.CreateAsync(appUser, dto.Password);

                if(CreateUser.Succeeded)
                {
                    var roleResult = await userManager.AddToRoleAsync(appUser,"User");
                    if (roleResult.Succeeded)
                    {
                        return Ok( new NewUserDto
                        {
                            UserName=appUser.UserName,
                            Email=appUser.Email,
                            Token=tokenService.CreateToken(appUser)
                        });
                        //return Ok("User created successfully...");
                    }
                    else
                    {
                        return StatusCode(500,roleResult.Errors);
                    }
                } 
                else
                {
                    return StatusCode(500, CreateUser.Errors); 
                }
            }
            catch(Exception ex)
            {
                throw ex; 
            }
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await userManager.Users.FirstOrDefaultAsync(u => u.UserName.ToLower() == dto.UserName);
            if (user is null)
                return Unauthorized("Invalid User");

             var result =await signInManager.CheckPasswordSignInAsync(user,dto.Password,false);

            if (!result.Succeeded)
                return Unauthorized("Password missmatch");

            return Ok(new NewUserDto
            {
                UserName = dto.UserName,
                Email = user.Email,
                Token = tokenService.CreateToken(user)
            });
        }
    }
}
