using activity.Controllers;

namespace activity.Models
{
    public class Book
    {
        public string Title { get; set; }
        public Author Author { get; set; }
        public Genre TypeofGenre { get; set; }

    }

    public class BorrowedBook : Book
    {
        public DateTime? Published { get; set; }
        public DateTime? Received { get; set; }
    }
    public class Library
    {
        public List<BorrowedBook> Books { get; set; } = new List<BorrowedBook>();
    }

    public class Archive
    {
        public Library Library { get; set; } = new Library() { Books = new List<BorrowedBook>() };
        public List<User> Users { get; set; } = new List<User>();
    }


}
