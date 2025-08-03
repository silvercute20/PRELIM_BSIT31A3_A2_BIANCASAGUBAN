using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using activity.Models;

namespace activity.Controllers
{
    public class LibraryController : Controller
    {
        public IActionResult Index()
        {
            var lib = new Library();

            lib.Books = new List<BorrowedBook>();

            lib.Books.Add(new BorrowedBook()
            {
                Title = "Twilight Saga",
                Author = new Author { Name = "Stephenie Meyer" },
                TypeofGenre = Genre.Romance,
                Published = new DateTime(2005, 11, 27),
                Received = new DateTime(2025, 10, 20)
            });

            lib.Books.Add(new BorrowedBook()
            {
                Title = "Diary of a Wimpy Kid",
                Author = new Author { Name = "Jeff Kinney" },
                TypeofGenre = Genre.Comedy,
                Published = new DateTime(2025, 12, 23),
                Received = new DateTime(2025, 12, 23)
            });

            lib.Books.Add(new BorrowedBook()
            {
                Title = "Dune",
                Author = new Author { Name = "Frank Herbert" },
                TypeofGenre = Genre.SciFi,
                Published = new DateTime(2025, 12, 23),
                Received = new DateTime(2025, 12, 23)
            });

            lib.Books.Add(new BorrowedBook()
            {
                Title = "1984",
                Author = new Author { Name = "George Orwell" },
                TypeofGenre = Genre.Dystopian,
                Published = new DateTime(1949, 6, 8),
                Received = new DateTime(2025, 6, 15)
            });

            lib.Books.Add(new BorrowedBook()
            {
                Title = "Pride and Prejudice",
                Author = new Author { Name = "Jane Austen" },
                TypeofGenre = Genre.Romance,
                Published = new DateTime(1813, 1, 28),
                Received = new DateTime(2025, 5, 20)
            });

            lib.Books.Add(new BorrowedBook()
            {
                Title = "The Hobbit",
                Author = new Author { Name = "J.R.R. Tolkien" },
                TypeofGenre = Genre.Fantasy,
                Published = new DateTime(1937, 9, 21),
                Received = new DateTime(2025, 7, 1)
            });

            lib.Books.Add(new BorrowedBook()
            {
                Title = "To Kill a Mockingbird",
                Author = new Author { Name = "Harper Lee" },
                TypeofGenre = Genre.Drama,
                Published = new DateTime(1960, 7, 11),
                Received = new DateTime(2025, 4, 10)
            });

            lib.Books.Add(new BorrowedBook()
            {
                Title = "Frankenstein",
                Author = new Author { Name = "Mary Shelley" },
                TypeofGenre = Genre.Horror,
                Published = new DateTime(1818, 1, 1),
                Received = new DateTime(2025, 1, 25)
            });

            lib.Books.Add(new BorrowedBook()
            {
                Title = "The Great Gatsby",
                Author = new Author { Name = "F. Scott Fitzgerald" },
                TypeofGenre = Genre.Classic,
                Published = new DateTime(1925, 4, 10),
                Received = new DateTime(2025, 6, 5)
            });

            lib.Books.Add(new BorrowedBook()
            {
                Title = "The Catcher in the Rye",
                Author = new Author { Name = "J.D. Salinger" },
                TypeofGenre = Genre.YoungAdult,
                Published = new DateTime(1951, 7, 16),
                Received = new DateTime(2025, 3, 18)
            });

            // Borrowers list
            List<User> users = new List<User>
            {
                new User
                {
                    NameofUser = "Bianca",
                    Books = new List<BorrowedBook>
                    {
                        lib.Books[0], 
                        lib.Books[4]  
                    }
                },
                new User
                {
                    NameofUser = "Karol",
                    Books = new List<BorrowedBook>
                    {
                        lib.Books[1], 
                        lib.Books[7]  
                    }
                },
                new User
                {
                    NameofUser = "Marlon",
                    Books = new List<BorrowedBook>
                    {
                        lib.Books[2], 
                        lib.Books[5] 
                    }
                }
            };
            var archive = new Archive
            {
                Library = lib,
                Users = users
            };
            return View(archive);
        }
    }
}
