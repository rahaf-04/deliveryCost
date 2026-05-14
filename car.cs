using DeliveryService_;
using System;
using System.Collections.Generic;
using System.Text;

public class car : deliveryser
{
    public car(decimal distance) : base(distance) { }

    public override void cost()
    {
        decimal costService = Distance * 2.5m; // نستخدم m لتوضيح أن الرقم decimal
        Console.WriteLine($"The distance {Distance} km with car, the cost is: {costService}");
    }
}