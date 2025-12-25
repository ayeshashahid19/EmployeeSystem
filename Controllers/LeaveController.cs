using finalllleave.Data;
using finalllleave.Data;
using finalllleave.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

public class LeaveController : Controller
{
    private readonly ApplicationDbContext _context;

    public LeaveController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize(Roles = "Employee")]
    public IActionResult Apply()
    {
        return View();
    }

    [HttpPost]
    [Authorize(Roles = "Employee")]
    public IActionResult Apply(LeaveModel leave)
    {
        leave.Status = "Pending";
        leave.CreatedDate = DateTime.Now;
        _context.Leaves.Add(leave);
        _context.SaveChanges();
        return RedirectToAction("MyLeaves");
    }

    [Authorize(Roles = "Admin")]
    public IActionResult AllLeaves()
    {
        return View(_context.Leaves.ToList());
    }
}


