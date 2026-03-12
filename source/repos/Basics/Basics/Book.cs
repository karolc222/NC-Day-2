using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Basics
{
    internal class Book
    {
        public string Title { get; }
        public int Pages   { get; }
        public int CurrentPage { get; private set; } = 1;


        public Book(string Title, int Pages)
        {
            this.Title = Title;
            this.Pages = Pages;
        }

        public int TurnPage(int pagesToTurn)
        {
            int newPage = CurrentPage + pagesToTurn;
            if (newPage >= 1 && newPage <= Pages)
            {
              CurrentPage = newPage;
            } else
            {
                Console.WriteLine("Page error");
                Console.WriteLine("Current page");

            }

            return CurrentPage;

        }
    }










}
