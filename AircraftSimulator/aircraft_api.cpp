#include "aircraft_api.h"
#include "Aircraft/aircraft.h"

extern "C"
{
    void* aircraft_create()
    {
        return new Aircraft();
    }

    void aircraft_destroy(void* aircraft)
    {
        delete static_cast<Aircraft*>(aircraft);
    }

    void aircraft_set_throttle(void* aircraft, double value)
    {
        if (aircraft)
            static_cast<Aircraft*>(aircraft)->setThrottle(value);
    }

    void aircraft_set_pitch_input(void* aircraft, double value)
    {
        if (aircraft)
            static_cast<Aircraft*>(aircraft)->setPitchInput(value);
    }

    void aircraft_set_roll_input(void* aircraft, double value)
    {
        if (aircraft)
            static_cast<Aircraft*>(aircraft)->setRollInput(value);
    }

    void aircraft_update(void* aircraft, double deltaTime)
    {
        if (aircraft)
            static_cast<Aircraft*>(aircraft)->update(deltaTime);
    }

    double aircraft_get_speed(void* aircraft)
    {
        return aircraft ? static_cast<Aircraft*>(aircraft)->getSpeed() : 0.0;
    }

    double aircraft_get_altitude(void* aircraft)
    {
        return aircraft ? static_cast<Aircraft*>(aircraft)->getAltitude() : 0.0;
    }

    double aircraft_get_throttle(void* aircraft)
    {
        return aircraft ? static_cast<Aircraft*>(aircraft)->getThrottle() : 0.0;
    }

    double aircraft_get_pitch(void* aircraft)
    {
        return aircraft ? static_cast<Aircraft*>(aircraft)->getPitch() : 0.0;
    }

    double aircraft_get_roll(void* aircraft)
    {
        return aircraft ? static_cast<Aircraft*>(aircraft)->getRoll() : 0.0;
    }

    double aircraft_get_yaw(void* aircraft)
    {
        return aircraft ? static_cast<Aircraft*>(aircraft)->getYaw() : 0.0;
    }
}