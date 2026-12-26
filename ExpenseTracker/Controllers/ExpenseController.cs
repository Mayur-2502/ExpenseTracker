using ExpenseTracker.Data;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers
{
    public class ExpenseController : Controller
    {
        private readonly AppDbContext _context;

        public ExpenseController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var expenses = _context.Expenses.ToList();
            return View(expenses);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Expense expense)
        {
            if (!ModelState.IsValid)
            {
                return View(expense);
            }

            _context.Expenses.Add(expense);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var expense = _context.Expenses.Find(id);   // Id varun ek kharch shodh

            if (expense == null)
            {
                return NotFound();
            }

            return View(expense);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Expense expense)
        {
            if (!ModelState.IsValid)
            {
                return View(expense);
            }

            _context.Expenses.Update(expense);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var expense = _context.Expenses.Find(id);   // Id varun ek kharch shodh

            if (expense == null)
            {
                return NotFound();
            }

            return View(expense);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var expenses = _context.Expenses.Find(id);      

            if (expenses != null)                        
            {
                _context.Expenses.Remove(expenses);        
                _context.SaveChanges();             
            }

            return RedirectToAction("Index");
        }

        public IActionResult Report()
        {
            var data = _context.Expenses
                .GroupBy(e => new { e.Date.Year, e.Date.Month })   
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Total = g.Sum(b => b.Amount)
                })
                .OrderBy(x => x.Year).ThenBy(x => x.Month)
                .ToList();

            ViewBag.Labels = data.Select(x => $"{x.Month}/{x.Year}").ToList();
            ViewBag.Totals = data.Select(x => x.Total).ToList();

            return View();
        }
    }
}
