using KT_11_Observer;

class Program
{
    static void Main(string[] args)
    {
        Store store = new Store();

        Customer customer1 = new Customer("Даня");
        Customer customer2 = new Customer("Саша");
        Supplier supplier = new Supplier("Поставщик 1");

        
        store.Attach(customer1);
        store.Attach(customer2);
        store.Attach(supplier);

      
        Console.WriteLine("Изменяем состояние товара на 'в наличии':");
        store.SetProductAvailability(true);

        Console.WriteLine("\nИзменяем состояние товара на 'нет в наличии':");
        store.SetProductAvailability(false);
    }
}
