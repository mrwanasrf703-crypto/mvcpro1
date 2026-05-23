using Microsoft.AspNetCore.Mvc;
using WebApplication16.Models;

namespace WebApplication16.Controllers
{
    public class ShowController1 : Controller
    {
        private readonly playersContext _context;
        public ShowController1(playersContext playersContext)
        {
            _context = playersContext;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var play = _context.Players.ToList();
            return View("~/Views/showdata/Indexshow.cshtml", play);
        }

        [HttpPost]
        public IActionResult GetAction(string name)
        {
            var play = _context.Players.Where(x => x.FullName == name).ToList();
            return View("~/Views/showdata/Indexpost.cshtml", play);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var player = _context.Players.Find(id);
            return View("~/Views/showdata/Edit.cshtml", player);
        }

        [HttpPost]
        public IActionResult Edit(Player player)
        {
            if (ModelState.IsValid)
            {
                _context.Players.Update(player);
                _context.SaveChanges();
                return RedirectToAction("Get");
            }
            return View("~/Views/showdata/Edit.cshtml", player);
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var player = _context.Players.Find(id);
            if (player != null)
            {
                _context.Players.Remove(player);
                _context.SaveChanges();
                return RedirectToAction("Get");
            }
            return NotFound();
        }
    }
}

