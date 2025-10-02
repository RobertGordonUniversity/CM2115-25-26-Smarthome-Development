using System;

namespace CM2115_SmartHome.devices;

public class SmartPlug : Device, Switch
{
    public void SwitchOn()
    {
        this.status = "Plug is on";
        Console.WriteLine("Plug is switched on");
    }

    public void SwitchOff()
    {
        this.status = "Plug is off";
        Console.WriteLine("Plug is switched off");
    }
}
