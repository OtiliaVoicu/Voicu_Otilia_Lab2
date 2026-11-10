using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Voicu_Otilia_Lab2.Models;

namespace Voicu_Otilia_Lab2.Pages.BookPages;

public class CreateModel : PageModel
{
    private readonly Voicu_Otilia_Lab2Context _context;

    public CreateModel(Voicu_Otilia_Lab2Context context)
    {
        _context = context;
    }

    private void PopulateDropDownLists()
    {
        ViewData["PublisherID"] = new SelectList(
            _context.Set<Publisher>(),
            "ID",
            "PublisherName"
        );

        ViewData["AuthorID"] = new SelectList(
            _context.Authors.Select(a => new
            {
                ID = a.iD,
                FullName = a.FirstName + " " + a.LastName
            }).ToList(),
            "ID",
            "FullName"
        );
    }

    [BindProperty]
    public Book Book { get; set; } = default!;

    public IActionResult OnGet()
    {
        PopulateDropDownLists();
        return Page();
    }

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            PopulateDropDownLists();
            return Page();
        }

        _context.Book.Add(Book);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
