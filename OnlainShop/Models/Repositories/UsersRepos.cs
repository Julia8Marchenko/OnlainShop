using OnlainShop.Models.Entities;

namespace OnlainShop.Models.Repositories
{
    public class UsersRepos
    {
        static public List<User> Users = new List<User>()
        {
            new User("Вячеслав", "Павлов","ппп@ghjj.com", "1245", "СПб, центр"),
            new User("Мария", "Павловна","ппп@g12.com", "888569", "СПб, невский")
        };

        public static User ActiveUser { get; set; } = Users[0];
    }
}
