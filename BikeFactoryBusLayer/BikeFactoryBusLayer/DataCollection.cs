using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BikeFactoryBusLayer
{
    public class DataCollection
    {
        private static List<Bike> listOfBikes = new List<Bike>();

        public static List<Bike> ListOfBikes
        {
            get { return listOfBikes; }

            set { listOfBikes = value; }
        }

        public static void Add(Bike newBike)
        {
            listOfBikes.Add(newBike);
        }

        public static void Remove(Bike newBike)
        {
            listOfBikes.Remove(newBike);
        }

        public static void RemoveAt(int currentIndex)
        {
            listOfBikes.RemoveAt(currentIndex);
        }

        public static void InsertAt(int currentIndex, Bike currentBike)
        {
            listOfBikes.Insert(currentIndex, currentBike);
        }

        public static void Clear() { }

        public static Bike Search(int key)
        {
            Bike foundBike = null;

            foreach (Bike currentBike in listOfBikes)
            {
                if (currentBike.SerialNum == key)
                {
                    foundBike = currentBike;

                }
            }
            return foundBike;
        }

        public static List<Bike> GetBikeList()
        {
            return listOfBikes;
        }

        public static List<MountainBike> GetMountainBikeList()
        {
            List<MountainBike> listOfMountainBike = new List<MountainBike>();

            foreach (Bike currentBike in listOfBikes)
            {
                if (currentBike is MountainBike)
                {
                    MountainBike currentMountainBike = new MountainBike();
                    currentMountainBike = (MountainBike)currentBike;
                    listOfMountainBike.Add(currentMountainBike);
                }
            }
            return listOfMountainBike;
        }

        public static List<RoadBike> GetRoadBikeList()
        {
            List<RoadBike> listOfRoadBike = new List<RoadBike>();

            foreach (Bike currentBike in listOfBikes)
            {
                if (currentBike is RoadBike)
                {
                    RoadBike currentRoadBike = new RoadBike();
                    currentRoadBike = (RoadBike)currentBike;
                    listOfRoadBike.Add(currentRoadBike);
                }
            }
            return listOfRoadBike;
        }
        public static List<ElectricBike> GetElectricBikeList()
        {
            List<ElectricBike> listOfElectricBike = new List<ElectricBike>();

            foreach (Bike currentBike in listOfBikes)
            {
                if (currentBike is ElectricBike)
                {
                    ElectricBike currentElectricBike = new ElectricBike();
                    currentElectricBike = (ElectricBike)currentBike;
                    listOfElectricBike.Add(currentElectricBike);
                }
            }
            return listOfElectricBike;
        }
    }
}
