using System;

// 2. Create a Shipment struct
//    Private fields: TrackingCode, Description, Weight, DeliveryFee
//    Public property: Destination (DeliveryAddress)
//    Validation: TrackingCode/Description not null, empty or whitespace;
//    Weight > 0; DeliveryFee > 0; invalid value => keep the previous value.
//    TrackingCode: read-only | Description, Weight: read/write with validation
//    DeliveryFee: public getter, private setter | Destination: read/write
//    EstimatedCost: calculated = DeliveryFee + (Weight x 5), not stored
//
// 3. Constructor overloading
//    - First: only trackingCode, defaults (Unknown, 1, 50, default destination)
//    - Second: trackingCode, description, weight, deliveryFee, destination
//
// 4. Methods
//    - UpdateDeliveryFee(decimal newFee): only when newFee > 0
//    - PrintShipment(): prints all info including estimated cost

public struct Shipment
{
    private string _trackingCode;
    private string _description;
    private double _weight;
    private decimal _deliveryFee;

    public DeliveryAddress Destination { get; set; }

    public string TrackingCode
    {
        get { return _trackingCode; }
    }

    public string Description
    {
        get { return _description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }

    public double Weight
    {
        get { return _weight; }
        set
        {
            if (value > 0)
                _weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return _deliveryFee; }
        private set
        {
            if (value > 0)
                _deliveryFee = value;
        }
    }

    public decimal EstimatedCost
    {
        get { return DeliveryFee + (decimal)Weight * 5; }
    }

    public Shipment(string trackingCode)
    {
        _trackingCode = string.IsNullOrWhiteSpace(trackingCode) ? "UNKNOWN" : trackingCode;
        _description = "Unknown";
        _weight = 1;
        _deliveryFee = 50;
        Destination = new DeliveryAddress("Unknown", "Unknown", 0);
    }

    public Shipment(string trackingCode, string description, double weight,
                    decimal deliveryFee, DeliveryAddress destination)
    {
        _trackingCode = string.IsNullOrWhiteSpace(trackingCode) ? "UNKNOWN" : trackingCode;
        _description = "Unknown";
        _weight = 1;
        _deliveryFee = 50;
        Destination = destination;

        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    public void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} KG");
        Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }
}