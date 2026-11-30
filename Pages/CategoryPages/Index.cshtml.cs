using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Voicu_Otilia_Lab2.Models;

namespace Voicu_Otilia_Lab2.Pages.CategoryPages;

public class IndexModel : PageModel
{
    private readonly Voicu_Otilia_Lab2Context _context;

    public IndexModel(Voicu_Otilia_Lab2Context context)
    {
        _context = context;
    }

    public IList<Category> Categories { get; set; } = new List<Category>();

    public Category? SelectedCategory { get; set; }

    public int CategoryID { get; set; }

    public async Task OnGetAsync(int? id)
    {
        Categories = await _context.Category
             .Include(c => c.BookCategories)
                 .ThenInclude(bc => bc.Book)
                     .ThenInclude(b => b.Author)
             .OrderBy(c => c.CategoryName)
             .ToListAsync();

        if (id != null)
        {
            CategoryID = id.Value;

            SelectedCategory = Categories
                .FirstOrDefault(c => c.ID == id.Value);
        }
    }
   }
