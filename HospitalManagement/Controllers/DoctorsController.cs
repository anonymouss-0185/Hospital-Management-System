using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using HospitalManagement.Data;
using HospitalManagement.Models;

namespace HospitalManagement.Controllers;

[Authorize]
public class DoctorsController : Controller
{
    private readonly ApplicationDbContext _context;

    public DoctorsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Doctors
    public async Task<IActionResult> Index(string sortBy = "Name", string sortOrder = "asc")
    {
        var doctors = _context.Doctors.AsQueryable();

        if (string.IsNullOrEmpty(sortBy))
        {
            sortBy = "Name";
            sortOrder = "asc";
        }

        if (sortOrder == "reset")
        {
            doctors = doctors.OrderBy(d => d.Id);
        }
        else
        {
            switch (sortBy)
            {
                case "Name":
                    doctors = sortOrder == "asc" ? doctors.OrderBy(d => d.Name) : doctors.OrderByDescending(d => d.Name);
                    break;
                case "DateOfBirth":
                    doctors = sortOrder == "asc" ? doctors.OrderBy(d => d.DateOfBirth) : doctors.OrderByDescending(d => d.DateOfBirth);
                    break;
                case "Specialization":
                    doctors = sortOrder == "asc" ? doctors.OrderBy(d => d.Specialization) : doctors.OrderByDescending(d => d.Specialization);
                    break;
                case "Gender":
                    doctors = sortOrder == "asc" ? doctors.OrderBy(d => d.Gender) : doctors.OrderByDescending(d => d.Gender);
                    break;
                case "Email":
                    doctors = sortOrder == "asc" ? doctors.OrderBy(d => d.Email) : doctors.OrderByDescending(d => d.Email);
                    break;
                case "Phone":
                    doctors = sortOrder == "asc" ? doctors.OrderBy(d => d.Phone) : doctors.OrderByDescending(d => d.Phone);
                    break;
                case "IsActive":
                    doctors = sortOrder == "asc" ? doctors.OrderBy(d => d.IsActive) : doctors.OrderByDescending(d => d.IsActive);
                    break;
                default:
                    doctors = doctors.OrderBy(d => d.Name);
                    break;
            }
        }

        ViewBag.SortBy = sortBy;
        ViewBag.SortOrder = sortOrder;
        return View(await doctors.ToListAsync());
    }

    // GET: Doctors/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(m => m.Id == id);
        if (doctor == null)
        {
            return NotFound();
        }

        return View(doctor);
    }

    // GET: Doctors/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Doctors/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,DateOfBirth,Specialization,Gender,Phone,PhoneExtension,Email,Address,IsActive")] Doctor doctor)
    {
        if (ModelState.IsValid)
        {
            _context.Add(doctor);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(doctor);
    }

    // GET: Doctors/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var doctor = await _context.Doctors.FindAsync(id);
        if (doctor == null)
        {
            return NotFound();
        }
        return View(doctor);
    }

    // POST: Doctors/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,DateOfBirth,Specialization,Gender,Phone,PhoneExtension,Email,Address,IsActive")] Doctor doctor)
    {
        if (id != doctor.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(doctor);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DoctorExists(doctor.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(doctor);
    }

    // GET: Doctors/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(m => m.Id == id);
        if (doctor == null)
        {
            return NotFound();
        }

        return View(doctor);
    }

    // POST: Doctors/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var doctor = await _context.Doctors.FindAsync(id);
        if (doctor != null)
        {
            _context.Doctors.Remove(doctor);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DoctorExists(int id)
    {
        return _context.Doctors.Any(e => e.Id == id);
    }
}
