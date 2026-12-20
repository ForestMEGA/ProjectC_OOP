using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectA_OOP
{
    class Program
    {
        private static Pizzeria pizzeria = new Pizzeria("Bella Napoli", "вул. Хрещатик, 10");

        private static Action<string> logNotification = msg =>
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(msg);
            Console.ResetColor();
        };

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            pizzeria.OrderCreated += OnPizzeriaEvent;

            SeedInitialData();

            while (true)
            {
                Console.WriteLine($"\n ПІЦЕРІЯ \"{pizzeria.Name}\" ");
                Console.WriteLine("1 - Переглянути меню піц");
                Console.WriteLine("2 - Додати нову піцу до меню");
                Console.WriteLine("3 - Пошук піц за умовою (демонстрація делегата Predicate<Pizza>)");
                Console.WriteLine("4 - Зареєструвати нового клієнта");
                Console.WriteLine("5 - Переглянути персонал та клієнтів (Поліморфізм Person)");
                Console.WriteLine("6 - Створити замовлення зі знижкою (Події + делегат Func)");
                Console.WriteLine("7 - Переглянути всі замовлення та виручку");
                Console.WriteLine("8 - Змінити статус або скасувати замовлення (Спрацювання події StatusChanged)");
                Console.WriteLine("0 - Вийти з програми");
                Console.Write("Оберіть дію: ");

                string choice = Console.ReadLine()?.Trim();

                try
                {
                    switch (choice)
                    {
                        case "1": ShowMenu(); break;
                        case "2": AddPizzaMenu(); break;
                        case "3": FilterMenuWithPredicate(); break;
                        case "4": RegisterCustomerMenu(); break;
                        case "5": ShowPeoplePolymorphism(); break;
                        case "6": CreateOrderMenu(); break;
                        case "7": ShowOrdersAndRevenue(); break;
                        case "8": ManageOrderStatusMenu(); break;
                        case "0": return;
                        default: Console.WriteLine("Некоректний вибір!"); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[ПОМИЛКА]: {ex.Message}");
                }
            }
        }

        static void OnPizzeriaEvent(string message)
        {
            logNotification(message);
        }

        static void SeedInitialData()
        {
            pizzeria.AddPizzaToMenu(new Pizza("Пепероні", PizzaSize.Large, 310m));
            pizzeria.AddPizzaToMenu(new Pizza("Маргарита", PizzaSize.Medium, 210m));
            pizzeria.AddPizzaToMenu(new Pizza("Чотири сири", PizzaSize.Large, 350m));
            pizzeria.AddPizzaToMenu(new Pizza("Гавайська", PizzaSize.Small, 185m));

            pizzeria.RegisterCustomer(new Customer(1, "Олександр", "+380991112233"));
            pizzeria.HirePizzaiolo(new Pizzaiolo(1, "Маріо", 6));
        }

        static void ShowMenu()
        {
            Console.WriteLine("\n МЕНЮ ПІЦЕРІЇ ");
            pizzeria.Menu.Sort();
            for (int i = 0; i < pizzeria.Menu.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {pizzeria.Menu[i].GetDescription()}");
            }
        }

        static void AddPizzaMenu()
        {
            Console.Write("Введіть назву піци: ");
            string title = Console.ReadLine();

            Console.Write("Оберіть розмір (0 - Small, 1 - Medium, 2 - Large): ");
            PizzaSize size = (PizzaSize)int.Parse(Console.ReadLine());

            Console.Write("Введіть ціну (грн): ");
            decimal price = decimal.Parse(Console.ReadLine());

            pizzeria.AddPizzaToMenu(new Pizza(title, size, price));
            Console.WriteLine(" Піцу додано до меню!");
        }

        static void FilterMenuWithPredicate()
        {
            Console.Write("Введіть максимальну ціну для пошуку піц (грн): ");
            decimal maxPrice = decimal.Parse(Console.ReadLine());

            List<Pizza> foundPizzas = pizzeria.FindPizzasByCondition(p => p.Price <= maxPrice);

            Console.WriteLine($"\n Знайдено піц до {maxPrice} грн: {foundPizzas.Count} ");
            foreach (var pizza in foundPizzas)
            {
                Console.WriteLine($"- {pizza.GetDescription()}");
            }
        }

        static void RegisterCustomerMenu()
        {
            int nextId = pizzeria.Customers.Count + 1;
            Console.Write("Введіть ім'я клієнта: ");
            string name = Console.ReadLine();
            Console.Write("Введіть телефон: ");
            string phone = Console.ReadLine();

            pizzeria.RegisterCustomer(new Customer(nextId, name, phone));
            Console.WriteLine("[УСПІХ]: Клієнта зареєстровано!");
        }

        static void ShowPeoplePolymorphism()
        {
            Console.WriteLine("\n ПЕРСОНАЛ ТА КЛІЄНТИ ");
            List<Person> allPeople = new List<Person>();
            allPeople.AddRange(pizzeria.Customers);
            allPeople.AddRange(pizzeria.Staff);

            foreach (Person person in allPeople)
            {
                Console.WriteLine(person.GetPersonInfo());
                Console.WriteLine($"   ↳ {person.GetGreeting()}");
            }
        }

        static void CreateOrderMenu()
        {
            Customer client = pizzeria.Customers[0];
            Pizzaiolo chef = pizzeria.Staff[0];

            Order order = pizzeria.CreateOrder(client, chef);

            order.StatusChanged += OnPizzeriaEvent;

            ShowMenu();
            Console.Write("Оберіть номер піци для додавання в замовлення: ");
            int pizzaIndex = int.Parse(Console.ReadLine()) - 1;
            order.AddItem(pizzeria.Menu[pizzaIndex]);

            Console.Write("Додати напій Кола 500 мл (45 грн)? (1 - Так, 0 - Ні): ");
            if (Console.ReadLine() == "1")
            {
                order.AddItem(new Drink("Coca-Cola", 500, 45m));
            }

            chef.CookOrder(order);

            Func<decimal, decimal> discount15Percent = total => total * 0.85m;
            decimal finalPrice = order.CalculateTotalPriceWithDiscount(discount15Percent);

            client.AddBonusPoints(finalPrice);
            Console.WriteLine($"Базова сума: {order.CalculateTotalPrice()} грн. Сума зі знижкою 15% (Func): {finalPrice:F2} грн.");
        }

        static void ShowOrdersAndRevenue()
        {
            Console.WriteLine("\n СПИСОК ЗАМОВЛЕНЬ ");
            foreach (var order in pizzeria.Orders)
            {
                Console.WriteLine($"Замовлення №{order.OrderId} | Клієнт: {order.Client.Name} | Статус: {order.Status} | Сума: {order.CalculateTotalPrice()} грн");
                foreach (IOrderable item in order.Items)
                {
                    Console.WriteLine($"   - {item.GetDescription()}");
                }
            }
            Console.WriteLine($"Загальна виручка (доставлені замовлення): {pizzeria.GetTotalRevenue()} грн");
        }

        static void ManageOrderStatusMenu()
        {
            Console.Write("Введіть номер замовлення (ID): ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Оберіть дію (1 - Позначити як доставлене, 2 - Скасувати): ");
            string action = Console.ReadLine();

            if (action == "1")
            {
                var order = pizzeria.Orders.Find(o => o.OrderId == id);
                if (order != null)
                {
                    order.ChangeStatus(OrderStatus.Delivered);
                }
            }
            else if (action == "2")
            {
                pizzeria.CancelOrder(id);
            }
        }
    }
}
