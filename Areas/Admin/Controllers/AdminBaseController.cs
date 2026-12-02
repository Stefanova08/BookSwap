using BookSwap.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookSwap.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = RoleSeeder.AdminRole)]
    public abstract class AdminBaseController : Controller
    {
    }
}