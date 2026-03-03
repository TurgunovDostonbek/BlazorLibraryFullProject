using BlazorLibraryApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace BlazorLibraryApp.Services
{
    public class BookService
    {
        private List<Book> books = new();
        private int nextId = 1;
        private int borrowedCount = 0;
        private const int borrowLimit = 3;

        public List<Book> GetAll() => books;

        public void Add(Book book)
        {
            book.Id = nextId++;
            books.Add(book);
        }

        public Book? SearchByTitle(string title)
        {
            return books.FirstOrDefault(b =>
                b.Title.ToLower() == title.ToLower());
        }

        public string BorrowBook(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);

            if (book == null)
                return "Kitob topilmadi.";

            if (borrowedCount >= borrowLimit)
                return "Siz 3 tadan ortiq kitob ola olmaysiz.";

            if (book.IsCheckedOut)
                return "Kitob allaqachon qarzga olingan.";

            book.IsCheckedOut = true;
            borrowedCount++;
            return "Kitob muvaffaqiyatli qarzga olindi.";
        }

        public string ReturnBook(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);

            if (book == null)
                return "Kitob topilmadi.";

            if (!book.IsCheckedOut)
                return "Kitob qarzga olinmagan.";

            book.IsCheckedOut = false;
            borrowedCount--;
            return "Kitob qaytarildi.";
        }

        public int GetBorrowedCount() => borrowedCount;
    }
}
