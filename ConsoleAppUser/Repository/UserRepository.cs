using UserConsoleMVC.Models;
using System.Collections.Generic;
using System.Linq;

namespace UserConsoleMVC.Repository
{
    /// <summary>
    /// Repository simulant une base de données avec List<User>
    /// </summary>
    public class UserRepository
    {
        private List<User> users = new List<User>();

        /// Ajouter
        public void Add(User user)
        {
            users.Add(user);
        }

        /// Afficher
        public List<User> GetAll()
        {
            return users;
        }

        public User GetById(int id)
        {
            return users.FirstOrDefault(u => u.id == id);
        }

        /// Modifier
        public bool Update(User updatedUser)
        {
            var user = GetById(updatedUser.id);
            if (user == null) return false;

            user.name = updatedUser.name;
            user.email = updatedUser.email;
            return true;
        }

        /// Supprimer
        public bool Delete(int id)
        {
            var user = GetById(id);
            if (user == null) return false;

            users.Remove(user);
            return true;
        }
    }
}