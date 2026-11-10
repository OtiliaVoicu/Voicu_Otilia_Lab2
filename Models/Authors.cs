namespace Voicu_Otilia_Lab2.Models
{
    public class Authors
    {
        public int iD { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public ICollection<Book>? Books { get; set; }
    }
}
