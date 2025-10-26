

namespace BookStore
{
     public class Product
    {
       public string Name { get; set; }
        public int Price { get; set; }
        public int Count { get; set; }


        public Product(string name, int price, int count)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Имя не может быть пустым!");
                return;
            }

            if (price <= 0)
            {
                Console.WriteLine("Цена не должна быть отрицательной!");
                return;
            }
            Name = name;
            Price = price;
            Count = count;
        }
        public void Detail()
        {
            Console.WriteLine($"Product name is : {Name}, price is : {Price}, count is {Count}");
        }
        public void Discount(int DiscountProcent)

        {
            int NewPrice = Price - (Price * DiscountProcent / 100);
            Console.WriteLine(NewPrice);
        }
    }
}
