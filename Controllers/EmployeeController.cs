using EmployeeApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApp.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;
        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Create()//get
                                     // validation fail ஆகினால், ViewBag-ஐ மறுபடி assign செய்யவும்
        {
            ViewBag.Departments = _context.EmployeeDepartments.ToList() ??new List<EmployeeDepartment>();
            ViewBag.Countries = _context.Countries.ToList()??new List<Country>();
            ViewBag.States = _context.States.ToList()?? new List<State>();
            return View();
        }
        //[HttpPost]//post
        //public IActionResult Create(Employee employee)
        //{

        //    if (ModelState.IsValid)
        //    {
        //        _context.Employees.Add(employee);// 🔹 Name + மற்ற values
        //        _context.SaveChanges();  // 🔹 Database-ல save ஆகும்
        //        return RedirectToAction("Create"); // You can redirect to Index later
        //    }
        //    ViewBag.Departments = _context.EmployeeDepartments.ToList();
        //    ViewBag.Countries = _context.Countries.ToList();
        //    ViewBag.States = _context.States.ToList();
        //    return View(employee);
        //}


        [HttpPost]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Add(employee);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            // Repopulate dropdowns if validation fails
            ViewBag.Departments = _context.EmployeeDepartments.ToList();
            ViewBag.Countries = _context.Countries.ToList();
            ViewBag.States = _context.States.ToList();

            return View(employee);
        }
        // List Page (Second Page)<index>
        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees
                .Include(e => e.EmployeeDepartment)
                .Include(e => e.Country)
                .Include(e => e.State)
                .ToListAsync();
            return View(employees);
        }
        // Edit Page (Third Page)<get>
        //public IActionResult Edit(int id)
        //{
        //    var employee = _context.Employees.Find(id);
        //    if (employee == null) return NotFound();

        //    ViewBag.Departments = _context.EmployeeDepartments.ToList();
        //    ViewBag.Countries = _context.Countries.ToList();
        //    ViewBag.States = _context.States.ToList();

        //    return View(employee);
        //}
        // EDIT PAGE (GET)
        // -----------------------------
        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            // Populate dropdowns
            ViewBag.Departments = new SelectList(_context.EmployeeDepartments, "Id", "DepartmentName", employee.EmployeeDepartmentId);
            ViewBag.Countries = new SelectList(_context.Countries, "Id", "CountryName", employee.CountryId);
            ViewBag.States = new SelectList(_context.States, "Id", "StateName", employee.StateId);

            return View(employee);
        }



        [HttpPost]
        public async Task<IActionResult> Edit(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Update(employee);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(employee);
        }

        public IActionResult Delete(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null) return NotFound();

            _context.Employees.Remove(emp);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }




    }
}