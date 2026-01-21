using Feane.Models;
using Feane.ViewModels.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Feane.Controllers;

public class AccountController : Controller
{
    private UserManager<AppUser> _userManager;
    private SignInManager<AppUser> _signInManager;
    private RoleManager<IdentityRole> _roleManager;

    public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
    }

    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterVM vm) 
    {
        if(!ModelState.IsValid)
            return View(vm);

        AppUser user = new()
        {
            FullName =  vm.FullName,
            Email = vm.Email,
            UserName = vm.Username
        };
        
        var result = await  _userManager.CreateAsync(user, vm.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(vm);
        }

        await _userManager.AddToRoleAsync(user, "User");
        await _signInManager.SignInAsync(user, false);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginVM vm)
    {
        if(!ModelState.IsValid)
            return View(vm);
        
        var user = await _userManager.FindByEmailAsync(vm.Email);
        if (user == null)
        {
            ModelState.AddModelError("", "Email or password is incorrect.");
            return View(vm);
        }
        var result = await _signInManager.PasswordSignInAsync(user, vm.Password, false, true);
        if (!result.Succeeded)
        {
            ModelState.AddModelError("", "Email or password is incorrect.");
            return View(vm);
        }
        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    // public async Task<IActionResult> CreateRoles()
    // {
    //     await _roleManager.CreateAsync(new IdentityRole()
    //     {
    //         Name =  "Admin"
    //     });
    //     await _roleManager.CreateAsync(new IdentityRole()
    //     {
    //         Name =  "User"
    //     });
    //     return Ok("Role created");
    // }
}