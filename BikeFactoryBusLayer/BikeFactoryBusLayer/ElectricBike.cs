using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BikeFactoryBusLayer
{
    public class ElectricBike : Bike
    {
        private int batteryPower;

        public int BatteryPower
        {
            get { return this.batteryPower; }
            set { this.batteryPower = value; }
        }
        public ElectricBike() : base()
        {
            this.batteryPower = 0;
        }
        public ElectricBike(long serialNum) : base(serialNum)
        {
            this.batteryPower = 0;
        }
        public ElectricBike(long serialNum, string make) : base(serialNum, make)
        {
            this.batteryPower = 0;

        }
        public ElectricBike(long serialNum, string make, EnumColor color) : base(serialNum, make, color)
        {
            this.batteryPower = 0;

        }
        public ElectricBike(long serialNum, string make, EnumColor color, Date madeDate) : base(serialNum, make, color, madeDate)
        {
            this.batteryPower = 0;

        }
        public ElectricBike(long serialNum, string make, EnumColor color, Date madeDate, string model) : base(serialNum, make, color, madeDate, model)
        {
            this.batteryPower = 0;
        }
        public ElectricBike(long serialNum, string make, EnumColor color, Date madeDate, string model, int wheelsNum) : base(serialNum, make, color, madeDate, model, wheelsNum)
        {
            this.batteryPower = 0;
        }
        public ElectricBike(long serialNum, string make, EnumColor color, Date madeDate, string model, int wheelsNum, double speed) : base(serialNum, make, color, madeDate, model, wheelsNum, speed)
        {
            this.batteryPower = 0;
        }
        public ElectricBike(long serialNum, string make, EnumColor color, Date madeDate, string model, int wheelsNum, double speed, double price, EnumBikeType type) : base(serialNum, make, color, madeDate, model, wheelsNum, speed, price, type)
        {
            this.batteryPower = 0;
        }
        public ElectricBike(long serialNum, string make, EnumColor color, Date madeDate, string model, int wheelsNum, double speed, double price, EnumBikeType type, int batteryPower) : base(serialNum, make, color, madeDate, model, wheelsNum, speed, price, type)
        {
            this.batteryPower = batteryPower;
        }
        public override string GetState()
        {
            return base.GetState() + " | Battery power: " + this.batteryPower;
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
