using Microsoft.EntityFrameworkCore;
using System;

namespace WinFormsApp1.Models
{
    public class DigitalNoteManagerContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                //.UseLazyLoadingProxies()
                .UseSqlServer("Server=.;Database=DegitalNoteDB;Trusted_Connection=True;Encrypt=False");
        }

        public virtual DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public virtual DbSet<Note> Notes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<Note>().HasData(); 
            modelBuilder.Entity<Category>().HasData();
            modelBuilder.Entity<User>().HasData();

           
            modelBuilder.Entity<User>().HasData(
                new User { UserID = 1, Username = "sobhy", Password = "12345678" },
                new User { UserID = 2, Username = "Peter", Password = "12345678" },
                new User { UserID = 3, Username = "admin", Password = "admin123" }
            );

            
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryID = 1, CategoryName = "Personal" },
                new Category { CategoryID = 2, CategoryName = "Work" },
                new Category { CategoryID = 3, CategoryName = "Study" },
                new Category { CategoryID = 4, CategoryName = "Ideas" },
                new Category { CategoryID = 5, CategoryName = "Shopping" }
            );

            // 📝 Notes
            modelBuilder.Entity<Note>().HasData(
                new Note
                {
                    NoteID = 1,
                    Title = "Buy Groceries",
                    Content = "Milk, Bread, Eggs, Cheese",
                    CreationDate = new DateTime(2025, 10, 1),
                    ReminderDate = new DateTime(2025, 10, 5),
                    UserID = 1,
                    CategoryID = 5
                },
                new Note
                {
                    NoteID = 2,
                    Title = "Project Meeting",
                    Content = "Discuss module deadlines and features",
                    CreationDate = new DateTime(2025, 10, 2),
                    ReminderDate = new DateTime(2025, 10, 6),
                    UserID = 1,
                    CategoryID = 2
                },
                new Note
                {
                    NoteID = 3,
                    Title = "Study Plan",
                    Content = "Finish ASP.NET MVC tutorial this weekend",
                    CreationDate = new DateTime(2025, 10, 3),
                    ReminderDate = null,
                    UserID = 2,
                    CategoryID = 3
                }
            );


        }
    }
}
