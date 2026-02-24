using System;
using UserConsoleMVC.Controllers;

namespace UserConsoleMVC.Views
{
    /// <summary>
    /// Interface Console
    /// </summary>
    public class UserView
    {
        private UserController controller = new UserController();

        public void Menu()
        {
            while (true)
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1. Ajouter");
                Console.WriteLine("2. Afficher");
                Console.WriteLine("3. Modifier");
                Console.WriteLine("4. Supprimer");
                Console.WriteLine("5. Quitter");

                Console.Write("Choix: ");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("ID: ");
                        int id = int.Parse(Console.ReadLine());

                        Console.Write("Nom: ");
                        string name = Console.ReadLine();

                        Console.Write("Email: ");
                        string email = Console.ReadLine();

                        controller.CreateUser(id, name, email);
                        break;

                    case 2:
                        var users = controller.GetUsers();
                        foreach (var user in users)
                        {
                            Console.WriteLine($"{user.id} - {user.name} - {user.email}");
                        }
                        break;

                    case 3:
                        Console.Write("ID: ");
                        int uid = int.Parse(Console.ReadLine());

                        Console.Write("Nom: ");
                        string newName = Console.ReadLine();

                        Console.Write("Email: ");
                        string newEmail = Console.ReadLine();

                        controller.UpdateUser(uid, newName, newEmail);
                        break;

                    case 4:
                        Console.Write("ID: ");
                        int did = int.Parse(Console.ReadLine());

                        controller.DeleteUser(did);
                        break;

                    case 5:
                        return;
                }
            }
        }
    }
}