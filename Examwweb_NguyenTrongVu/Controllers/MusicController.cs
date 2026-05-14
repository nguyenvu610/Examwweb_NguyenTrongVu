using Examwweb_NguyenTrongVu.Data;
using Examwweb_NguyenTrongVu.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Examwweb_NguyenTrongVu.Controllers
{
    public class MusicController : Controller
    {
        private readonly AppDbContext _context;

        public MusicController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Music
        public IActionResult Index()
        {
            var diaNhacs = _context.DiaNhacs.ToList();
            return View(diaNhacs);
        }

        // GET: Music/Add
        public IActionResult Add()
        {
            return View();
        }

        // POST: Music/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(DiaNhac diaNhac)
        {
            if (ModelState.IsValid)
            {
                _context.DiaNhacs.Add(diaNhac);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Thêm đĩa nhạc thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(diaNhac);
        }

        // GET: Music/Update/5
        public IActionResult Update(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var diaNhac = _context.DiaNhacs.FirstOrDefault(m => m.Id == id);
            if (diaNhac == null)
            {
                return NotFound();
            }

            return View(diaNhac);
        }

        // POST: Music/Update/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(int id, DiaNhac diaNhac)
        {
            if (id != diaNhac.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(diaNhac);
                    _context.SaveChanges();
                    TempData["SuccessMessage"] = "Cập nhật đĩa nhạc thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DiaNhacExists(diaNhac.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(diaNhac);
        }

        // GET: Music/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var diaNhac = _context.DiaNhacs.FirstOrDefault(m => m.Id == id);
            if (diaNhac == null)
            {
                return NotFound();
            }

            return View(diaNhac);
        }

        // POST: Music/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var diaNhac = _context.DiaNhacs.Find(id);
            if (diaNhac != null)
            {
                _context.DiaNhacs.Remove(diaNhac);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Xóa đĩa nhạc thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool DiaNhacExists(int id)
        {
            return _context.DiaNhacs.Any(e => e.Id == id);
        }
    }
}
