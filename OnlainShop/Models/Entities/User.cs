namespace OnlainShop.Models.Entities
{
    public class User
    {
        public static int Counter = 0;

        public User(string name, string email, string password, string surname, string adress)
        {

            Id = Counter;
            Counter++;
            Name = name;
            Email = email;
            Password = password;
            Surname = surname;
            Favourites = new Basket(this);
            Adress = adress;
            Orders = new List<Order>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Surname { get; set; }
        public Basket Favourites { get; set; }

        public string Adress { get; set; }

        List<Order> Orders { get; set; }
    }
}
