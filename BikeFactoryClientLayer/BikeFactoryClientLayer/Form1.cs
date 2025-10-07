using BikeFactoryBusLayer;
using BikeFactoryDataLayer;
using System;
using System.Xml;
using System.Xml.Serialization;
namespace BikeFactoryClientLayer
{
    public partial class Form1 : Form
    {
        List<Bike>? listOfBikes = new List<Bike>();
        List<MountainBike>? listOfMBs = new List<MountainBike>();
        List<RoadBike>? listOfRBs = new List<RoadBike>();


        Bike currentBike;
        MountainBike currentMB;
        RoadBike currentRB;
        ElectricBike currentEB;
        Date currentMadeDate;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (EnumBikeType bike in Enum.GetValues(typeof(EnumBikeType)))
            {
                this.comboBoxType.Items.Add(bike);
            }
            this.comboBoxType.Text = Convert.ToString(EnumBikeType.UNDEFINED);

            foreach (EnumColor color in Enum.GetValues(typeof(EnumColor)))
            {
                this.comboBoxColor.Items.Add(color);
            }
            this.comboBoxColor.Text = Convert.ToString(EnumColor.UNDEFINED);

            foreach (EnumSuspension suspension in Enum.GetValues(typeof(EnumSuspension)))
            {
                this.comboBoxSuspension.Items.Add(suspension);
            }
            this.comboBoxSuspension.Text = Convert.ToString(EnumSuspension.UNDEFINED);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            long serialNumber;
            double speed, price;
            string? make, model;
            int currentMonth, currentDay, currentYear, wheels;

            try
            {
                currentMadeDate = new Date();

                EnumBikeType currentBikeType;
                Enum.TryParse(this.comboBoxType.Text, out currentBikeType);

                EnumColor currentColor;
                Enum.TryParse(this.comboBoxColor.Text, out currentColor);

                serialNumber = (long)Convert.ToInt32(this.textBoxSerialNumber.Text);
                speed = Convert.ToDouble(this.textBoxSpeed.Text);
                make = this.textBoxMake.Text;
                model = this.textBoxModel.Text;

                wheels = Convert.ToInt32(this.textBoxWheels.Text);
                price = Convert.ToDouble(this.textBoxPrice.Text);

                currentMonth = Convert.ToInt32(this.textBoxMonth.Text);
                currentDay = Convert.ToInt32(this.textBoxDay.Text);
                currentYear = Convert.ToInt32(this.textBoxYear.Text);
                currentMadeDate.Month = currentMonth;
                currentMadeDate.Day = currentDay;
                currentMadeDate.Year = currentYear;

                if (currentBikeType == EnumBikeType.RoadBike)
                {
                    currentRB = new RoadBike();
                    currentRB.Type = currentBikeType;
                    currentRB.SerialNum = serialNumber;
                    currentRB.Speed = speed;
                    currentRB.Make = make;
                    currentRB.Color = currentColor;
                    currentRB.MadeDate = currentMadeDate;
                    currentRB.Price = price;
                    currentRB.WheelsNum = wheels;
                    currentRB.Model = model;

                    try
                    {
                        currentRB.SeatHeight = Convert.ToDouble(this.textBoxSeatHeight.Text);
                        currentRB.SeatWidth = Convert.ToDouble(this.textBoxSeatWidth.Text);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }

                    if (DataCollection.GetBikeList() != null)
                    {
                        DataCollection.Add(currentRB);
                    }
                }
                else if (currentBikeType == EnumBikeType.MountainBike)
                {
                    currentMB = new MountainBike();
                    currentMB.Type = currentBikeType;
                    currentMB.SerialNum = serialNumber;
                    currentMB.Speed = speed;
                    currentMB.Make = make;
                    currentMB.Color = currentColor;
                    currentMB.MadeDate = currentMadeDate;
                    currentMB.Price = price;
                    currentMB.WheelsNum = wheels;
                    currentMB.Model = model;

                    EnumSuspension suspension;
                    Enum.TryParse(this.comboBoxSuspension.Text, out suspension);

                    try
                    {
                        currentMB.Suspension = suspension;
                        currentMB.HeightFromGround = Convert.ToDouble(this.textBoxGroundHeight.Text);
                        currentMB.TireThickness = Convert.ToDouble(this.textBoxTireThickness.Text);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }

                    if (DataCollection.GetBikeList() != null)
                    {
                        DataCollection.Add(currentMB);
                    }
                }
                else if (currentBikeType == EnumBikeType.ElectricBike)
                {
                    currentEB = new ElectricBike();
                    currentEB.Type = currentBikeType;
                    currentEB.SerialNum = serialNumber;
                    currentEB.Speed = speed;
                    currentEB.Make = make;
                    currentEB.Color = currentColor;
                    currentEB.MadeDate = currentMadeDate;
                    currentEB.Price = price;
                    currentEB.WheelsNum = wheels;
                    currentEB.Model = model;

                    try
                    {
                        currentEB.BatteryPower = Convert.ToInt32(this.textBoxBatteryPower.Text);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }

                    if (DataCollection.GetBikeList() != null)
                    {
                        DataCollection.Add(currentEB);
                    }
                }
                else
                {
                    MessageBox.Show("You cannot add an undefined bike. Please select a bike Type.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n \t You must input valid data");
                this.textBoxSerialNumber.Focus();
            }

            this.buttonAdd.Enabled = false;
        }

        private void buttonPrint_Click(object sender, EventArgs e)
        {
            this.listBoxBikes.Items.Clear();

            if (DataCollection.GetBikeList() != null && DataCollection.GetBikeList().Count > 0 && this.listBoxBikes.Items.Count == 0)
            {
                foreach (Bike currentBike in DataCollection.GetBikeList())
                {
                    if (currentBike is RoadBike)
                    {
                        currentRB = (RoadBike)currentBike;
                        this.listBoxBikes.Items.Add(currentRB.GetState());
                    }
                    else if (currentBike is MountainBike)
                    {
                        currentMB = (MountainBike)currentBike;
                        this.listBoxBikes.Items.Add(currentMB.GetState());
                    }
                    else if (currentBike is ElectricBike)
                    {
                        currentEB = (ElectricBike)currentBike;
                        this.listBoxBikes.Items.Add(currentEB.GetState());
                    }
                }
            }
            else
            {
                MessageBox.Show("The list of bikes is already printed in the list box or the list of bikes in memory is empty...");
            }
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            this.comboBoxType.Text = EnumBikeType.UNDEFINED.ToString();
            this.comboBoxColor.Text = EnumColor.UNDEFINED.ToString();
            this.comboBoxSuspension.Text = EnumSuspension.UNDEFINED.ToString();

            this.textBoxSerialNumber.Text = string.Empty;
            this.textBoxMake.Text = string.Empty;
            this.textBoxModel.Text = string.Empty;
            this.textBoxGroundHeight.Text = string.Empty;
            this.textBoxSerialNumber.Text = string.Empty;
            this.textBoxSpeed.Text = string.Empty;
            this.textBoxDay.Text = string.Empty;
            this.textBoxMonth.Text = string.Empty;
            this.textBoxYear.Text = string.Empty;
            this.textBoxPrice.Text = string.Empty;
            this.textBoxWheels.Text = string.Empty;
            this.textBoxSeatHeight.Text = string.Empty;
            this.textBoxBatteryPower.Text = string.Empty;
            this.textBoxSeatWidth.Text = string.Empty;
            this.textBoxTireThickness.Text = string.Empty;
            this.numericUpDownNewSpeed.Value = 0;

            this.textBoxGroundHeight.Enabled = false;
            this.textBoxSeatHeight.Enabled = false;
            this.comboBoxSuspension.Enabled = false;
            this.textBoxTireThickness.Enabled = false;
            this.textBoxSeatWidth.Enabled = false;
            this.textBoxBatteryPower.Enabled = false;

            this.listBoxBikes.Items.Clear();
            this.buttonAdd.Enabled = true;
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Application written by Noah Dalbah (2333960) and Melinda Tran (2231346)", "Event Programming with C#", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            bool found = false;
            Bike bikeToSearch = null;

            RoadBike currentRB;
            MountainBike currentMB;
            ElectricBike currentEB;

            if (DataCollection.GetBikeList != null)
            {
                foreach (Bike currentBike in DataCollection.GetBikeList())
                {
                    if (currentBike.SerialNum == (long)Convert.ToInt32(this.textBoxSerialNumber.Text))
                    {
                        found = true;
                        bikeToSearch = currentBike;
                        break;
                    }
                }
            }

            if (found)
            {
                if (bikeToSearch.Type == EnumBikeType.RoadBike)
                {
                    currentRB = (RoadBike)bikeToSearch;
                    MessageBox.Show("Road bike found..." + currentRB.GetState(), "Event Programming with C#", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.listBoxBikes.Items.Add(currentRB.GetState());
                }
                else if (bikeToSearch.Type == EnumBikeType.ElectricBike)
                {
                    currentEB = (ElectricBike)bikeToSearch;
                    MessageBox.Show("Electric bike found..." + currentEB.GetState(), "Event Programming with C#", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.listBoxBikes.Items.Add(currentEB.GetState());
                }
                else if (bikeToSearch.Type == EnumBikeType.MountainBike)
                {
                    currentMB = (MountainBike)bikeToSearch;
                    MessageBox.Show("Mountain bike found..." + currentMB.GetState(), "Event Programming with C#", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.listBoxBikes.Items.Add(currentMB.GetState());
                }
            }
            else
            {
                MessageBox.Show("Bike not found...", "Event Programming with C#", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        int currentIndex = -1;
        private void listBoxBikes_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentIndex = this.listBoxBikes.SelectedIndex;
            EnumBikeType currentBikeType;

            this.listOfBikes = DataCollection.GetBikeList();
            if (this.listOfBikes != null)
            {
                if (currentIndex < 0 || currentIndex >= DataCollection.ListOfBikes.Count)
                {
                    MessageBox.Show("Please select a bike from the list box.");
                    return;
                }
                currentBikeType = this.listOfBikes[currentIndex].Type;
                this.comboBoxType.Text = Convert.ToString(currentBikeType);

                if (currentIndex >= 0 && currentBikeType == EnumBikeType.RoadBike)
                {
                    RoadBike currentRB = new RoadBike();
                    currentRB = (RoadBike)this.listOfBikes[currentIndex];

                    this.textBoxSerialNumber.Text = currentRB.SerialNum.ToString();
                    this.textBoxMake.Text = currentRB.Make;
                    this.textBoxModel.Text = currentRB.Model;
                    this.textBoxSeatHeight.Text = currentRB.SeatHeight.ToString();
                    this.textBoxSpeed.Text = currentRB.Speed.ToString();
                    this.textBoxPrice.Text = currentRB.Price.ToString();
                    this.textBoxWheels.Text = currentRB.WheelsNum.ToString();

                    this.comboBoxColor.Text = currentRB.Color.ToString();

                    this.textBoxMonth.Text = currentRB.MadeDate.Month.ToString();
                    this.textBoxDay.Text = currentRB.MadeDate.Day.ToString();
                    this.textBoxYear.Text = currentRB.MadeDate.Year.ToString();

                    this.textBoxSeatWidth.Text = currentRB.SeatWidth.ToString();

                }
                else if (currentIndex >= 0 && currentBikeType == EnumBikeType.MountainBike)
                {
                    MountainBike currentMB = new MountainBike();
                    currentMB = (MountainBike)this.listOfBikes[currentIndex];

                    this.textBoxSerialNumber.Text = currentMB.SerialNum.ToString();
                    this.textBoxMake.Text = currentMB.Make;
                    this.textBoxModel.Text = currentMB.Model;
                    this.textBoxSpeed.Text = currentMB.Speed.ToString();
                    this.textBoxPrice.Text = currentMB.Price.ToString();
                    this.textBoxWheels.Text = currentMB.WheelsNum.ToString();

                    this.comboBoxColor.Text = currentMB.Color.ToString();

                    this.textBoxMonth.Text = currentMB.MadeDate.Month.ToString();
                    this.textBoxDay.Text = currentMB.MadeDate.Day.ToString();
                    this.textBoxYear.Text = currentMB.MadeDate.Year.ToString();

                    this.textBoxGroundHeight.Text = currentMB.HeightFromGround.ToString();
                    this.comboBoxSuspension.Text = currentMB.Suspension.ToString();
                    this.textBoxTireThickness.Text = currentMB.TireThickness.ToString();
                }
                else if (currentIndex >= 0 && currentBikeType == EnumBikeType.ElectricBike)
                {
                    ElectricBike currentEB = new ElectricBike();
                    currentEB = (ElectricBike)this.listOfBikes[currentIndex];

                    this.textBoxSerialNumber.Text = currentEB.SerialNum.ToString();
                    this.textBoxMake.Text = currentEB.Make;
                    this.textBoxModel.Text = currentEB.Model;
                    this.textBoxSpeed.Text = currentEB.Speed.ToString();
                    this.textBoxPrice.Text = currentEB.Price.ToString();
                    this.textBoxWheels.Text = currentEB.WheelsNum.ToString();

                    this.comboBoxColor.Text = currentEB.Color.ToString();

                    this.textBoxMonth.Text = currentEB.MadeDate.Month.ToString();
                    this.textBoxDay.Text = currentEB.MadeDate.Day.ToString();
                    this.textBoxYear.Text = currentEB.MadeDate.Year.ToString();

                    this.textBoxBatteryPower.Text = currentEB.BatteryPower.ToString();
                }
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            EnumBikeType currentBikeType;
            Enum.TryParse(this.comboBoxType.Text, out currentBikeType);

            if (currentIndex < 0 || currentIndex >= DataCollection.ListOfBikes.Count)
            {
                MessageBox.Show("Choose from the list box the bike to update.");
                return;
            }

            if (DataCollection.ListOfBikes != null)
            {
                currentBikeType = DataCollection.ListOfBikes[currentIndex].Type;
            }

            if (currentIndex >= 0 && listOfBikes != null)
            {
                if (currentBikeType == EnumBikeType.RoadBike)
                {
                    if (currentIndex < 0 || currentIndex >= DataCollection.ListOfBikes.Count)
                    {
                        MessageBox.Show("Choose from the list box the bike to update.");
                        return;
                    }
                    RoadBike currentRB = new RoadBike();

                    currentRB.Type = currentBikeType;
                    currentRB.SerialNum = (long)Convert.ToInt32(this.textBoxSerialNumber.Text);
                    currentRB.Speed = Convert.ToDouble(this.textBoxSpeed.Text);
                    currentRB.Make = this.textBoxMake.Text;
                    currentRB.Model = this.textBoxModel.Text;
                    currentRB.Price = Convert.ToDouble(this.textBoxPrice.Text);
                    currentRB.WheelsNum = Convert.ToInt32(this.textBoxWheels.Text);

                    EnumColor currentColor;
                    Enum.TryParse(this.comboBoxColor.Text, out currentColor);
                    currentRB.Color = currentColor;

                    Date currentDate = new Date();
                    currentDate.Month = Convert.ToInt32(this.textBoxMonth.Text);
                    currentDate.Day = Convert.ToInt32(this.textBoxDay.Text);
                    currentDate.Year = Convert.ToInt32(this.textBoxYear.Text);
                    currentRB.MadeDate = currentDate;

                    currentRB.SeatHeight = Convert.ToDouble(this.textBoxSeatHeight.Text);

                    DataCollection.RemoveAt(currentIndex);
                    DataCollection.InsertAt(currentIndex, currentRB);
                }
                else if (currentBikeType == EnumBikeType.MountainBike)
                {
                    MountainBike currentMB = new MountainBike();

                    currentMB.Type = currentBikeType;
                    currentMB.SerialNum = (long)Convert.ToInt32(this.textBoxSerialNumber.Text);
                    currentMB.Speed = Convert.ToDouble(this.textBoxSpeed.Text);
                    currentMB.Make = this.textBoxMake.Text;
                    currentMB.Model = this.textBoxModel.Text;
                    currentMB.Price = Convert.ToDouble(this.textBoxPrice.Text);
                    currentMB.WheelsNum = Convert.ToInt32(this.textBoxWheels.Text);

                    EnumColor currentColor;
                    Enum.TryParse(this.comboBoxColor.Text, out currentColor);
                    currentMB.Color = currentColor;

                    Date currentDate = new Date();
                    currentDate.Month = Convert.ToInt32(this.textBoxMonth.Text);
                    currentDate.Day = Convert.ToInt32(this.textBoxDay.Text);
                    currentDate.Year = Convert.ToInt32(this.textBoxYear.Text);
                    currentMB.MadeDate = currentDate;

                    EnumSuspension currentSuspension;
                    Enum.TryParse(this.comboBoxSuspension.Text, out currentSuspension);
                    currentMB.Suspension = currentSuspension;

                    currentMB.HeightFromGround = Convert.ToDouble(this.textBoxGroundHeight.Text);

                    DataCollection.RemoveAt(currentIndex);
                    DataCollection.InsertAt(currentIndex, currentMB);
                }
                else if (currentBikeType == EnumBikeType.ElectricBike)
                {
                    ElectricBike currentEB = new ElectricBike();

                    currentEB.Type = currentBikeType;
                    currentEB.SerialNum = (long)Convert.ToInt32(this.textBoxSerialNumber.Text);
                    currentEB.Speed = Convert.ToDouble(this.textBoxSpeed.Text);
                    currentEB.Make = this.textBoxMake.Text;
                    currentEB.Model = this.textBoxModel.Text;
                    currentEB.Price = Convert.ToDouble(this.textBoxPrice.Text);
                    currentEB.WheelsNum = Convert.ToInt32(this.textBoxWheels.Text);

                    EnumColor currentColor;
                    Enum.TryParse(this.comboBoxColor.Text, out currentColor);
                    currentEB.Color = currentColor;

                    Date currentDate = new Date();
                    currentDate.Month = Convert.ToInt32(this.textBoxMonth.Text);
                    currentDate.Day = Convert.ToInt32(this.textBoxDay.Text);
                    currentDate.Year = Convert.ToInt32(this.textBoxYear.Text);
                    currentEB.MadeDate = currentDate;

                    currentEB.BatteryPower = Convert.ToInt32(this.textBoxBatteryPower.Text);

                    DataCollection.RemoveAt(currentIndex);
                    DataCollection.InsertAt(currentIndex, currentEB);
                }
                else
                {
                    MessageBox.Show("Choose from the list box the bike to UPDATE");
                }

                this.listBoxBikes.Items.Clear();
            }
        }

        private void buttonRemove_Click(object sender, EventArgs e)
        {
            if (currentIndex >= 0 && this.listOfBikes != null)
            {
                DataCollection.ListOfBikes.RemoveAt(currentIndex);
            }
            else
            {
                MessageBox.Show("Choose from the list box the item to REMOVE");
            }

            this.listBoxBikes.Items.Clear();
        }

        private void buttonWrite_Click(object sender, EventArgs e)
        {
            if (DataCollection.ListOfBikes != null)
            {
                FileManager.Serialize(DataCollection.ListOfBikes);
            }
        }

        private void buttonRead_Click(object sender, EventArgs e)
        {
            this.listOfBikes.Clear();

            DataCollection.ListOfBikes = FileManager.Deserialize();
            if ((DataCollection.ListOfBikes = FileManager.Deserialize()) != null)
            {
                foreach (Bike bike in DataCollection.ListOfBikes)
                {
                    if (bike is RoadBike)
                    {
                        currentRB = (RoadBike)bike;
                        this.listBoxBikes.Items.Add(currentRB.GetState());
                    }
                    else if (bike is MountainBike)
                    {
                        currentMB = (MountainBike)bike;
                        this.listBoxBikes.Items.Add(currentMB.GetState());
                    }
                    else if (bike is ElectricBike)
                    {
                        currentEB = (ElectricBike)bike;
                        this.listBoxBikes.Items.Add(currentEB.GetState());
                    }
                }
            }
        }

        private void comboBoxType_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnumBikeType currentBikeType;
            Enum.TryParse(this.comboBoxType.Text, out currentBikeType);

            if (currentBikeType == EnumBikeType.RoadBike)
            {
                this.textBoxSeatHeight.Enabled = true;
                this.textBoxSeatWidth.Enabled = true;
                this.textBoxGroundHeight.Enabled = false;
                this.comboBoxSuspension.Enabled = false;
                this.textBoxTireThickness.Enabled = false;
                this.textBoxBatteryPower.Enabled = false;
            }
            else if (currentBikeType == EnumBikeType.MountainBike)
            {
                this.textBoxSeatHeight.Enabled = false;
                this.textBoxSeatWidth.Enabled = false;
                this.textBoxGroundHeight.Enabled = true;
                this.comboBoxSuspension.Enabled = true;
                this.textBoxTireThickness.Enabled = true;
                this.textBoxBatteryPower.Enabled = false;
            }
            else if (currentBikeType == EnumBikeType.ElectricBike)
            {
                this.textBoxSeatHeight.Enabled = false;
                this.textBoxSeatWidth.Enabled = false;
                this.textBoxGroundHeight.Enabled = false;
                this.comboBoxSuspension.Enabled = false;
                this.textBoxTireThickness.Enabled = false;
                this.textBoxBatteryPower.Enabled = true;
            }
            else
            {
                this.textBoxSeatHeight.Enabled = false;
                this.textBoxSeatWidth.Enabled = false;
                this.textBoxGroundHeight.Enabled = false;
                this.comboBoxSuspension.Enabled = false;
                this.textBoxTireThickness.Enabled = false;
                this.textBoxBatteryPower.Enabled = false;
            }
        }

        private void buttonPrintMB_Click(object sender, EventArgs e)
        {
            this.listBoxBikes.Items.Clear();

            if (DataCollection.GetMountainBikeList() != null && DataCollection.GetMountainBikeList().Count > 0 && this.listBoxBikes.Items.Count == 0)
            {
                foreach (Bike currentBike in DataCollection.GetMountainBikeList())
                {
                    if (currentBike is MountainBike)
                    {
                        currentMB = (MountainBike)currentBike;
                        this.listBoxBikes.Items.Add(currentMB.GetState());
                    }
                }
            }
            else
            {
                MessageBox.Show("The list of mountain bikes is already printed in the list box or the list of mountain bikes in memory is empty...");
            }
        }

        private void buttonPrintRB_Click(object sender, EventArgs e)
        {
            this.listBoxBikes.Items.Clear();

            if (DataCollection.GetRoadBikeList() != null && DataCollection.GetRoadBikeList().Count > 0 && this.listBoxBikes.Items.Count == 0)
            {
                foreach (Bike currentBike in DataCollection.GetRoadBikeList())
                {
                    if (currentBike is RoadBike)
                    {
                        currentRB = (RoadBike)currentBike;
                        this.listBoxBikes.Items.Add(currentRB.GetState());
                    }
                }
            }
            else
            {
                MessageBox.Show("The list of road bikes is already printed in the list box or the list of road bikes in memory is empty...");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }


        private void buttonPrintEB_Click_1(object sender, EventArgs e)
        {
            this.listBoxBikes.Items.Clear();
            if (DataCollection.GetElectricBikeList() != null && DataCollection.GetElectricBikeList().Count > 0 && this.listBoxBikes.Items.Count == 0)
            {
                foreach (Bike currentBike in DataCollection.GetElectricBikeList())
                {
                    if (currentBike is ElectricBike)
                    {
                        currentEB = (ElectricBike)currentBike;
                        this.listBoxBikes.Items.Add(currentEB.GetState());
                    }
                }
            }
            else
            {
                MessageBox.Show("The list of electric bikes is already printed in the list box or the list of electric bikes in memory is empty...");
            }
        }

        private void buttonTest_Click_1(object sender, EventArgs e)
        {
            double newSpeed = Convert.ToDouble(numericUpDownNewSpeed.Value);
            EnumBikeType currentBikeType;
            Enum.TryParse(this.comboBoxType.Text, out currentBikeType);

            if (currentIndex >= 0 && listOfBikes != null)
            {
                listOfBikes[currentIndex].SpeedUp(newSpeed);
                listBoxBikes_SelectedIndexChanged(sender, e);


            }
            double totalSpeed = newSpeed + Convert.ToDouble(textBoxSpeed.Text);
            if (currentBikeType == EnumBikeType.RoadBike && totalSpeed >= (double)currentRB.GetMaxSpeed())
            {
                MessageBox.Show("The maximum speed of 40km/hr cannot be exceeded.", "Warning!");
            }

            if ((currentBikeType == EnumBikeType.MountainBike || currentBikeType == EnumBikeType.ElectricBike) && totalSpeed >= (double)currentMB.GetMaxSpeed())
            {
                MessageBox.Show("The maximum speed of 20km/hr cannot be exceeded.", "Warning!");
            }
        }
    }
}
