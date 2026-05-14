using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService_
{
    public abstract class deliveryser : IdeliveryService
    {
        private decimal _Distance;
        public decimal Distance
        {
            get { return _Distance; }
            set
            {
                if (value < 1)
                    throw new Exception("invalid distance");
                else
                    _Distance = value;
            }
        }

        public deliveryser(decimal distance)
        {
            Distance = distance;
        }

        public abstract void cost();
    }
}