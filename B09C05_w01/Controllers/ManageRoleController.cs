using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SQLitePCL;
using System.Threading.Tasks;

namespace B09C05_w01.Controllers
{
    public class ManageRoleController : Controller
    {
        RoleManager<IdentityRole> _roleManager;
        public ManageRoleController(RoleManager<IdentityRole> roleManager)
        {
            this._roleManager = roleManager;
        }
        public IActionResult Index()
        {
            var model = _roleManager.Roles.OrderBy(n=>n.Name);
            return View(model);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(string roleName)
        {
         var result= await  _roleManager.CreateAsync(new IdentityRole { 
                Name=roleName
            });
            if(result.Succeeded)
            {
                return RedirectToAction("Index");
            }
            if(result.Errors.Count()>0)
            {
                string msg = "";
                foreach(var item in result.Errors)
                {
                    msg += $"   {item.Code}-{item.Description}";
                }
                //ModelState.AddModelError("", msg);
                ViewBag.msg = msg;
            }
            return View();
        }
    }
}
