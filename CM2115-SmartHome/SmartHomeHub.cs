using System;
using CM2115_SmartHome.devices;

namespace CM2115_SmartHome;

public class SmartHomeHub
{
    private Light[] lights;
    private SmartPlug[] plugs;
    private Thermostat[] thermostats;

    public SmartHomeHub()
    {
        this.lights = new Light[10];
        this.plugs = new SmartPlug[10];
        this.thermostats = new Thermostat[10];
    }

    public void AddLight(Light light)
    {
        /* Naive way to check for space - loop until null is found */
        for (int i = 0; i < this.lights.Length; i++)
        {
            if (this.lights[i] == null)
            {
                this.lights[i] = light;
                break;
            }
        }
    }

    public void AddPlug(SmartPlug plug)
    {
        /* Naive way to check for space - loop until null is found */
        for (int i = 0; i < this.plugs.Length; i++)
        {
            if (this.plugs[i] == null)
            {
                this.plugs[i] = plug;
                break;
            }
        }

    }

    public void AddThermostat(Thermostat thermostat)
    {
        /* Naive way to check for space - loop until null is found */
        for (int i = 0; i < this.thermostats.Length; i++)
        {
            if (this.thermostats[i] == null)
            {
                this.thermostats[i] = thermostat;
                break;
            }
        }
    }
}
