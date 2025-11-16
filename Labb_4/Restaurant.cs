namespace Labb_4
{
   internal class Restaurant
   {
      public List<MenuItem> menu = new List<MenuItem>();
      public Queue<Order> orders = new Queue<Order>();

      public void AddToMenu(MenuItem item)
      {
         Console.WriteLine($"{item.Name} har lagts till i menyn");
         menu.Add(item);
      }

      public void ShowMenu()
      {
         Console.WriteLine("Meny:");
         foreach (var item in menu)
         {
            Console.WriteLine(item);
         }
      }

      public void CreateOrder(Order order)
      {
         orders.Enqueue(order);
         Console.WriteLine($"Beställning nr {order.OrderId} har lagts till.");
         
      }

      public void HandleOrder()
      {
         Order completedOrder = orders.Peek();
         orders.Dequeue();
         Console.WriteLine($"Order {completedOrder.OrderId} färdig.");
      }

      public void ShowOrders()
      {
         int count = 0;
         Console.WriteLine("Aktuella beställningar");
         foreach (var order in orders)
         {
            count++;
            order.ShowOrder();
            Console.WriteLine();
         }
      }

      public void ShowOrderCount()
      {
         int count = 0;
         foreach(var order in orders)
         {
            count++;
         }

         if (count == 1)
         {
            Console.WriteLine($"Det är {count} order i kön.");
         }
         else
         {
            Console.WriteLine($"Det är {count} ordrar i kön.");
         }


      }

      public void ShowNextOrder()
      {
         Order nextOrder = orders.Peek();
         Console.WriteLine("Nästa order i kön");
         nextOrder.ShowOrder();
      }



   }
}
