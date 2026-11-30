namespace Voicu_Otilia_Lab2.Models.ViewModels
{
    public class PublisherIndexData
    {
        public List<Publisher> Publishers { get; set; } = new List<Publisher>();
        public IEnumerable<Book> Books { get; set; } = new List<Book>();
    }
}
