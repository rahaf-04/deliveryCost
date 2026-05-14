using DeliveryService_;
using DeliveryService_;
using System;
using System.Collections.Generic;
using System.Text;

public class bike : deliveryser
{
    public bike(decimal distance) : base(distance) { }

    public override void cost()
    {
        decimal costService = Distance * 1.2m;
        Console.WriteLine($"The distance {Distance} km with bike, the cost is: {costService}");
    }
}