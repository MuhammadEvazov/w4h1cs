using System;

namespace Task1;

public class Car : IVehicle
{

    private int _gas {get; set;}

    public Car(int gas)
    {
        _gas = gas;
    }
    public void Drive()
    {
        if (_gas > 0)
        {
            Console.WriteLine("Driving");
        }
        else
        {
            System.Console.WriteLine("The fuel is gone!");
        }
    }

    public bool Refuel(int gasToRefuel)
    {
        _gas += gasToRefuel;
        return true;
    }
}
