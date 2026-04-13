using System;
using System.Collections.Generic;
using System.Text;

namespace BupaBooks.Application.ViewModels
{
    public class BookOwnerVM
    {
        public string Name { get; set; }

        public List<BookVM> Books { get; set; }
    }

    public class BookVM
    {
        public string Name { get; set; }
        public string Type { get; set; }
        //TODO: ad other items as needed
    }
}
