using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Voicu_Otilia_Lab2.Models;

namespace Voicu_Otilia_Lab2.Pages.BookPages
{
    public class EditModel : BookCategoriesPageModel
    {
        private readonly Voicu_Otilia_Lab2Context _context;

        public EditModel(Voicu_Otilia_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Book = await _context.Book
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories)
                .ThenInclude(b => b.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Book == null)
            {
                return NotFound();
            }

            PopulateAssignedCategoryData(_context, Book);
            if (AssignedCategoryDataList == null)
            {
                throw new Exception("AssignedCategoryDataList este NULL!");
            }

            if (AssignedCategoryDataList.Count == 0)
            {
                Console.WriteLine("Nu există categorii în listă!");
            }

            var authorList = _context.Authors.Select(x => new
            {
                ID = x.iD,
                FullName = x.LastName + " " + x.FirstName
            });

            ViewData["AuthorID"] = new SelectList(
                authorList, "ID", "FullName");

            ViewData["PublisherID"] = new SelectList(
                _context.Set<Publisher>(), "ID", "PublisherName");

            return Page();
        }

        public async Task<IActionResult> OnGetAuthors(int publisherId)
        {
            var authors = await _context.Authors
                .Where(a => a.Books.Any(b => b.PublisherID == publisherId))
                .Select(a => new
                {
                    a.iD,
                    FullName = a.FirstName + " " + a.LastName
                })
                .ToListAsync();

            return new JsonResult(authors);
        }

        public async Task<IActionResult> OnPostAsync(
     int? id, string[] selectedCategories)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookToUpdate = await _context.Book
                .Include(i => i.Publisher)
                .Include(i => i.BookCategories)
                .ThenInclude(i => i.Category)
                .FirstOrDefaultAsync(s => s.ID == id);

            if (bookToUpdate == null)
            {
                return NotFound();
            }

            if (await TryUpdateModelAsync<Book>(
                bookToUpdate,
                "Book",
                i => i.Title,
                i => i.AuthorID,
                i => i.Price,
                i => i.PublishingDate,
                i => i.PublisherID))
            {
                UpdateBookCategories(
                    _context, selectedCategories, bookToUpdate);

                await _context.SaveChangesAsync();

                return RedirectToPage("./Index");
            }

            UpdateBookCategories(
                _context, selectedCategories, bookToUpdate);

            PopulateAssignedCategoryData(_context, bookToUpdate);

            var authorList = _context.Authors.Select(x => new
            {
                x.iD,
                FullName = x.LastName + " " + x.FirstName
            });

            ViewData["AuthorID"] = new SelectList(
                authorList, "iD", "FullName", bookToUpdate.AuthorID);

            ViewData["PublisherID"] = new SelectList(
                _context.Set<Publisher>(),
                "ID", "PublisherName", bookToUpdate.PublisherID);

            return Page();
        }
    }
}
