
using BPA205Pronia.Models.ViewModels;
using LiquorShop.Models;
using Microsoft.AspNetCore.Mvc;

namespace LiquorShop.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Viewdata test item string";
            ViewData["Number"] = 100;
            int a = (int)ViewData["Number"];

            List<Product> products = new List<Product>
            {
                new Product
                {
                Id = 1,
                Name = "Name",
                Category = "Category",
                ImageUrl = "1-1-270x300.jpg",
                Price = 45.99m,
                SalePrice = 39.99m,
                Badge = "New"
                },
                new Product
                {
                Id = 2,
                Name = "Name",
                Category = "Category",
                ImageUrl = "1-1-270x300.jpg",
                Price = 45.99m,
                SalePrice = 39.99m,
                Badge = "New"
                },
                new Product
                {
                Id = 3,
                Name = "Name",
                Category = "Category",
                ImageUrl = "1-1-270x300.jpg",
                Price = 45.99m,
                SalePrice = 39.99m,
                Badge = "New"
                },
                new Product
                {
                Id = 4,
                Name = "Name",
                Category = "Category",
                ImageUrl = "1-1-270x300.jpg",
                Price = 45.99m,
                SalePrice = 39.99m,
                Badge = "New"
                },
                new Product
                {
                Id = 5,
                Name = "Name",
                Category = "Category",
                ImageUrl = "1-1-270x300.jpg",
                Price = 45.99m,
                SalePrice = 39.99m,
                Badge = "New"
                },
                new Product
                {
                Id = 6,
                Name = "Name",
                Category = "Category",
                ImageUrl = "1-1-270x300.jpg",
                Price = 45.99m,
                SalePrice = 39.99m,
                Badge = "New"
                },
                new Product
                {
                Id = 7,
                Name = "Name",
                Category = "Category",
                ImageUrl = "1-1-270x300.jpg",
                Price = 45.99m,
                SalePrice = 39.99m,
                Badge = "New"
                },
                new Product
                {
                Id = 8,
                Name = "Name",
                Category = "Category",
                ImageUrl = "1-1-270x300.jpg",
                Price = 45.99m,
                SalePrice = 39.99m,
                Badge = "New"
                },
                new Product
                {
                Id = 9,
                Name = "Name",
                Category = "Category",
                ImageUrl = "1-1-270x300.jpg",
                Price = 45.99m,
                SalePrice = 39.99m,
                Badge = "New"
                },
                new Product
                {
                Id = 10,
                Name = "Name",
                Category = "Category",
                ImageUrl = "1-1-270x300.jpg",
                Price = 45.99m,
                SalePrice = 39.99m,
                Badge = "New"
                },

};

            List<Slider> sliders = new List<Slider>
            {
                    new Slider
                    {
                        Id = 1,
                        Name = "Slider 1",
                        ImageUrl = "slider-1.jpg",
                        Text = "Slider 1 Text",
                        Description = "Slider 1 Description"
                    },
                    new Slider
                    {
                        Id = 2,
                        Name = "Slider 2",
                        ImageUrl = "slider-2.jpg",
                        Text = "Slider 2 Text",
                        Description = "Slider 2 Description"
                    },
                    new Slider
                    {
                        Id = 3,
                        Name = "Slider 3",
                        ImageUrl = "slider-3.jpg",
                        Text = "Slider 3 Text",
                        Description = "Slider 3 Description"
                    },
                    new Slider
                    {
                        Id = 4,
                        Name = "Slider 4",
                        ImageUrl = "slider-4.jpg",
                        Text = "Slider 4 Text",
                        Description = "Slider 4 Description"
                    },
                    new Slider
                    {
                        Id = 5,
                        Name = "Slider 5",
                        ImageUrl = "slider-5.jpg",
                        Text = "Slider 5 Text",
                        Description = "Slider 5 Description"
                    },
                    new Slider
                    {
                        Id = 3,
                        Name = "Slider 6",
                        ImageUrl = "slider-6.jpg",
                        Text = "Slider 6 Text",
                        Description = "Slider 6 Description"
                    }

            };

            HomeVM vM = new HomeVM()
            {
                Products = products,
                Sliders = sliders
            };
            return View(vM);
        }
    }
}
