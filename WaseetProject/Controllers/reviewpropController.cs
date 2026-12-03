using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.DAL.Repository.Classes;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.PL.Controllers
{
    public class reviewpropController : Controller
    {
        private readonly PropertyRepository properties;
        private readonly WaseetDbContext dbContext;
        public reviewpropController(WaseetDbContext _dbContext)
        {
            dbContext = _dbContext;
            properties = new PropertyRepository(dbContext);
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult>propview()
        {
            var properties = await dbContext.Properties
       .Include(p => p.User)
       .Include(p => p.PropertyType)
       .Include(p => p.Area)
       .Where(p => p.Status != PropertyStatus.Available)
       .OrderByDescending(p => p.CreatedAt)
       .ToListAsync();

            return View(properties);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, PropertyStatus status)
        {
            var property = await dbContext.Properties.FindAsync(id);
            if (property == null)
                return NotFound();

            property.Status = status;
            property.UpdatedAt = DateTime.Now;
            await dbContext.SaveChangesAsync();

            return Ok(new { success = true });
        }

        public async Task<IActionResult> approveorder(int id)
        {
           var result =  await dbContext.Properties.FirstOrDefaultAsync( p => p.Id==id);
            if(result==null)
            {

                return RedirectToAction("propview");
            }
            else
            {
                result.Status = PropertyStatus.Available;
                dbContext.SaveChanges();
                return RedirectToAction("propview");
            }
            
           
        }



    }
}
