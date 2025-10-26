using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Practic11_3
{
    internal class Book
    {
        private string title;
        private bool isLong;
        public string Title{
            get { return title; } 
            set {
                if (!String.IsNullOrEmpty(value))
                {
                    title = value;
                }
                else {
                    Console.WriteLine("Название не может быть пустым");
                }
            }
        }

        public int Page { 
            get; set; 
        }

        public Book(string title, int page) { 
            Title = title;
            Page = page;
            IsLong = false;
        }
        public bool IsLong
        {
            get => isLong;
            private set {
                isLong = Page >= 300;
            }
        }

        public void Info() {
            Console.WriteLine($"Книга: {Title}, страниц: {Page}, длинная: {IsLong}.");
        }

    }
}
