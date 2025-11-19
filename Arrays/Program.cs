String[] fruitBasket = {"Apple", "Pear", "Orange"};

Console.WriteLine($"There are {fruitBasket.Length} fruit in your basket. ");

for (int i = 0; i < fruitBasket.Length; i++)
{
    Console.WriteLine(fruitBasket[i]);
}

fruitBasket[0] = "pine-apple";
fruitBasket[1] = "peaches"; 
fruitBasket[2] = "melon";


Console.WriteLine("The array coming next");
for (int i = 0; i < fruitBasket.Length; i++) {
    Console.WriteLine(fruitBasket[i]);
}