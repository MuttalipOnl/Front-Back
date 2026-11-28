using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_store.Controllers;


[Authorize(Roles = "Admin")] // Login olmadan herhangi bir Actioana gidemez
public class AdminController : Controller
{
    public ActionResult Index()
    {
        return View();
    }
}