using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using WebApiF.DTOs;
using WebApiF.Services;

namespace WebApiF.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        //pour générer le token
        private readonly JwtService _jwtService;
        //pour vérifier l’utilisateur dans la base
        private readonly UserService _userService;
      //Injection des services par constructeur
      public AuthController(JwtService jwtService, UserService userService) 
        {
            _jwtService = jwtService; 
            _userService = userService;
        }
        /**************************Inscription********************************/
        [HttpPost("Inscription")]
        public async Task<IActionResult> Inscription([FromBody] UserCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var newUser = await _userService.CreateUser(dto.Username, dto.Password, dto.Role);

                return StatusCode(201, new
                {
                    message = "Utilisateur créé avec succès",
                   // userId = newUser.Id,
                    username = newUser.Username,
                      role=newUser.Role
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /**************************Login********************************/
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto user)
        {
            var userDb = await _userService.ValidateUser(user.Username, user.Password);

            if (userDb == null)
                return Unauthorized();

            var token = _jwtService.GenerateToken(userDb.Username);

            return Ok(new { token });
        }

    }
}
