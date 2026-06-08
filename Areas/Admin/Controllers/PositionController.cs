using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication10.Areas.Admin.ViewModels;
using WebApplication10.DAL;
using WebApplication10.Models;

namespace WebApplication10.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PositionController : Controller
    {
        private readonly AppDbContext _db;
        public PositionController(AppDbContext db)
        { _db = db; }
        public async Task<IActionResult> Index()
        {
            List<Position> positions = await _db.Positions
                .ToListAsync();
     

            return View(positions);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreatePositionVM positionVM)
        {
            Position position = new Position()
            {
                Name = positionVM.Name
            };

            await _db.Positions.AddAsync(position);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));


        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {

            if (id is null) return NotFound();
            Position? position = await _db.Positions
                .FindAsync(id);
            position.IsDeleted = true;
            await _db.SaveChangesAsync();
            if (position is null) return NotFound();
            return RedirectToAction(nameof(Index));



        }

        
        public async Task<IActionResult> Restore(int? id)
        {

            if (id is null) return NotFound();
            Position? position = await _db.Positions
                .FindAsync(id);
            position.IsDeleted = false;
            if (position is null) return NotFound();
            return RedirectToAction(nameof(Index));


        }



        public async Task<IActionResult> Update(int? id)
        {
            if (id is null) return NotFound();
            Position? position = await _db.Positions.FindAsync(id);
            //if (position is null) return NotFound();
            UpdatePositionVM positionVM = new UpdatePositionVM()
            {
                Name = position.Name,
                Id = position.Id
            };
             
            return View (positionVM);




        }

        public async Task<IActionResult> Update(UpdatePositionVM positionVM)
        {
            if (!ModelState.IsValid) return View(positionVM);

            Position? oldposition = await _db.Positions.FindAsync(positionVM.Id);
            {
                oldposition.Name = positionVM.Name;
            };
                





                await _db.SaveChangesAsync();
            if (oldposition is null) return NotFound();
            return RedirectToAction(nameof(Index));

        }

    }
}