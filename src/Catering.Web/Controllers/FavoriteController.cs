using System.Security.Claims;
using Catering.Web.Data;
using Catering.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Catering.Web.Controllers
{
    [Authorize(Roles="User")]
    public class FavoriteController : Controller
    {
        private readonly AppDbContext _context;

        public FavoriteController(
            AppDbContext context)
        {
            _context=context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleMenu(int menuItemId)
        {
            int userId=
            int.Parse(
            User.FindFirstValue(
            ClaimTypes.NameIdentifier)!);

            var favorite=
            _context.FavoriteMenus
            .FirstOrDefault(x=>
            x.UserId==userId
            &&
            x.MenuItemId==menuItemId);

            if(favorite==null)
            {
                _context.FavoriteMenus
                .Add(
                new FavoriteMenu
                {
                    UserId=userId,
                    MenuItemId=menuItemId
                });
            }
            else
            {
                _context
                .FavoriteMenus
                .Remove(favorite);
            }

            _context.SaveChanges();

            return Redirect(
            Request.Headers["Referer"]
            .ToString());
        }
    }
}