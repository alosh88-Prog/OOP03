//using System.Timers;

//Method Overloading:
//1.Having multiple methods with the same name but different parameters.
//2.It happens in the same class.
//3.It is an example of Compile-Time Polymorphism.


//Method Overriding:
//1.A child class provides a new implementation of a method inherited from the parent class.
//2.It requires virtual in the parent and override in the child.
//3. It is an example of Runtime Polymorphism.



//B) 

//Static Binding:
//1.The method call is resolved at compile time.
//2. It is used with method overloading.


//Dynamic Binding:
//1.The method call is resolved at runtime.
//2. It is used with virtual and overridden methods.






//Q2


//The sealed keyword prevents other classes from inheriting from that class

//B) 

//1.Sealed Class: Prevents inheritance from the class
//2.Sealed Method: Prevents further overriding of an overridden method in derived classes


//C) 
//No, a sealed method cannot be overridden again because the sealed keyword prevents further overriding







//    ```csharp
//using System;

//// ==========================================
//// 1. DELIVERY ADDRESS STRUCT
//// ==========================================

//public struct DeliveryAddress
//{
//    public string City;
//    public string Street;
//    public int BuildingNumber;

//    public DeliveryAddress(string city, string street, int buildingNumber)
//    {
//        City = city;
//        Street = street;
//        BuildingNumber = buildingNumber;
//    }

//    public string GetFullAddress()
//    {
//        return BuildingNumber + " " + Street + ", " + City;
//    }
//}


//// ==========================================
//// 2. DRIVER CLASS
//// ==========================================

//public class Driver
//{
//    public int DriverId { get; set; }

//    public string FullName { get; set; }

//    public string PhoneNumber { get; set; }

//    public Driver(int driverId, string fullName, string phoneNumber)
//    {
//        DriverId = driverId;
//        FullName = fullName;
//        PhoneNumber = phoneNumber;
//    }
//}


//// ==========================================
//// 3. SHIPMENT BASE CLASS
//// ==========================================

//public class Shipment
//{
//    private readonly string _trackingCode;

//    private string _description;
//    private double _weight;
//    private decimal _deliveryFee;

//    private DeliveryAddress _destination;

//    public string TrackingCode
//    {
//        get { return _trackingCode; }
//    }

//    public string Description
//    {
//        get { return _description; }

//        set
//        {
//            if (!string.IsNullOrWhiteSpace(value))
//                _description = value;
//        }
//    }

//    public double Weight
//    {
//        get { return _weight; }

//        set
//        {
//            if (value > 0)
//                _weight = value;
//        }
//    }

//    public decimal DeliveryFee
//    {
//        get { return _deliveryFee; }

//        private set
//        {
//            if (value > 0)
//                _deliveryFee = value;
//        }
//    }

//    public DeliveryAddress Destination
//    {
//        get { return _destination; }
//        set { _destination = value; }
//    }

//    // Virtual Property

//    public virtual decimal EstimatedCost
//    {
//        get
//        {
//            return DeliveryFee + ((decimal)Weight * 5);
//        }
//    }

//    // Constructor 1

//    public Shipment(string trackingCode)
//    {
//        if (string.IsNullOrWhiteSpace(trackingCode))
//            throw new ArgumentException("Invalid Tracking Code");

//        _trackingCode = trackingCode;
//        _description = "Unknown";
//        _weight = 1;
//        _deliveryFee = 50;
//        _destination = default;
//    }

//    // Constructor 2

//    public Shipment(
//        string trackingCode,
//        string description,
//        double weight,
//        decimal deliveryFee,
//        DeliveryAddress destination)
//    {
//        if (string.IsNullOrWhiteSpace(trackingCode))
//            throw new ArgumentException("Invalid Tracking Code");

//        if (string.IsNullOrWhiteSpace(description))
//            throw new ArgumentException("Invalid Description");

//        if (weight <= 0)
//            throw new ArgumentException("Invalid Weight");

//        if (deliveryFee <= 0)
//            throw new ArgumentException("Invalid Delivery Fee");

//        _trackingCode = trackingCode;
//        _description = description;
//        _weight = weight;
//        _deliveryFee = deliveryFee;
//        _destination = destination;
//    }

//    // Update Delivery Fee

//    public void UpdateDeliveryFee(decimal newFee)
//    {
//        if (newFee > 0)
//            DeliveryFee = newFee;
//    }

//    // Method Overloading 1

//    public void UpdateWeight(double newWeight)
//    {
//        if (newWeight > 0)
//            Weight = newWeight;
//    }

//    // Method Overloading 2

//    public void UpdateWeight(double newWeight, double extraPackingWeight)
//    {
//        if (newWeight > 0 && extraPackingWeight >= 0)
//            Weight = newWeight + extraPackingWeight;
//    }

//    // Virtual Method

//    public virtual void PrintShipment()
//    {
//        Console.WriteLine("Tracking Code : " + TrackingCode);
//        Console.WriteLine("Description   : " + Description);
//        Console.WriteLine("Weight        : " + Weight + " KG");
//        Console.WriteLine("Delivery Fee  : " + DeliveryFee + " EGP");
//        Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
//    }
//}


//// ==========================================
//// 4. STANDARD SHIPMENT
//// ==========================================

//public class StandardShipment : Shipment
//{
//    public StandardShipment(
//        string trackingCode,
//        string description,
//        double weight,
//        decimal deliveryFee,
//        DeliveryAddress destination)

//        : base(trackingCode, description, weight, deliveryFee, destination)
//    {
//    }

//    public override void PrintShipment()
//    {
//        Console.WriteLine("\nStandard Shipment");

//        base.PrintShipment();
//    }
//}


//// ==========================================
//// 5. EXPRESS SHIPMENT
//// ==========================================

//public class ExpressShipment : Shipment
//{
//    public decimal ExtraFee { get; set; }

//    public ExpressShipment(
//        string trackingCode,
//        string description,
//        double weight,
//        decimal deliveryFee,
//        DeliveryAddress destination,
//        decimal extraFee)

//        : base(trackingCode, description, weight, deliveryFee, destination)
//    {
//        if (extraFee < 0)
//            throw new ArgumentException("Invalid Extra Fee");

//        ExtraFee = extraFee;
//    }

//    public override decimal EstimatedCost
//    {
//        get
//        {
//            return base.EstimatedCost + ExtraFee;
//        }
//    }

//    public override void PrintShipment()
//    {
//        Console.WriteLine("\nExpress Shipment");

//        Console.WriteLine("Tracking Code : " + TrackingCode);
//        Console.WriteLine("Description   : " + Description);
//        Console.WriteLine("Weight        : " + Weight + " KG");
//        Console.WriteLine("Delivery Fee  : " + DeliveryFee + " EGP");
//        Console.WriteLine("Extra Fee     : " + ExtraFee + " EGP");
//        Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
//    }
//}


//// ==========================================
//// 6. INTERNATIONAL SHIPMENT
//// ==========================================

//public class InternationalShipment : Shipment
//{
//    public string DestinationCountry { get; set; }

//    public decimal CustomsFee { get; set; }

//    public InternationalShipment(
//        string trackingCode,
//        string description,
//        double weight,
//        decimal deliveryFee,
//        DeliveryAddress destination,
//        string destinationCountry,
//        decimal customsFee)

//        : base(trackingCode, description, weight, deliveryFee, destination)
//    {
//        if (string.IsNullOrWhiteSpace(destinationCountry))
//            throw new ArgumentException("Invalid Country");

//        if (customsFee < 0)
//            throw new ArgumentException("Invalid Customs Fee");

//        DestinationCountry = destinationCountry;
//        CustomsFee = customsFee;
//    }

//    public override decimal EstimatedCost
//    {
//        get
//        {
//            return base.EstimatedCost + CustomsFee;
//        }
//    }

//    public override void PrintShipment()
//    {
//        Console.WriteLine("\nInternational Shipment");

//        Console.WriteLine("Tracking Code      : " + TrackingCode);
//        Console.WriteLine("Description        : " + Description);
//        Console.WriteLine("Weight             : " + Weight + " KG");
//        Console.WriteLine("Delivery Fee       : " + DeliveryFee + " EGP");
//        Console.WriteLine("Destination Country: " + DestinationCountry);
//        Console.WriteLine("Customs Fee        : " + CustomsFee + " EGP");
//        Console.WriteLine("Estimated Cost     : " + EstimatedCost + " EGP");
//    }

//    // Virtual Method

//    public virtual void GenerateCustomsReport()
//    {
//        Console.WriteLine("Customs Report for " + TrackingCode);
//        Console.WriteLine("Country: " + DestinationCountry);
//        Console.WriteLine("Customs Fee: " + CustomsFee);
//    }
//}


//// ==========================================
//// 7. PRIORITY INTERNATIONAL SHIPMENT
//// ==========================================

//public class PriorityInternationalShipment : InternationalShipment
//{
//    public PriorityInternationalShipment(
//        string trackingCode,
//        string description,
//        double weight,
//        decimal deliveryFee,
//        DeliveryAddress destination,
//        string destinationCountry,
//        decimal customsFee)

//        : base(
//            trackingCode,
//            description,
//            weight,
//            deliveryFee,
//            destination,
//            destinationCountry,
//            customsFee)
//    {
//    }

//    // Sealed Method

//    public sealed override void GenerateCustomsReport()
//    {
//        Console.WriteLine("Priority Customs Report");
//        Console.WriteLine("Tracking Code: " + TrackingCode);
//        Console.WriteLine("Country: " + DestinationCountry);
//        Console.WriteLine("Priority Processing: Yes");
//    }
//}


//// ==========================================
//// 8. COMPLETED SHIPMENT - SEALED CLASS
//// ==========================================

//public sealed class CompletedShipment : Shipment
//{
//    public CompletedShipment(
//        string trackingCode,
//        string description,
//        double weight,
//        decimal deliveryFee,
//        DeliveryAddress destination)

//        : base(trackingCode, description, weight, deliveryFee, destination)
//    {
//    }

//    public override void PrintShipment()
//    {
//        Console.WriteLine("\nCompleted Shipment");

//        base.PrintShipment();

//        Console.WriteLine("Status: Completed");
//    }
//}


//// ==========================================
//// 9. DELIVERY CENTER
//// ==========================================

//public class DeliveryCenter
//{
//    private Shipment?[] shipments = new Shipment?[10];

//    // Aggregation

//    public Driver? Driver { get; set; }

//    // Integer Indexer

//    public Shipment? this[int index]
//    {
//        get
//        {
//            if (index >= 0 && index < shipments.Length)
//                return shipments[index];

//            return null;
//        }

//        set
//        {
//            if (index >= 0 && index < shipments.Length)
//                shipments[index] = value;
//        }
//    }

//    // String Indexer

//    public Shipment? this[string trackingCode]
//    {
//        get
//        {
//            foreach (Shipment? shipment in shipments)
//            {
//                if (shipment != null &&
//                    shipment.TrackingCode.Equals(
//                        trackingCode,
//                        StringComparison.OrdinalIgnoreCase))
//                {
//                    return shipment;
//                }
//            }

//            return null;
//        }
//    }

//    // Add Shipment

//    public bool AddShipment(Shipment shipment)
//    {
//        if (shipment == null)
//            return false;

//        for (int i = 0; i < shipments.Length; i++)
//        {
//            if (shipments[i] == null)
//            {
//                shipments[i] = shipment;
//                return true;
//            }
//        }

//        return false;
//    }

//    // Remove Shipment

//    public bool RemoveShipment(string trackingCode)
//    {
//        for (int i = 0; i < shipments.Length; i++)
//        {
//            if (shipments[i] != null &&
//                shipments[i]!.TrackingCode == trackingCode)
//            {
//                shipments[i] = null;
//                return true;
//            }
//        }

//        return false;
//    }

//    // Print All Shipments - Dynamic Binding

//    public void PrintAllShipments()
//    {
//        foreach (Shipment? shipment in shipments)
//        {
//            if (shipment != null)
//            {
//                shipment.PrintShipment();
//                Console.WriteLine("--------------------------------");
//            }
//        }
//    }
//}


//// ==========================================
//// 10. DELIVERY HELPER - STATIC CLASS
//// ==========================================

//public static class DeliveryHelper
//{
//    public static void PrintShipmentDetails(Shipment shipment)
//    {
//        shipment.PrintShipment();
//    }
//}


//// ==========================================
//// 11. MAIN PROGRAM
//// ==========================================

//internal class Program
//{
//    static void Main(string[] args)
//    {
//        // a. Create Driver

//        Driver driver = new Driver(
//            1,
//            "Ahmed Mohamed",
//            "01012345678"
//        );


//        // b. Create Delivery Center

//        DeliveryCenter center = new DeliveryCenter();


//        // c. Assign Driver

//        center.Driver = driver;


//        // Create Delivery Address

//        DeliveryAddress address1 = new DeliveryAddress(
//            "Cairo",
//            "Tahrir Street",
//            15
//        );

//        DeliveryAddress address2 = new DeliveryAddress(
//            "Cairo",
//            "Nasr City",
//            20
//        );

//        DeliveryAddress address3 = new DeliveryAddress(
//            "Berlin",
//            "Main Street",
//            30
//        );


//        // d. Create Standard Shipment

//        StandardShipment standard = new StandardShipment(
//            "SH001",
//            "Laptop",
//            3,
//            80,
//            address1
//        );


//        // e. Create Express Shipment

//        ExpressShipment express = new ExpressShipment(
//            "SH002",
//            "Mobile Phone",
//            2,
//            60,
//            address2,
//            30
//        );


//        // f. Create International Shipment

//        InternationalShipment international =
//            new InternationalShipment(
//                "SH003",
//                "Television",
//                8,
//                120,
//                address3,
//                "Germany",
//                100
//            );


//        // Create Priority Shipment

//        PriorityInternationalShipment priority =
//            new PriorityInternationalShipment(
//                "SH004",
//                "Priority Package",
//                4,
//                100,
//                address3,
//                "France",
//                50
//            );


//        // Create Completed Shipment

//        CompletedShipment completed = new CompletedShipment(
//            "SH005",
//            "Books",
//            2,
//            40,
//            address1
//        );


//        // g. Add Shipments To Delivery Center

//        center.AddShipment(standard);
//        center.AddShipment(express);
//        center.AddShipment(international);


//        // h. Print All Shipments

//        Console.WriteLine("==================================");
//        Console.WriteLine("         Delivery Center");
//        Console.WriteLine("==================================");

//        Console.WriteLine("Driver : " + center.Driver.FullName);

//        center.PrintAllShipments();


//        // i. Delivery Helper

//        Console.WriteLine("\nPrinting Using DeliveryHelper...");

//        DeliveryHelper.PrintShipmentDetails(standard);

//        Console.WriteLine("\nExpress Shipment Printed Successfully.");

//        DeliveryHelper.PrintShipmentDetails(express);

//        Console.WriteLine("\nInternational Shipment Printed Successfully.");

//        DeliveryHelper.PrintShipmentDetails(international);


//        // j. Demonstrate Method Overloading

//        Console.WriteLine("\n==================================");
//        Console.WriteLine("Updating Weight...");

//        Console.WriteLine("Original Weight : " + standard.Weight + " KG");

//        standard.UpdateWeight(5);

//        Console.WriteLine("Updated Weight : " + standard.Weight + " KG");

//        standard.UpdateWeight(5, 0.5);

//        Console.WriteLine(
//            "Updated Weight After Packing : " +
//            standard.Weight + " KG"
//        );


//        // Demonstrate Sealed Method

//        Console.WriteLine("\n==================================");
//        Console.WriteLine("Sealed Method Demonstration");

//        priority.GenerateCustomsReport();


//        // Demonstrate Sealed Class

//        Console.WriteLine("\n==================================");
//        Console.WriteLine("Sealed Class Demonstration");

//        completed.PrintShipment();

//        // CompletedShipment is sealed.
//        // Another class cannot inherit from CompletedShipment.

//        // PriorityInternationalShipment has a sealed override
//        // of GenerateCustomsReport().
//        // Further child classes cannot override this method.


//        // k. Mixed Shipment Array

//        Console.WriteLine("\n==================================");
//        Console.WriteLine("Printing Using Shipment[]...");

//        Shipment[] mixedShipments =
//        {
//            standard,
//            express,
//            international,
//            priority,
//            completed
//        };

//        foreach (Shipment shipment in mixedShipments)
//        {
//            shipment.PrintShipment();
//        }


//        // Demonstrate RemoveShipment

//        Console.WriteLine("\n==================================");

//        bool removed = center.RemoveShipment("SH002");

//        Console.WriteLine("Shipment Removed: " + removed);

//        Console.WriteLine("\nProgram Finished Successfully.");
//    }
//}
//```