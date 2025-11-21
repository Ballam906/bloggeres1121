using Microsoft.EntityFrameworkCore;
using System.Configuration;


namespace feladat1121.Model

{
    public class BloggDBContext : DbContext
    {
        public BloggDBContext() { }

        public BloggDBContext(DbContextOptions options) : base(options) { }

        public DbSet<Blogger> bloggers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySQL("server=localhost;database=bloggerfeladat;user=root;password=");
        }
    }
}
