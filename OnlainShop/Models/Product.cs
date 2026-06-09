namespace OnlainShop.Models
{
    public class Product
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Author { get; set; }
        public string Price { get; set; }


        public Product(int Id, string Title, string Description, string Author, decimal Price)
        {
            this.Id = Id;
            this.Title = Title;
            this.Description = Description;
            this.Author = Author;
            this.Price = Price;

        }

        public override string ToString()
        {
            return $"{Id}\n{Title} {Author} - {Price} руб.\n {Description}";
        }
    }
}
