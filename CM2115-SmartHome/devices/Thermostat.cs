using System;

namespace CM2115_SmartHome.devices;

public class Thermostat : Device, Adjustable
{

    private int temperature = 15;

    public void TurnUp()
    {
        this.temperature++;
        this.status = "Thermostat temperature is " + temperature;
    }

    public void TurnDown()
    {
        this.temperature--;
        this.status = "Thermostat temperature is " + temperature;
    }

}
