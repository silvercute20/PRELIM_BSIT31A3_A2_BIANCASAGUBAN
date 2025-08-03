using activity.Models;

namespace activity.Controllers
{
    public class User
    {
        public string NameofUser { get; set; }
        public List<BorrowedBook> Books { get; set; } = [];
    }
}
