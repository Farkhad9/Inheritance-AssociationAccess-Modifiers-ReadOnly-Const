
namespace BookStore
{
    internal class Book : Product
    {
        public string Genre { get; set; }
        public Book(string name, int price, int count, string genre) : base ( name, price, count)
        {
            if (string.IsNullOrWhiteSpace(genre))
            {
                Console.WriteLine("не может быть пустым.");
                return;
            }

            Genre = genre;
        }
        public new void Detail()
        {
            Console.WriteLine($"Book name: {Name}, genre: {Genre}, price: {Price}, count: {Count}");
        }
    }
}
