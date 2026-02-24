using UserConsoleMVC.Models;
using UserConsoleMVC.Repository;
namespace UserConsoleMVC.Controllers
{
    /// <summary>
    /// Gère la logique métier
    /// </summary>
    public class UserController
    {
        private UserRepository repository = new UserRepository();

        /// permet de créer un utilisateur 
        public void CreateUser(int id, string name, string email)
        {
            User user = new User
            {
                id = id,
                name = name,
                email = email
            };
            repository.Add(user);
        }

        /// permet d'afficher tout les utilisateurs 
        public List<User> GetUsers()
        {
            return repository.GetAll();
        }

        /// permet de modifier un utilisateur
        public bool UpdateUser(int id, string name, string email)
        {
            User user = new User
            {
                id = id,
                name = name,
                email = email
            };
            return repository.Update(user);
        }

        /// permet de supprimer un utilisateur à partir de son ID
        public bool DeleteUser(int id)
        {
            return repository.Delete(id);
        }
    }
}