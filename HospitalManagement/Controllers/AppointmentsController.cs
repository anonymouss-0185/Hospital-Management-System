using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using HospitalManagement.Data;
using HospitalManagement.Models;

namespace HospitalManagement.Controllers;

[Authorize]
public class AppointmentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AppointmentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Appointments
    public async Task<IActionResult> Index(string sortBy = "AppointmentDate", string sortOrder = "asc")
    {
        var appointments = _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .AsQueryable();

        if (string.IsNullOrEmpty(sortBy))
        {
            sortBy = "AppointmentDate";
            sortOrder = "asc";
        }

        if (sortOrder == "reset")
        {
            appointments = appointments.OrderBy(a => a.Id);
        }
        else
        {
            switch (sortBy)
            {
                case "Patient":
                    appointments = sortOrder == "asc" ? appointments.OrderBy(a => a.Patient.Name) : appointments.OrderByDescending(a => a.Patient.Name);
                    break;
                case "Doctor":
                    appointments = sortOrder == "asc" ? appointments.OrderBy(a => a.Doctor.Name) : appointments.OrderByDescending(a => a.Doctor.Name);
                    break;
                case "AppointmentDate":
                    appointments = sortOrder == "asc" ? appointments.OrderBy(a => a.AppointmentDate) : appointments.OrderByDescending(a => a.AppointmentDate);
                    break;
                case "Status":
                    appointments = sortOrder == "asc" ? appointments.OrderBy(a => a.Status) : appointments.OrderByDescending(a => a.Status);
                    break;
                case "Notes":
                    appointments = sortOrder == "asc" ? appointments.OrderBy(a => a.Notes) : appointments.OrderByDescending(a => a.Notes);
                    break;
                default:
                    appointments = appointments.OrderBy(a => a.AppointmentDate);
                    break;
            }
        }

        ViewBag.SortBy = sortBy;
        ViewBag.SortOrder = sortOrder;
        return View(await appointments.ToListAsync());
    }

    // GET: Appointments/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var appointment = await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (appointment == null)
        {
            return NotFound();
        }

        return View(appointment);
    }

    // GET: Appointments/Create
    public IActionResult Create()
    {
        ViewData["PatientId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Patients, "Id", "Name");
        ViewData["DoctorId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Doctors, "Id", "Name");
        return View();
    }

    // POST: Appointments/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,PatientId,DoctorId,AppointmentDate,Status,Notes,IsCompleted")] Appointment appointment)
    {
        if (appointment.AppointmentDate.HasValue && appointment.AppointmentDate <= DateTime.Now)
        {
            ModelState.AddModelError("AppointmentDate", "The appointment date must be in the future.");
        }

        if (ModelState.IsValid)
        {
            _context.Add(appointment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["PatientId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Patients, "Id", "Name", appointment.PatientId);
        ViewData["DoctorId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Doctors, "Id", "Name", appointment.DoctorId);
        return View(appointment);
    }

    // GET: Appointments/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment == null)
        {
            return NotFound();
        }
        ViewData["PatientId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Patients, "Id", "Name", appointment.PatientId);
        ViewData["DoctorId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Doctors, "Id", "Name", appointment.DoctorId);
        return View(appointment);
    }

    // POST: Appointments/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,PatientId,DoctorId,AppointmentDate,Status,Notes,IsCompleted")] Appointment appointment)
    {
        if (id != appointment.Id)
        {
            return NotFound();
        }

        if (appointment.AppointmentDate.HasValue && appointment.AppointmentDate <= DateTime.Now)
        {
            ModelState.AddModelError("AppointmentDate", "The appointment date must be in the future.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(appointment);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AppointmentExists(appointment.Id))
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
        ViewData["PatientId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Patients, "Id", "Name", appointment.PatientId);
        ViewData["DoctorId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Doctors, "Id", "Name", appointment.DoctorId);
        return View(appointment);
    }

    // GET: Appointments/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var appointment = await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (appointment == null)
        {
            return NotFound();
        }

        return View(appointment);
    }

    // POST: Appointments/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment != null)
        {
            _context.Appointments.Remove(appointment);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AppointmentExists(int id)
    {
        return _context.Appointments.Any(e => e.Id == id);
    }
}
