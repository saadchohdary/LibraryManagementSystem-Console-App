using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem
{
    public class Books
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Id { get; set; }
        public int Copies { get; set; }

        public int YearPublished { get; set; }
    }
}
