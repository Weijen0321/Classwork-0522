
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApplyingTriggers.Models;

public class CourseDetailsController : Controller
{
    private readonly AppDbContext _context;

    public CourseDetailsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: COURSEDETAILSS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.CourseDetails.ToListAsync());
    }

    // GET: COURSEDETAILSS/Details/5
    public async Task<IActionResult> Details(string? coursecode)
    {
        if (coursecode == null)
        {
            return NotFound();
        }

        var coursedetails = await _context.CourseDetails
            .FirstOrDefaultAsync(m => m.CourseCode == coursecode);
        if (coursedetails == null)
        {
            return NotFound();
        }

        return View(coursedetails);
    }

    // GET: COURSEDETAILSS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: COURSEDETAILSS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CourseCode,CourseName,Price,DurationInWeeks,Students")] CourseDetails coursedetails)
    {
        if (ModelState.IsValid)
        {
            _context.Add(coursedetails);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(coursedetails);
    }

    // GET: COURSEDETAILSS/Edit/5
    public async Task<IActionResult> Edit(string? coursecode)
    {
        if (coursecode == null)
        {
            return NotFound();
        }

        var coursedetails = await _context.CourseDetails.FindAsync(coursecode);
        if (coursedetails == null)
        {
            return NotFound();
        }
        return View(coursedetails);
    }

    // POST: COURSEDETAILSS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string? coursecode, [Bind("CourseCode,CourseName,Price,DurationInWeeks,Students")] CourseDetails coursedetails)
    {
        if (coursecode != coursedetails.CourseCode)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(coursedetails);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CourseDetailsExists(coursedetails.CourseCode))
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
        return View(coursedetails);
    }

    // GET: COURSEDETAILSS/Delete/5
    public async Task<IActionResult> Delete(string? coursecode)
    {
        if (coursecode == null)
        {
            return NotFound();
        }

        var coursedetails = await _context.CourseDetails
            .FirstOrDefaultAsync(m => m.CourseCode == coursecode);
        if (coursedetails == null)
        {
            return NotFound();
        }

        return View(coursedetails);
    }

    // POST: COURSEDETAILSS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string? coursecode)
    {
        var coursedetails = await _context.CourseDetails.FindAsync(coursecode);
        if (coursedetails != null)
        {
            _context.CourseDetails.Remove(coursedetails);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CourseDetailsExists(string? coursecode)
    {
        return _context.CourseDetails.Any(e => e.CourseCode == coursecode);
    }
}
