using ExpenseTracker.Data;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ExpenseTracker.Controllers
{
    [Authorize]
    public class ExpenseController : Controller
    {
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        //public ExpenseController(AppDbContext context)
        //{
        //    _context = context;
        //}

        //public IActionResult Index()
        //{
        //    var expenses = _context.Expenses.ToList();
        //    return View(expenses);
        //}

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

            expense.UserId = UserId;         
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

            if (!_context.Expenses.Any(e => e.Id == expense.Id && e.UserId == UserId))
            {
                return NotFound();   // ha kharch tuza nahi
            }

            expense.UserId = UserId;          // hi line rahili hoti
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



        public ExpenseController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public IActionResult Index(string? search, string? category)
        {
            //var expenses = _context.Expenses.ToList();
            var expenses = _context.Expenses.Where(e => e.UserId == UserId).ToList();
            var today = DateTime.Today;

            decimal monthTotal = expenses
                .Where(e => e.Date.Month == today.Month && e.Date.Year == today.Year)
                .Sum(e => e.Amount);

            ViewBag.MonthTotal = monthTotal;
            ViewBag.Budget = _config.GetValue<decimal>("MonthlyBudget");

            var filtered = expenses.AsEnumerable();

            if (!string.IsNullOrEmpty(search))
            {
                filtered = filtered.Where(e => e.Title.Contains(search, StringComparison.OrdinalIgnoreCase));
            }   // search cha if ithe sampla

            if (!string.IsNullOrEmpty(category))
            {
                filtered = filtered.Where(e => e.Category == category);
            }

            return View(filtered.ToList());
            //return View(expenses);
        }
    }
}
