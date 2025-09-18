using System.Collections.Generic;
using Zendesk_Dashboard.Models;
using Microsoft.EntityFrameworkCore;

namespace Zendesk_Dashboard.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
        
        }

        public DbSet<QueryResult> QueryResults { get; set; }
        public DbSet<QueryResult> ZendeskInfo { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<QueryResult>().ToTable("Zendesk_info");
        }
    }
    interface testint { 
        public int Id()
        {
            return 1;
        }
    }
    public class testClass : testint
    { }
     
    public class testClass2 {
        static void Main(string[] args)
        {

        }
    }


}
