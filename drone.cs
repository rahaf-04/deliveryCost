using DeliveryService_;
using System;
using System.Collections.Generic;
using System.Text;

public class drone : deliveryser
{
    public drone(decimal distance) : base(distance) { }

    public override void cost()
    {
        decimal costService = Distance * 5.0m; // افترضنا سعراً مختلفاً للدرون
        Console.WriteLine($"The distance {Distance} km with drone, the cost is: {costService}");
    }
}