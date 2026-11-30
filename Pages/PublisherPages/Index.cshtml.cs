using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Voicu_Otilia_Lab2.Models;
using Voicu_Otilia_Lab2.Models.ViewModels;

namespace Voicu_Otilia_Lab2.Pages.PublisherPages;

public class IndexModel : PageModel
{
    private readonly Voicu_Otilia_Lab2Context _context;

    public IndexModel(Voicu_Otilia_Lab2Context context)
    {
        _context = context;
    }

    public PublisherIndexData PublisherData { get; set; } = new PublisherIndexData();

    public int PublisherID { get; set; }

    public int BookID { get; set; }

    public async Task OnGetAsync(int? id, int? bookID)
    {
        PublisherData = new PublisherIndexData();

        PublisherData.Publishers = await _context.Publisher
            .Include(i => i.Books)
            .ThenInclude(b => b.Author)
            .OrderBy(i => i.PublisherName)
            .ToListAsync();

        if (id != null)
        {
            PublisherID = id.Value;

            PublisherData.Books = await _context.Book
                .Include(b => b.Author)
                .Where(b => b.PublisherID == id.Value)
                .OrderBy(b => b.Title)
                .ToListAsync();
        }
    }
}
