using BOOK__PRO_V1.Models;
using Microsoft.EntityFrameworkCore;

namespace BOOK__PRO_V1.Data
{
    public class ApplicationDbContext : DbContext //inheriting from the DbContext class
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :
            base(options)
        {

        }


        public DbSet<Book> Books { get; set; } // DbSet for the Book model, representing a collection of books in the database

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data
            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    Id = 1,
                    Title = "Whispers of the Forgotten",
                    Author = "Lena Marlowe",
                    Genre = "Mystery",
                    Description = "A detective unravels secrets buried in a small coastal town.",
                    PublishedDate = new DateTime(2015, 9, 12),
                    ISBN = "9781234567891",
                    Price = 189.99m
                },
                new Book
                {
                    Id = 2,
                    Title = "Beneath Crimson Skies",
                    Author = "Tariq Dlamini",
                    Genre = "Historical Fiction",
                    Description = "Love and betrayal during a time of war in 1940s Africa.",
                    PublishedDate = new DateTime(2020, 3, 5),
                    ISBN = "9781234567892",
                     Price = 209.99m
                },
    new Book
    {
        Id = 3,
        Title = "Digital Mirage",
        Author = "Zoe Nakamura",
        Genre = "Science Fiction",
        Description = "A hacker discovers a hidden world inside the metanet.",
        PublishedDate = new DateTime(2023, 7, 18),
        ISBN = "9781234567893",
        Price = 249.99m
    },
    new Book
    {
        Id = 4,
        Title = "Echoes of the Savannah",
        Author = "Jabu Nkosi",
        Genre = "Adventure",
        Description = "An anthropologist's journey across Africa changes her forever.",
        PublishedDate = new DateTime(2017, 11, 22),
        ISBN = "9781234567894",
        Price = 179.99m
    },
    new Book
    {
        Id = 5,
        Title = "Starlit Minds",
        Author = "Emma Blake",
        Genre = "Romance",
        Description = "Two strangers meet under the same sky, worlds apart.",
        PublishedDate = new DateTime(2021, 2, 14),
        ISBN = "9781234567895",
        Price = 199.50m
    },
    new Book
    {
        Id = 6,
        Title = "Code of Shadows",
        Author = "Liam Patel",
        Genre = "Thriller",
        Description = "An ex-agent must stop a rogue AI before it goes global.",
        PublishedDate = new DateTime(2022, 8, 30),
        ISBN = "9781234567896",
        Price = 220.00m
    },
    new Book
    {
        Id = 7,
        Title = "Glass Garden",
        Author = "Amara Leigh",
        Genre = "Fantasy",
        Description = "A kingdom of flowers holds the power to stop time.",
        PublishedDate = new DateTime(2019, 6, 1),
        ISBN = "9781234567897",
        Price = 175.00m
    },
    new Book
    {
        Id = 8,
        Title = "The Archive",
        Author = "Noah Singh",
        Genre = "Science Fiction",
        Description = "In the future, knowledge is currency—and someone is stealing it.",
        PublishedDate = new DateTime(2018, 12, 9),
        ISBN = "9781234567898",
        Price = 230.99m
    },
    new Book
    {
        Id = 9,
        Title = "Roots of Fire",
        Author = "Naledi Khumalo",
        Genre = "Drama",
        Description = "A family’s rise from hardship in rural KwaZulu-Natal.",
        PublishedDate = new DateTime(2016, 4, 21),
        ISBN = "9781234567899",
        Price = 165.75m
    },
    new Book
    {
        Id = 10,
        Title = "The Infinite Thread",
        Author = "Yusuf Hart",
        Genre = "Philosophy",
        Description = "A thought-provoking journey into time, space, and meaning.",
        PublishedDate = new DateTime(2024, 1, 1),
        ISBN = "9781234567810",
        Price = 245.00m
    }
);



        }




    }
}
