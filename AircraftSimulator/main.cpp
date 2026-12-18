#include <iostream>
#include "Aircraft/aircraft.h"

int main()
{
    Aircraft su47;

    std::cout << "!!Su-47 Simulator Started!!" << std::endl;

    su47.setThrottle(80.0);
    su47.setSpeed(600.0);
    su47.setAltitude(120.0);
    su47.setPitch(0.0);
    su47.setRoll(0.0);
    su47.setYaw(100.0);

    su47.setPitchInput(0.3);
    su47.setRollInput(0.2);

    for (int i = 0; i < 100; i++)
    {
        su47.update(0.1);
    }

    std::cout << "\n--- Aircraft State ---" << std::endl;
    std::cout << "Speed: " << su47.getSpeed() << " km/h" << std::endl;
    std::cout << "Altitude: " << su47.getAltitude() << " m" << std::endl;
    std::cout << "Throttle: " << su47.getThrottle() << "%" << std::endl;
    std::cout << "Pitch: " << su47.getPitch() << " degrees" << std::endl;
    std::cout << "Roll: " << su47.getRoll() << " degrees" << std::endl;
    std::cout << "Heading: " << su47.getYaw() << " degrees" << std::endl;

    return 0;
}
