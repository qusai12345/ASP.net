using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;

namespace ASPDOTNET.Pages
{
    public class AboutModel : PageModel
    {
        private List<Book> books;
        public string Title;

        public readonly IConfiguration configuration,co2;

		public AboutModel(IConfiguration configuration,IConfiguration co2)
        {
            books = new List<Book>
            {
                new Book{Id=1,Title="C#",Auther="Qusai",price=20},
				new Book{Id=2,Title="Java",Auther="Qusai",price=200},
				new Book{Id=3,Title="CSS",Auther="Yasser",price=30},
				new Book{Id=4,Title="Python",Auther="Loai",price=203},
				new Book{Id=5,Title="C#",Auther="Ahmad",price=20},
				new Book{Id=6,Title="Dart",Auther="Aki",price=206},
				new Book{Id=7,Title="Html5",Auther="Ahmad",price=120},

			};
            Title = "About Page";
			this.configuration = configuration;
            //Set
            configuration["AboutPageTitle"] = "About Set From Model";
            this.co2 = co2; 
		}
        public void OnGet()
        {
        }

        public string getText()
        {
            return Properties.Resources.AboutPageTitle;
        }
        public List<Book> GetBooks()
        {
            return books;
        }

        public string GetPageTitle()
        {
            //Get
			return configuration["AboutPageTitle"];
        }

        public string Getco2()
        {
            return co2["NewPageAbout"];
        }
    }

    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Auther { get; set; }
        public int price { get; set; }
    }
}
