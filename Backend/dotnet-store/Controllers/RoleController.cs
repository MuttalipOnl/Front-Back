using System.Threading.Tasks;
using dotnet_store.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Storage;

namespace dotnet_store.Controllers;


[Authorize(Roles = "Admin")]
 // Login olmadan herhangi bir Actioana gidemez
public class RoleController : Controller
{
    private RoleManager<AppRole> _roleManager;
    private UserManager<AppUser> _userManager;
    public RoleController(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager)
    {
        _roleManager = roleManager;
        _userManager = userManager;
    }
    public ActionResult Index()
    {
        return View(_roleManager.Roles);
    }

    public ActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<ActionResult> Create(RoleCreateMdoel model)
    {
        if (ModelState.IsValid)
        {
            var role = new AppRole{Name = model.RoleAdi};
            var result = await _roleManager.CreateAsync(role);

            if (result.Succeeded)
            {
                return RedirectToAction("Index");
            }
            foreach(var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
        }
        return View();
    }

    public async Task<ActionResult> Edit(int id)
    {
        var entity = await _roleManager.FindByIdAsync(id.ToString());
        if(entity != null)
        {
            return View(new RoleEditMdoel { Id = entity.Id, RoleAdi = entity.Name! });
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<ActionResult> Edit(int id, RoleEditMdoel model)
    {
        if (ModelState.IsValid)
        {
            var entity = await _roleManager.FindByIdAsync(id.ToString());

            if (entity != null)
            {
                entity.Name = model.RoleAdi;

                var result = await _roleManager.UpdateAsync(entity);

                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
        }

        return View(model);
    }

    public async Task<ActionResult> Delete(int id)
    {
        if(id == null)
        {
            return RedirectToAction("Index");
        }
        var entity = await _roleManager.FindByIdAsync(id.ToString());

        if (entity != null)
        {
            ViewBag.Users = await _userManager.GetUsersInRoleAsync(entity.Name!);
           return View(entity);

            
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<ActionResult> DeleteConfirm(int id)
    {
        if(id == null)
        {
            return RedirectToAction("Index");
        }
        var entity = await _roleManager.FindByIdAsync(id.ToString());

        if (entity != null)
        {
            await _roleManager.DeleteAsync(entity);

            TempData["Mesaj"] = $"{entity.Name} Rolü silindi";
        }
        return RedirectToAction("Index");
    }
}