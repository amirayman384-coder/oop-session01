using System;

// 1. Create a DeliveryAddress struct with:
//    - City (string), Street (string), BuildingNumber (int)
//    - A constructor that initializes all fields
//    - A GetFullAddress() method that returns the complete address as one string
//    (The copy demonstration is in Program.cs, Main part h)

public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return $"{BuildingNumber} {Street}, {City}";
    }
}