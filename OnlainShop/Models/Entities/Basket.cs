namespace OnlainShop.Models.Entities
{
    public class Basket
    {
        public int Id { get; set; }
        public User User { get; set; }
        public List<ModelsForViews.ProduktinFavourites> Products { get; } = new List<ModelsForViews.ProduktinFavourites>();
        public int Count { get { return Products.Count; } }
        public double Price { get { return Products.Sum(i => i.Price); } }
        static int CountId = 0;
        public Basket(User user)
        {
            CountId++;
            Id = CountId;
            User = user;
        }
        public void AddProduct(Product product)
        {
            var basketProducrt = Products
                .FirstOrDefault(pr => pr.Product.Id == product.Id);
            if (basketProducrt != null)
            {
                basketProducrt.Count++;
            }
            else
            {
                Products.Add(new ModelsForViews.ProduktinFavourites(product));
            }
        }
    }
}
