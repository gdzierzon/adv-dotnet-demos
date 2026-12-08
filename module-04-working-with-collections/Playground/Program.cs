using System.Collections;

String[] names = ["Alice", "Bob", "Charlie", "Diana"];

ArrayList arrayList = new ArrayList();
Console.WriteLine(arrayList.Capacity);
arrayList.Add("Alice");
arrayList.Add("Bob");
arrayList.Add("Charlie");
arrayList.Add("Diana");
arrayList.Add(5);
Console.WriteLine($"Count: {arrayList.Count}");
Console.WriteLine("Capacity {0}", arrayList.Capacity);

Hashtable hashTable = new Hashtable();
hashTable["Chocolate"] = 5.25;
hashTable[6] = "Milk";

var priceOfMilk = hashTable["Milk"];
Console.WriteLine(priceOfMilk);

Dictionary<string, decimal> prices = new Dictionary<string, decimal>();
prices["Chocolate"] = 5.25m;
prices["Milk"] = 3.99m;

var exists = prices.TryGetValue("Chocolate Milk", out var thePrice);

Console.WriteLine("The price is {0:C}", thePrice);


if (prices.ContainsKey("Chocolate Milk"))
{
    var chocolateMilk = prices["Chocolate"];
    Console.WriteLine(chocolateMilk);
}