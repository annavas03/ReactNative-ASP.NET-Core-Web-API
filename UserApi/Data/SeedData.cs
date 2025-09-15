using UserApi.Entities;

namespace UserApi.Data
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext context)
        {
            if (context.Users.Any())
            {
                return; 
            }

            var users = new List<User>
            {
                new User { FirstName = "Anna", LastName = "Ivanova", Email = "anna@example.com", PhotoUrl = "https://randomuser.me/api/portraits/women/44.jpg" },
                new User { FirstName = "Oleh", LastName = "Petrenko", Email = "oleh@example.com", PhotoUrl = "https://randomuser.me/api/portraits/men/45.jpg" },
                new User { FirstName = "Kateryna", LastName = "Shevchenko", Email = "katya@example.com", PhotoUrl = "https://randomuser.me/api/portraits/women/46.jpg" },
                new User { FirstName = "Andrii", LastName = "Bondarenko", Email = "andrii@example.com", PhotoUrl = "https://randomuser.me/api/portraits/men/47.jpg" },
                new User { FirstName = "Maria", LastName = "Tkachenko", Email = "maria@example.com", PhotoUrl = "https://randomuser.me/api/portraits/women/48.jpg" }
            };

            context.Users.AddRange(users);
            context.SaveChanges();
        }
    }
}
