using System;
using System.Linq;

namespace assignment_2_
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var db = new AppDbContext())
            {
                db.Database.EnsureCreated();
            }

            TestDatabase();

            Console.WriteLine("\nDone. Press any key to exit...");
            Console.ReadKey();
        }

        static void ListAllUsers()
        {
            using (var db = new AppDbContext())
            {
                var users = db.Users.ToList();

                Console.WriteLine("\n--- All Users ---");
                if (!users.Any())
                {
                    Console.WriteLine("(no users found)");
                }
                else
                {
                    foreach (var user in users)
                    {
                        Console.WriteLine($"Id: {user.Id}, Name: {user.Name}, Email: {user.Email}");
                    }
                }
            }
        }

        static void AddUser(string name, string email)
        {
            using (var db = new AppDbContext())
            {
                var newUser = new User
                {
                    Name = name,
                    Email = email
                };

                db.Users.Add(newUser);
                db.SaveChanges();

                Console.WriteLine($"\nAdded user: {name}");
            }
        }

        static void UpdateUser(int id, string newName, string newEmail)
        {
            using (var db = new AppDbContext())
            {
                var userToUpdate = db.Users.FirstOrDefault(u => u.Id == id);

                if (userToUpdate == null)
                {
                    Console.WriteLine($"\nNo user found with Id {id}.");
                    return;
                }

                userToUpdate.Name = newName;
                userToUpdate.Email = newEmail;

                db.SaveChanges();

                Console.WriteLine($"\nUpdated user with Id {id}.");
            }
        }

        static void DeleteUser(int id)
        {
            using (var db = new AppDbContext())
            {
                var userToDelete = db.Users.FirstOrDefault(u => u.Id == id);

                if (userToDelete == null)
                {
                    Console.WriteLine($"\nNo user found with Id {id}.");
                    return;
                }

                db.Users.Remove(userToDelete);
                db.SaveChanges();

                Console.WriteLine($"\nDeleted user with Id {id}.");
            }
        }

        static void TestDatabase()
        {
            ListAllUsers();

            AddUser("Jane Doe", "jane.doe@example.com");
            ListAllUsers();

            UpdateUser(1, "Jane Smith", "jane.smith@example.com");
            ListAllUsers();

            DeleteUser(1);
            ListAllUsers();
        }
    }
}