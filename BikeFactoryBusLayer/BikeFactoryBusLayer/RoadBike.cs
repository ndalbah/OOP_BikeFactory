using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BikeFactoryBusLayer
{
    public class RoadBike : Bike
    {
        private double seatHeight;
        private double seatWidth;
        public double SeatHeight
        {
            get { return this.seatHeight; }
            set { this.seatHeight = value; }
        }
        public double SeatWidth
        {
            get { return this.seatWidth; }
            set { this.seatWidth = value; }
        }
        public RoadBike() : base()
        {
            this.seatHeight = 0;
            this.seatWidth = 0;
        }
        public RoadBike(long serialNum) : base(serialNum)
        {
            this.seatHeight = 0;
            this.seatWidth = 0;
        }
        public RoadBike(long serialNum, string make) : base(serialNum, make)
        {
            this.seatHeight = 0;
            this.seatWidth = 0;
        }
        public RoadBike(long serialNum, string make, EnumColor color) : base(serialNum, make, color)
        {
            this.seatHeight = 0;
            this.seatWidth = 0;
        }
        public RoadBike(long serialNum, string make, EnumColor color, Date madeDate) : base(serialNum, make, color, madeDate)
        {
            this.seatHeight = 0;
            this.seatWidth = 0;
        }
        public RoadBike(long serialNum, string make, EnumColor color, Date madeDate, string model) : base(serialNum, make, color, madeDate, model)
        {
            this.seatHeight = 0;
            this.seatWidth = 0;
        }
        public RoadBike(long serialNum, string make, EnumColor color, Date madeDate, string model, int wheelsNum) : base(serialNum, make, color, madeDate, model, wheelsNum)
        {
            this.seatHeight = 0;
            this.seatWidth = 0;
        }
        public RoadBike(long serialNum, string make, EnumColor color, Date madeDate, string model, int wheelsNum, double speed) : base(serialNum, make, color, madeDate, model, wheelsNum, speed)
        {
            this.seatHeight = 0;
            this.seatWidth = 0;
        }
        public RoadBike(long serialNum, string make, EnumColor color, Date madeDate, string model, int wheelsNum, double speed, double price, EnumBikeType type) : base(serialNum, make, color, madeDate, model, wheelsNum, speed, price, type)
        {
            this.seatHeight = 0;
            this.seatWidth = 0;
        }
        public RoadBike(long serialNum, string make, EnumColor color, Date madeDate, string model, int wheelsNum, double speed, double price, EnumBikeType type, double seatHeight) : base(serialNum, make, color, madeDate, model, wheelsNum, speed, price, type)
        {
            this.seatHeight = seatHeight;
            this.seatWidth = 0;
        }
        public RoadBike(long serialNum, string make, EnumColor color, Date madeDate, string model, int wheelsNum, double speed, double price, EnumBikeType type, double seatHeight, double seatWidth) : base(serialNum, make, color, madeDate, model, wheelsNum, speed, price, type)
        {
            this.seatHeight = seatHeight;
            this.seatWidth = seatWidth;
        }
        public override string GetState()
        {
            return base.GetState() + " | Seat height: " + this.seatHeight + " | Seat width: " + this.seatWidth;
        }
        public override double GetMaxSpeed()
        {
            return 40;
        }
        public override void SpeedUp(double newSpeed)
        {
            if (Speed + newSpeed < GetMaxSpeed())
            {
                Speed += newSpeed;
            }
        }
    }
}
