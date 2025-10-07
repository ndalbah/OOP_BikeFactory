using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
namespace BikeFactoryBusLayer
{
    public enum EnumBikeType
    {
        MountainBike,
        RoadBike,
        ElectricBike,
        UNDEFINED
    }

    [XmlInclude(typeof(MountainBike))]
    [XmlInclude(typeof(RoadBike))]
    [XmlInclude(typeof(ElectricBike))]

    public abstract class Bike : IPrintable, IMovable
    {
        private long serialNum;
        private string make;
        private string model;
        private int wheelsNum;
        private double speed;
        private double price;
        private EnumBikeType type;
        private EnumColor color;
        private Date madeDate;

        public long SerialNum
        {
            get { return this.serialNum; }
            set { this.serialNum = value; }
        }

        public string Make
        {
            get { return this.make; }
            set { this.make = value; }
        }

        public string Model
        {
            get { return this.model; }
            set { this.model = value; }
        }

        public int WheelsNum
        {
            get { return this.wheelsNum; }
            set { this.wheelsNum = value; }
        }
        public double Price
        {
            get { return this.price; }
            set { this.price = value; }
        }
        public double Speed
        {
            get { return this.speed; }
            set { this.speed = value; }
        }
        public EnumBikeType Type
        {
            get { return this.type; }
            set { this.type = value; }
        }
        public EnumColor Color
        {
            get { return this.color; }
            set { this.color = value; }
        }
        public Date MadeDate
        {
            get { return this.madeDate; }
            set { this.madeDate = value; }
        }
        public Bike()
        {
            this.serialNum = 0;
            this.make = "UNDEFINED";
            this.color = EnumColor.UNDEFINED;
            this.type = EnumBikeType.UNDEFINED;
            this.madeDate = new Date();
            this.model = "UNDEFINED";
            this.wheelsNum = 0;
            this.speed = 0;
            this.price = 0;
        }
        public Bike(long serialNum)
        {
            this.serialNum = serialNum;
            this.make = "UNDEFINED";
            this.type = EnumBikeType.UNDEFINED;
            this.color = EnumColor.UNDEFINED;
            this.madeDate = new Date();
            this.model = "UNDEFINED";
            this.wheelsNum = 0;
            this.speed = 0;
            this.price = 0;
        }
        public Bike(long serialNum, string make)
        {
            this.serialNum = serialNum;
            this.make = make;
            this.type = EnumBikeType.UNDEFINED;
            this.color = EnumColor.UNDEFINED;
            this.madeDate = new Date();
            this.model = "UNDEFINED";
            this.wheelsNum = 0;
            this.speed = 0;
            this.price = 0;
        }
        public Bike(long serialNum, string make, EnumColor color)
        {
            this.serialNum = serialNum;
            this.make = make;
            this.color = color;
            this.madeDate = new Date();
            this.model = "UNDEFINED";
            this.wheelsNum = 0;
            this.speed = 0;
            this.price = 0;
            this.type = EnumBikeType.UNDEFINED;
        }

        public Bike(long serialNum, string make, EnumColor color, Date madeDate)
        {
            this.serialNum = serialNum;
            this.make = make;
            this.color = color;
            this.madeDate = madeDate;
            this.model = "UNDEFINED";
            this.wheelsNum = 0;
            this.speed = 0;
            this.price = 0;
            this.type = EnumBikeType.UNDEFINED;
        }

        public Bike(long serialNum, string make, EnumColor color, Date madeDate, string model)
        {
            this.serialNum = serialNum;
            this.make = make;
            this.color = color;
            this.madeDate = madeDate;
            this.model = model;
            this.wheelsNum = 0;
            this.speed = 0;
            this.price = 0;
            this.type = EnumBikeType.UNDEFINED;
        }
        public Bike(long serialNum, string make, EnumColor color, Date madeDate, string model, int wheelsNum)
        {
            this.serialNum = serialNum;
            this.make = make;
            this.color = color;
            this.madeDate = madeDate;
            this.model = model;
            this.wheelsNum = wheelsNum;
            this.speed = 0;
            this.price = 0;
            this.type = EnumBikeType.UNDEFINED;
        }
        public Bike(long serialNum, string make, EnumColor color, Date madeDate, string model, int wheelsNum, double speed)
        {
            this.serialNum = serialNum;
            this.make = make;
            this.color = color;
            this.madeDate = madeDate;
            this.model = model;
            this.wheelsNum = wheelsNum;
            this.speed = speed;
            this.price = 0;
            this.type = EnumBikeType.UNDEFINED;
        }
        public Bike(long serialNum, string make, EnumColor color, Date madeDate, string model, int wheelsNum, double speed, double price)
        {
            this.serialNum = serialNum;
            this.make = make;
            this.color = color;
            this.madeDate = madeDate;
            this.model = model;
            this.wheelsNum = wheelsNum;
            this.speed = speed;
            this.price = price;
            this.type = EnumBikeType.UNDEFINED;
        }
        public Bike(long serialNum, string make, EnumColor color, Date madeDate, string model, int wheelsNum, double speed, double price, EnumBikeType type)
        {
            this.serialNum = serialNum;
            this.make = make;
            this.color = color;
            this.madeDate = madeDate;
            this.model = model;
            this.wheelsNum = wheelsNum;
            this.speed = speed;
            this.price = price;
            this.type = type;
        }
        public override string ToString()
        {
            string state;
            state = this.serialNum + " | " + this.type + " | " + this.make + "  |  " + this.color + " | " + this.madeDate.GetDateState() + " | " + this.model + " | " + this.wheelsNum + " | " + this.speed
            + " | " + this.price;
            return state;
        }
        public virtual String GetState()
        {
            string state;
            state = this.serialNum + " | " + this.type + " | " + this.make + " | " + this.color + " | " + this.madeDate.GetDateState() + " | " + this.model + " | Number of wheels: " + this.wheelsNum + " | Speed: " + this.speed
            + " | Price: " + this.price;
            return state;
        }
        public virtual double GetMaxSpeed()
        {
            return 20;
        }
        public abstract void SpeedUp(double newSpeed);
    }
}
