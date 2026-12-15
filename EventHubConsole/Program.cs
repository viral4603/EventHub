Console.WriteLine("Welcome to EventHub");
bool isCompleted = false;

while (!isCompleted)
{
    Console.WriteLine("Enter Your Event Name");
    string eventName = Console.ReadLine();

    while (eventName == null || eventName == "")
    {
        Console.WriteLine("Please enter a valid event name");
        eventName = Console.ReadLine();
    }

    Console.WriteLine("Enter your city");
    string city = Console.ReadLine();

    while (city == null || city == "")
    {
        Console.WriteLine("Please enter a valid city name");
        city = Console.ReadLine();
    }

    Console.WriteLine("Please enter a ticket price");

    decimal price = Convert.ToDecimal(Console.ReadLine());

    while (price <= 0)
    {
        Console.WriteLine("Price must be Greater then zero please Enter again");
        price = Convert.ToDecimal(Console.ReadLine());
    }


    Console.WriteLine("Please enter a capacity");

    decimal capacity = Convert.ToDecimal(Console.ReadLine());

    while (capacity <= 0)
    {
        Console.WriteLine("Capacity can not be zero");
        capacity = Convert.ToDecimal(Console.ReadLine());
    }

    decimal budget = price * capacity;
    
    Console.WriteLine($"{eventName} in {city}. Your budget is for seat {capacity} is {price} rupees. Max revenue is {budget}");


    Console.WriteLine("Do you Want to Add Another Event y/n?");
    string choose = Convert.ToString(Console.ReadLine());
    if (choose.ToLower() != "y")
    {
        Console.WriteLine($"User Choose this {choose}");
        isCompleted = true;
    }
}

Console.WriteLine("Thank you for contacting with Us, Visit Again!!");