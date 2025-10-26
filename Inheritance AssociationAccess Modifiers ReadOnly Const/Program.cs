

namespace BookStore
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                Console.Write("Введите количество книг: ");
                int count = Convert.ToInt32(Console.ReadLine());

                Book[] books = new Book[count];

                // Ввод информации о книгах
                for (int i = 0; i < count; i++)
                {
                    Console.WriteLine($"\n Введите информацию для книги номер {i + 1}:");

                    Console.Write("Название: ");
                    string name = Console.ReadLine();

                    Console.Write("Цена: ");
                    int price = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Количество: ");
                    int bookCount = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Жанр: ");
                    string genre = Console.ReadLine();

                    books[i] = new Book(name, price, bookCount, genre);
                }

                // Меню
                while (true)
                {
                    Console.WriteLine("\n--- МЕНЮ ---");
                    Console.WriteLine("1. Фильтровать книги по цене");
                    Console.WriteLine("2. Показать все книги");
                    Console.WriteLine("0. Выйти из программы");
                    Console.Write("Выберите пункт меню: ");
                    string choice = Console.ReadLine();

                    if (choice == "0")
                    {
                        Console.WriteLine("Программа завершена.");
                        break;
                    }
                    else if (choice == "1")
                    {
                        Console.Write("Введите минимальную цену: ");
                        int min = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Введите максимальную цену: ");
                        int max = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine($"\nКниги с ценой от {min} до {max}:");
                        foreach (var book in books)
                        {
                            if (book.Price >= min && book.Price <= max)
                            {
                                book.Detail();
                            }
                        }
                    }
                    else if (choice == "2")
                    {
                        Console.WriteLine("\nСписок всех книг:");
                        foreach (var book in books)
                        {
                            book.Detail();
                        }
                    }
                    else
                    {
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                    }
                }

                Console.ReadLine();
            }
        }
    }

