using Microsoft.EntityFrameworkCore;
using TamutamuFoodies.Data;
using TamutamuFoodies.Models;
using System;
using System.Collections.Generic;

namespace TamutamuFoodies.Models
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                if (context.Categories.Any() || context.MenuItems.Any())
                {
                    return; // Data already exists
                }

                // Categories
                var categories = new List<Category>
                {
                    new Category { Name = "Grills & Chicken", Description = "Charcoal grilled specialties" },
                    new Category { Name = "Pilau & Biryani", Description = "Rice dishes" },
                    new Category { Name = "Quick Bites", Description = "Snacks and sides" },
                    new Category { Name = "Platters", Description = "Family and sharing meals" },
                    new Category { Name = "Burgers & Sandwiches", Description = "Fast meals" },
                    new Category { Name = "Drinks & Desserts", Description = "Refreshments" }
                };

                context.Categories.AddRange(categories);
                context.SaveChanges();

                // Menu Items
                var menuItems = new List<MenuItem>
                {
                    new MenuItem { Name = "Chicken Tikka Breast + Chips", Price = 650, CategoryId = 1, Description = "Tender marinated chicken breast served with fries", IsAvailable = true, Tags = "Popular" },
                    new MenuItem { Name = "Grilled Chicken Wings (6pcs)", Price = 450, CategoryId = 1, Description = "Spicy grilled wings", IsAvailable = true },
                    new MenuItem { Name = "Full Grilled Chicken", Price = 1250, CategoryId = 1, Description = "Whole chicken with kachumbari", IsAvailable = true, Tags = "Best Seller" },
                    new MenuItem { Name = "Beef Pilau", Price = 550, CategoryId = 2, Description = "Fragrant spiced rice with tender beef", IsAvailable = true },
                    new MenuItem { Name = "Chicken Biryani", Price = 650, CategoryId = 2, Description = "Aromatic biryani with chicken", IsAvailable = true },
                    new MenuItem { Name = "Vegetable Pilau", Price = 400, CategoryId = 2, Description = "Spiced rice with mixed vegetables", IsAvailable = true },
                    new MenuItem { Name = "Beef Samosa (2pcs)", Price = 150, CategoryId = 3, Description = "Crispy samosas with minced beef", IsAvailable = true },
                    new MenuItem { Name = "Chips + Sausage", Price = 300, CategoryId = 3, Description = "Crispy fries with sausage", IsAvailable = true },
                    new MenuItem { Name = "Onion Rings", Price = 250, CategoryId = 3, Description = "Golden fried onion rings", IsAvailable = true },
                    new MenuItem { Name = "Family Platter (4-5 people)", Price = 2850, CategoryId = 4, Description = "Full chicken, pilau, fries, salad & drinks", IsAvailable = true, Tags = "Sharing" },
                    new MenuItem { Name = "Classic Beef Burger", Price = 450, CategoryId = 5, Description = "Beef patty with cheese and veggies", IsAvailable = true },
                    new MenuItem { Name = "Chicken Shawarma", Price = 380, CategoryId = 5, Description = "Wrapped in soft flatbread", IsAvailable = true }
                };

                context.MenuItems.AddRange(menuItems);
                context.SaveChanges();
            }
        }
    }
}