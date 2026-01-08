using GoogleAuthDemo.Data;
using GoogleAuthDemo.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;


namespace GoogleAuthDemo.Controllers;

public class AccountController : Controller
{    

    private readonly ILogger _logger;
    public AccountController(ILogger logger)
    {
        _logger = logger;
    }
    [HttpGet]
    public IActionResult Login()
    {   

        _logger.LogInformation("Login controller hits");
        _logger.LogWarning("this is warning ");

        return Challenge(
            new AuthenticationProperties { RedirectUri = "/" },
            GoogleDefaults.AuthenticationScheme
        );
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    } 

    
     public  IActionResult GenrateToken(User user)
    {
        return Ok("fOR NOW NO JWT");
    }
} 

