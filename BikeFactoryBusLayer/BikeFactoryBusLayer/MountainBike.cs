using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BikeFactoryBusLayer
{
    public enum EnumSuspension
    {
        Front,
        Rear,
        FrontAndRear,
        UNDEFINED
    }
    public class MountainBike : Bike
    {
        private double heightFromGround;
        private double tireThickness;
        private EnumSuspension suspension;

        public double TireThickness
        {
            get { return this.tireThickness; }
            set { this.tireThickness = value; }
        }

        public double HeightFromGround
        {
            get { return this.heightFromGround; }
            set { this.heightFromGround = value; }
        }
        public EnumSuspension Suspension
        {
            get { return this.suspension; }
            set { this.suspension = value; }
        }

        public MountainBike() : base()
        {
            this.heightFromGround = 0;
            this.suspension = EnumSuspension.UNDEFINED;
            this.tireThickness = 0;
        }

        public MountainBike(long serialNum) : base(serialNum)
        {
            this.heightFromGround = 0;
            this.suspension = EnumSuspension.UNDEFINED;
            this.tireThickness = 0;
        }
        public MountainBike(long serialNum, string make) : base(serialNum, make)
        {
            this.heightFromGround = 0;
            this.suspension = EnumSuspension.UNDEFINED;
            this.tireThickness = 0;
        }
        public MountainBike(long serialNum, string make, EnumColor color) : base(serialNum, make, color)
        {
            this.heightFromGround = 0;
            this.suspension = EnumSuspension.UNDEFINED;
            this.tireThickness = 0;
        }

        public MountainBike(long serialNum, string make, EnumColor color, Date madeDate) : base(serialNum, make, color, madeDate)
        {
            this.heightFromGround = 0;
            this.suspension = EnumSuspension.UNDEFINED;
            this.tireThickness = 0;
        }

        public MountainBike(long serialNum, string make, EnumColor color, Date madeDate, string model) : base(serialNum, make, color, madeDate, model)
        {
            this.heightFromGround = 0;
            this.suspension = EnumSuspension.UNDEFINED;
            this.tireThickness = 0;
        }
        public MountainBike(long serialNum, string make, EnumColor color, Date madeDate, string model, int wheelsNum) : base(serialNum, make, color, madeDate, model, wheelsNum)
        {
            this.heightFromGround = 0;
            this.suspension = EnumSuspension.UNDEFINED;
            this.tireThickness = 0;
        }
        public MountainBike(long serialNum, string make, EnumColor color, Date madeDate, string model, int wheelsNum, double speed) : base(serialNum, make, color, madeDate, model, wheelsNum, speed)
        {
            this.heightFromGround = 0;
            this.suspension = EnumSuspension.UNDEFINED;
            this.tireThickness = 0;
        }
        public MountainBike(long serialNum, string make, EnumColor color, Date madeDate, string model, int wheelsNum, double speed, double price) : base(serialNum, make, color, madeDate, model, wheelsNum, speed, price)
        {
            this.heightFromGround = 0;
            this.suspension = EnumSuspension.UNDEFINED;
            this.tireThickness = 0;
        }
        public MountainBike(long serialNum, string make, EnumColor color, Date madeDate, string model, int wheelsNum, double speed, double price, EnumBikeType type) : base(serialNum, make, color, madeDate, model, wheelsNum, speed, price, type)
        {
            this.heightFromGround = 0;
            this.suspension = EnumSuspension.UNDEFINED;
            this.tireThickness = 0;
        }
        public MountainBike(long serialNum, string make, EnumColor color, Date madeDate, string model, int wheelsNum, double speed, double price, EnumBikeType type, double heightFromGround) : base(serialNum, make, color, madeDate, model, wheelsNum, speed, price, type)
        {
            this.heightFromGround = heightFromGround;
            this.suspension = EnumSuspension.UNDEFINED;
            this.tireThickness = 0;
        }
        public MountainBike(long serialNum, string make, EnumColor color, Date madeDate, string model, int wheelsNum, double speed, double price, double heightFromGround, EnumBikeType type, EnumSuspension suspension) : base(serialNum, make, color, madeDate, model, wheelsNum, speed, price, type)
        {
            this.heightFromGround = heightFromGround;
            this.suspension = suspension;
            this.tireThickness = 0;
        }
        public MountainBike(long serialNum, string make, EnumColor color, Date madeDate, string model, int wheelsNum, double speed, double price, double heightFromGround, EnumBikeType type, EnumSuspension suspension, double tireThickness) : base(serialNum, make, color, madeDate, model, wheelsNum, speed, price, type)
        {
            this.heightFromGround = heightFromGround;
            this.suspension = suspension;
            this.tireThickness = tireThickness;
        }
        public override string GetState()
        {
            return base.GetState() + " | Height from ground: " + this.heightFromGround + " | " + this.suspension + " | Tire thickness: " + this.tireThickness;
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
