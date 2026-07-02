using OnlainShop.Models.Entities;

namespace OnlainShop.Models.ModelsForViews
{
    public class ProduktinBasket
    {

        public ProduktinBasket(Product product)
        {
            Product = product;
            Count = 1;

        }

        public Product Product { get; set; }
        public int Count { get; set; }
        public double Price { get { return Product.Prise * Count; } }

    }
}
