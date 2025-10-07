# Bike Factory
In this project, you will create a 3-Tiers Applications for the factory of bikes
that manufactures different types of bikes.<br><br>
A bike is identified by a serial number, make, model, color, speed, and made
date.<br><br>
The factory has mountain bikes and road bikes and needs to add a new type of
bike, check for a new one then design its blueprint showing its proper
features and functionalities.<br><br>
A mountain bike has its specific features, such as the suspension; it has three
types of suspension (front, rear, and front and rear). You need also to know what
the measurement of the height from ground is.<br><br>
When you check for a road bike, you need to know what the seat height is.<br><br>
The list of features is not exhaustive, you need to add one feature to each class.<br><br>

You must create three Layers:
1. Business Layer
2. Data Layer
3. Presentation Layer

## Part I. Business Layer
### Question 1: Enumerations
1. Create an enumeration named EnumColor, having the following colors Red, Blue, Dark.<br>
2. Create an enumeration named EnumBikeType, having the following types MountainBike,
RoadBike, Undefined.<br><br>

### Question 2: Interfaces
Create an interface named IMovable that has two signatures of operations:<br>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;• double GetMaxSpeed()<br>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;• void SpeedUp(double newSpeed)<br>
Create an interface named IPrintable that has the signature of operation:<br>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;• string GetState()<br><br>
### Question 3: Abstract Class
Create an abstract class Bike with the following attributes: serial number of the long type,
make of the string type, model of the string type, color of the EnumColor, type of the
EnumType, speed of the double type, and date of the Date type.<br><br>

**The Bike class implements the interface IMovable and has the following behaviors (methods):** <br>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;• The method double GetMaxSpeed() initializes the max speed of the Bike to 20. Make
this method virtual to allow it to be overridden by the subclasses of the base class Bike.<br>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;• The method void SpeedUp (double newSpeed) remains abstract.<br><br>
**The Bike class implements the interface IPrintable and has the following behavior (methods):** <br>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;• The method double GetState() returns the state of the object. Make this method virtual
to allow it to be overridden by the subclasses of the base class Bike.<br><br>
### Question 4: Inherited Classes
All mountain bikes and road bikes share common characteristics and behaviors.<br><br>
Create two subclasses MountainBike and RoadBike, which inherit from the Bike class:<br>
The RoadBike has an additional attribute of type double called seatHeight. The MountainBike has an additional attribute of type EnumSuspension called suspension and another of type
double called heightFromGround (the list is not exhaustive, add a new characteristic to each
class): <br>
1. Define the overloaded constructors and the properties in each subclass.
2. Override the method ToString() that returns a string representation of the object (its state).

### Question 5: Inherited Classes
All mountain bikes and road bikes share common behaviors (functionalities) that are
described in the base class Bike.<br><br>
Each subclass implements the abstract method SpeedUp(), as follows:<br>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;• In the class MountainBike and the class RoadBike, the overridden method
void SpeedUp (double newSpeed) must check, by using the method
double GetMaxSpeed (),
if the **(speed + new speed)** is lower than the maximum speed then the speed will be
changed as follows: **speed += newSpeed**, otherwise the speed remains not changed.

### Question 6: Inherited Classes
The class RoadBike overrides the virtual method GetMaxSpeed() of the base class, such as:
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;• The method GetMaxSpeed() initializes the max speed to 40
The class Mountain overrides the virtual method GetState() of the base class, such as:
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;• The method GetState() returns its state.
### Question 7: Encapsulation Class
Create a class named DataCollection that encapsulates the list of bikes and implements
the operations to:
1. Insert a bike into the list of bikes
2. Delete a bike from the list
3. Update a bike in the list
4. Search for a bike in the list
5. Get all bikes from the list
6. Get all mountain bikes from the list
7. Get all road bikes from the list
<br><br>
### Question 8: Class Diagram
1. Design the class diagram using visual studio 2022.
2. Design the classes then add the relationships between classes and identify the type of
relationship.

## Part II. Data Layer
Implementing a File Manager class.
Using the concept of the serialization, create a class named FileManager and
implement the two following operations:
• public static void Serialize(List<Bike> list)
• public static List<Bike> Deserialize()

## Part III. Presentation Layer
Using the business classes in the client side
Windows Forms Application
Create two Forms: Login Form and Main Form<br><br>
**Login Form** <br>
Create a Login Form to input the username and the password to get into the
production form if the username and the password are valid.<br><br>
**Main Form** <br>
Create a user-friendly graphic application. To effectively manage the stock of bikes, you must implement the following operations:<br>
1. Create a generic class: List<Bike> named <list of bikes>
2. Add the new bikes into the list of bikes
3. Search for a bike into the list of bikes by serial number.
4. Update a bike in the list of bikes.
5. Remove a bike from the list of bikes.
6. Write the list of bikes into an xml file.
7. Read the list of bikes from the xml file.
8. Display the list of bikes.
9. Display the list of mountain bikes.
10. Display the list of road bikes.
11. Test the speed of the bike. (speedup, to check if you cannot exceed the max speed)
12. Exit the application.
