using Microsoft.AspNetCore.Mvc;
using FreeApi.Services;
using FreeApi.Models;
using FreeApi.Dtos;

namespace FreeApi.Controllers;

[ApiController]
[Route("/api")]
public class UserController : ControllerBase
{
   private readonly UserService _userservice;

   public UserController(UserService userService)
   {
      _userservice = userService;
   }
   
   [HttpPost("create-user")]
   public IActionResult CreateUser(createuserdto userdto)
   {
      return Ok(_userservice.createUser(userdto));
   }

   [HttpGet("all-users")]
   public IActionResult GetAllUsers()
   {
      return Ok(_userservice.GetUsers());
   }

}