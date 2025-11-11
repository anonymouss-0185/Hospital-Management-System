using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using HospitalManagement.Data;
using HospitalManagement.Models;

namespace HospitalManagement.Controllers;

[Authorize]
public class PatientsController : Controller
{
    private readonly ApplicationDbContext _context;

    public PatientsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Patients
    public async Task<IActionResult> Index(string sortBy = "Name", string sortOrder = "asc")
    {
        var patients = _context.Patients.AsQueryable();

        if (string.IsNullOrEmpty(sortBy))
        {
            sortBy = "Name";
            sortOrder = "asc";
        }

        if (sortOrder == "reset")
        {
            patients = patients.OrderBy(p => p.Id);
        }
        else
        {
            switch (sortBy)
            {
                case "Name":
                    patients = sortOrder == "asc" ? patients.OrderBy(p => p.Name) : patients.OrderByDescending(p => p.Name);
                    break;
                case "Age":
                    patients = sortOrder == "asc" ? patients.OrderByDescending(p => p.DateOfBirth) : patients.OrderBy(p => p.DateOfBirth);
                    break;
                case "DateOfBirth":
                    patients = sortOrder == "asc" ? patients.OrderBy(p => p.DateOfBirth) : patients.OrderByDescending(p => p.DateOfBirth);
                    break;
                case "Gender":
                    patients = sortOrder == "asc" ? patients.OrderBy(p => p.Gender) : patients.OrderByDescending(p => p.Gender);
                    break;
                case "Email":
                    patients = sortOrder == "asc" ? patients.OrderBy(p => p.Email) : patients.OrderByDescending(p => p.Email);
                    break;
                case "Phone":
                    patients = sortOrder == "asc" ? patients.OrderBy(p => p.Phone) : patients.OrderByDescending(p => p.Phone);
                    break;
                case "Diagnosis":
                    patients = sortOrder == "asc" ? patients.OrderBy(p => p.Diagnosis) : patients.OrderByDescending(p => p.Diagnosis);
                    break;
                case "IsActive":
                    patients = sortOrder == "asc" ? patients.OrderBy(p => p.IsActive) : patients.OrderByDescending(p => p.IsActive);
                    break;
                default:
                    patients = patients.OrderBy(p => p.Name);
                    break;
            }
        }

        ViewBag.SortBy = sortBy;
        ViewBag.SortOrder = sortOrder;
        return View(await patients.ToListAsync());
    }

    // GET: Patients/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var patient = await _context.Patients
            .FirstOrDefaultAsync(m => m.Id == id);
        if (patient == null)
        {
            return NotFound();
        }

        return View(patient);
    }

    // GET: Patients/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Patients/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,DateOfBirth,Gender,Address,Phone,PhoneExtension,Email,AdmissionDate,Diagnosis,IsActive")] Patient patient)
    {
        if (patient.AdmissionDate > DateTime.Now)
        {
            ModelState.AddModelError("AdmissionDate", "The admission date cannot be set to a future date.");
        }

        // Handle custom gender input
        if (Request.Form["Gender"].ToString() == "Other" && !string.IsNullOrEmpty(Request.Form["OtherGender"]))
        {
            patient.Gender = Request.Form["OtherGender"];
        }

        if (ModelState.IsValid)
        {
            _context.Add(patient);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(patient);
    }

    // GET: Patients/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var patient = await _context.Patients.FindAsync(id);
        if (patient == null)
        {
            return NotFound();
        }
        return View(patient);
    }

    // POST: Patients/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,DateOfBirth,Gender,Address,Phone,PhoneExtension,Email,AdmissionDate,Diagnosis,IsActive")] Patient patient)
    {
        if (id != patient.Id)
        {
            return NotFound();
        }

        if (patient.AdmissionDate > DateTime.Now)
        {
            ModelState.AddModelError("AdmissionDate", "The admission date cannot be set to a future date.");
        }

        // Handle custom gender input
        if (Request.Form["Gender"].ToString() == "Other" && !string.IsNullOrEmpty(Request.Form["OtherGender"]))
        {
            patient.Gender = Request.Form["OtherGender"];
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(patient);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PatientExists(patient.Id))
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
        return View(patient);
    }

    // GET: Patients/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var patient = await _context.Patients
            .FirstOrDefaultAsync(m => m.Id == id);
        if (patient == null)
        {
            return NotFound();
        }

        return View(patient);
    }

    // POST: Patients/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var patient = await _context.Patients.FindAsync(id);
        if (patient != null)
        {
            _context.Patients.Remove(patient);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool PatientExists(int id)
    {
        return _context.Patients.Any(e => e.Id == id);
    }
}
