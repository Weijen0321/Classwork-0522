
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApplyingTriggers.Models;

public class FeeTransactionsController : Controller
{
    private readonly AppDbContext _context;

    public FeeTransactionsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: FEETRANSACTIONS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.FeeTransactions.ToListAsync());
    }

    // GET: FEETRANSACTIONS/Details/5
    public async Task<IActionResult> Details(int? transactionid)
    {
        if (transactionid == null)
        {
            return NotFound();
        }

        var feetransaction = await _context.FeeTransactions
            .FirstOrDefaultAsync(m => m.TransactionId == transactionid);
        if (feetransaction == null)
        {
            return NotFound();
        }

        return View(feetransaction);
    }

    // GET: FEETRANSACTIONS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: FEETRANSACTIONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("TransactionId,StudentId,TransactionDate,PaymentMode,PaymentAmount,Student")] FeeTransaction feetransaction)
    {
        if (ModelState.IsValid)
        {
            _context.Add(feetransaction);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(feetransaction);
    }

    // GET: FEETRANSACTIONS/Edit/5
    public async Task<IActionResult> Edit(int? transactionid)
    {
        if (transactionid == null)
        {
            return NotFound();
        }

        var feetransaction = await _context.FeeTransactions.FindAsync(transactionid);
        if (feetransaction == null)
        {
            return NotFound();
        }
        return View(feetransaction);
    }

    // POST: FEETRANSACTIONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? transactionid, [Bind("TransactionId,StudentId,TransactionDate,PaymentMode,PaymentAmount,Student")] FeeTransaction feetransaction)
    {
        if (transactionid != feetransaction.TransactionId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(feetransaction);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FeeTransactionExists(feetransaction.TransactionId))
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
        return View(feetransaction);
    }

    // GET: FEETRANSACTIONS/Delete/5
    public async Task<IActionResult> Delete(int? transactionid)
    {
        if (transactionid == null)
        {
            return NotFound();
        }

        var feetransaction = await _context.FeeTransactions
            .FirstOrDefaultAsync(m => m.TransactionId == transactionid);
        if (feetransaction == null)
        {
            return NotFound();
        }

        return View(feetransaction);
    }

    // POST: FEETRANSACTIONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? transactionid)
    {
        var feetransaction = await _context.FeeTransactions.FindAsync(transactionid);
        if (feetransaction != null)
        {
            _context.FeeTransactions.Remove(feetransaction);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool FeeTransactionExists(int? transactionid)
    {
        return _context.FeeTransactions.Any(e => e.TransactionId == transactionid);
    }
}
