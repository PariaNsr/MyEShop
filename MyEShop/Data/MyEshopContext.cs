using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyEShop.Models;

namespace MyEShop.Data
{
    public class MyEshopContext : DbContext
    {
        public MyEshopContext(DbContextOptions<MyEshopContext> options) : base(options)
        {
            
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<CategoryToProduct> CategoryToProducts { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Item> Items { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CategoryToProduct>()
                .HasKey(t => new { t.CategoryId, t.ProductId });

            #region Seed Data Category

            modelBuilder.Entity<Category>().HasData(new Category()
            {
                Id = 1,
                Name = "لباس ورزشی",
                Description = "لباس ورزشی"
            }, new Category()
            {
                Id = 2,
                Name = "میوه",
                Description = "میوه"
            });

            #endregion

            #region SeedData Product

            modelBuilder.Entity<Product>().HasData(new Product()
            {
                Id = 1,
                Name = "توت فرنگی",
                Description = "میوه",
                ItemId = 2
            }, new Product()
            {
                Id = 2,
                Name = "شلیل",
                Description = "میوه",
                ItemId = 1
            });

            #endregion

            #region SeedData Item

            modelBuilder.Entity<Item>().HasData(new Item()
            {
                Id = 1,
                Price = 70.0M,
                QuantityInStock = 20

            }, new Item()
            {
                Id = 2,
                Price = 150.0M,
                QuantityInStock = 20
            });

            #endregion

            #region DataSeed CategoryToProduct

            modelBuilder.Entity<CategoryToProduct>().HasData(new CategoryToProduct()
            {
                ProductId = 1,
                CategoryId = 2
            }, new CategoryToProduct()
            {
                ProductId = 2,
                CategoryId = 2
            });
            }

        #endregion
        }
    }
