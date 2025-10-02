using System;

namespace CM2115_SmartHome.devices;

public class Light : Device, Switch, Adjustable
{

    private int level = 0;

    public void SwitchOn()
    {
        this.status = "Light is on";
        this.level = 100;
        Console.WriteLine("Light is switched on");
    }

    public void SwitchOff()
    {
        this.status = "Light is off";
        this.level = 0;
        Console.WriteLine("Light is switched off");
    }

    public void TurnUp()
    {
        if (this.level != 100)
        {
            this.level++;
        }
        Console.WriteLine("Light is dimmed up to level " + this.level);
    }

    public void TurnDown()
    {
        if (this.level > 0)
        {
            this.level--;
        }
        Console.WriteLine("Light is dimmed down to level " + this.level);
    }
}
