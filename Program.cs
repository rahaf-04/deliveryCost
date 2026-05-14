using System;
using DeliveryService_;

try
{
    Console.WriteLine("Enter the distance:");
    decimal distance = Convert.ToDecimal(Console.ReadLine());

    Console.WriteLine("Enter delivery type (1-car, 2-drone, 3-bike)");
    int Dtype = Convert.ToInt32(Console.ReadLine());

    deliveryser calculatCost;

    switch (Dtype)
    {
        case 1:
            calculatCost = new car(distance);
            break;
        case 2:
            calculatCost = new drone(distance);
            break;
        case 3:
            calculatCost = new bike(distance);
            break;
        default:
            throw new Exception("Invalid delivery type!");
    }

    // الإصلاح هنا: نستدعي الدالة من المتغير calculatCost وليس من اسم الكلاس
    calculatCost.cost();
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}