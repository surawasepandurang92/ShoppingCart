using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoppingCart.Models
{
    [Table("Category")]
    public class Category
    {
        [Key]
        [Column("CategoryID", TypeName = "int")]
        public int CategoryId { get; set; }

        [Column("CategoryName", TypeName = "varchar(100)")]
        public string CategoryName { get; set; } = string.Empty;

        [Column("CategoryImagePath", TypeName = "varchar(255)")]
        public string CategoryImagePath { get; set; } = string.Empty;

        public List<Product> Products { get; set; }
    }

    [Table("Product")]
    public class Product
    {
        [Column("ProductID", TypeName = "int")]
        public int ProductID { get; set; }

        [Column("ProductName", TypeName = "varchar(100)")]
        public string ProductName { get; set; }

        [Column("Cost", TypeName = "int")]
        public int Cost { get; set; }

        [Column("ProductImage", TypeName = "varchar(200)")]
        public string ProductImage { get; set; }

        public Category ProductCategory { get; set; }
    }

    public class ShoppingCartContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }

        public DbSet<Product> Products { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            var connection = Environment.GetEnvironmentVariable("SHOPPINGCART_CONNECTION")
                ?? @"Server=(localdb)\MSSQLLocalDB;Database=ShoppingCartDemo;Integrated Security=True;TrustServerCertificate=True";
            optionsBuilder.UseSqlServer(connection);
        }
    }

}