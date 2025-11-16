
namespace Labb_4
{
   //Erik Ny SUT 25
   internal class Program
   {
      static void Main(string[] args)
      {
         // 1. Skapa ett nytt objekt av Restaurant klassen
         var restaurant = new Restaurant();

         // 2. Lägg till fyra olika rätter
         var pizza = new MenuItem(1, "Pizza", 99);
         var pasta = new MenuItem(2, "Pasta Carbonara", 149);
         var cocaCola = new MenuItem(3, "Coca Cola", 25);
         var beer = new MenuItem(4, "Carlsberg Hof", 69);
         restaurant.AddToMenu(pizza);
         restaurant.AddToMenu(pasta);
         restaurant.AddToMenu(cocaCola);
         restaurant.AddToMenu(beer);
         Console.WriteLine("----------------");

         // 3. Skriv ut menyn
         restaurant.ShowMenu();
         Console.WriteLine("----------------");

         // 4. Skapa 3 st nya ordrar, med minst två olika rätter i varje,
         // och lägg till dem i orderkön (du kan hitta på bordsnummer för beställningarna).

         var order1 = new Order(new List<MenuItem> { pizza, pasta }, 14);
         var order2 = new Order(new List<MenuItem> { pizza, cocaCola }, 15);
         var order3 = new Order(new List<MenuItem> { beer, pasta }, 16);
         restaurant.CreateOrder(order1);
         restaurant.CreateOrder(order2);
         restaurant.CreateOrder(order3);
         Console.WriteLine("----------------");

         // 5. Visa alla aktuella ordrar

         restaurant.ShowOrders();


         // 6. Visa antalet ordrar i kön
         restaurant.ShowOrderCount();
         Console.WriteLine("----------------");
         //7. Visa nästa order i kön
         restaurant.ShowNextOrder();
         Console.WriteLine("----------------");

         // 8. Hantera en order
         restaurant.HandleOrder();

         // 9. Visa antalet ordrar i kön
         restaurant.ShowOrderCount();
         Console.WriteLine("----------------");

         // 10. Lägg till en ny order
         var order4 = new Order(new List<MenuItem> { pizza, cocaCola }, 56);
         restaurant.CreateOrder(order4);
         Console.WriteLine("----------------");

         // 12. Hantera två ordrar
         restaurant.HandleOrder();
         restaurant.HandleOrder();

         // 13. Visa antalet ordrar i kön
         restaurant.ShowOrderCount();
         Console.WriteLine("----------------");

         // 14. Visa nästa order i kön
         restaurant.ShowNextOrder();
         Console.WriteLine("----------------");

         // 15. Hantera en order
         restaurant.HandleOrder();

         // 16. Visa antalet ordrar i kön
         restaurant.ShowOrderCount();
         Console.WriteLine("----------------");

      }
   }
}
