#include "aircraft.h"
#include <iostream>
#include <cmath>

const double PI = 3.14159265358979323846;
const double GRAVITY = 9.81;

Aircraft::Aircraft()
{
    speed = 0.0;
    altitude = 0.0;
    throttle = 0.0;
    pitch = 0.0;
    roll = 0.0;
    yaw = 0.0;

    pitchInput = 0.0;
    rollInput = 0.0;

    maxAcceleration = 12.0;  // m/s^2
    dragCoefficient = 0.00012;
    pitchRate = 20.0;        // degrees per second
    rollRate = 45.0;         // degrees per second
}

double Aircraft::getSpeed() const { return speed; }
double Aircraft::getAltitude() const { return altitude; }
double Aircraft::getThrottle() const { return throttle; }
double Aircraft::getPitch() const { return pitch; }
double Aircraft::getRoll() const { return roll; }
double Aircraft::getYaw() const { return yaw; }

void Aircraft::setThrottle(double newThrottle)
{
    if (newThrottle < 0.0 || newThrottle > 100.0)
    {
        std::cout << "Invalid throttle value" << std::endl;
        return;
    }

    throttle = newThrottle;
}

void Aircraft::setSpeed(double newSpeed)
{
    if (newSpeed < 0.0)
    {
        std::cout << "Invalid speed value" << std::endl;
        return;
    }

    speed = newSpeed;
}

void Aircraft::setAltitude(double newAltitude)
{
    if (newAltitude < 0.0)
    {
        std::cout << "Invalid altitude value" << std::endl;
        return;
    }

    altitude = newAltitude;
}

void Aircraft::setPitch(double newPitch)
{
    if (newPitch < -30.0 || newPitch > 30.0)
    {
        std::cout << "Invalid pitch value" << std::endl;
        return;
    }

    pitch = newPitch;
}

void Aircraft::setRoll(double newRoll)
{
    if (newRoll < -90.0 || newRoll > 90.0)
    {
        std::cout << "Invalid roll value" << std::endl;
        return;
    }

    roll = newRoll;
}

void Aircraft::setYaw(double newYaw)
{
    yaw = std::fmod(newYaw, 360.0);

    if (yaw < 0.0)
        yaw += 360.0;
}

void Aircraft::setPitchInput(double input)
{
    if (input < -1.0) input = -1.0;
    if (input > 1.0) input = 1.0;

    pitchInput = input;
}

void Aircraft::setRollInput(double input)
{
    if (input < -1.0) input = -1.0;
    if (input > 1.0) input = 1.0;

    rollInput = input;
}

void Aircraft::update(double deltaTime)
{
    if (deltaTime <= 0.0)
        return;

    double speedMS = speed / 3.6;

    double thrustAcceleration =
        (throttle / 100.0) * maxAcceleration;

    double dragAcceleration =
        dragCoefficient * speedMS * speedMS;

    double acceleration =
        thrustAcceleration - dragAcceleration;

    speedMS += acceleration * deltaTime;

    if (speedMS < 0.0)
        speedMS = 0.0;

    speed = speedMS * 3.6;

    if (speed > 2200.0)
        speed = 2200.0;

    pitch += pitchInput * pitchRate * deltaTime;
    roll += rollInput * rollRate * deltaTime;

    if (pitch > 30.0) pitch = 30.0;
    if (pitch < -30.0) pitch = -30.0;

    if (roll > 60.0) roll = 60.0;
    if (roll < -60.0) roll = -60.0;

    if (speedMS > 1.0)
    {
        double rollRadians = roll * PI / 180.0;

        double turnRate =
            (GRAVITY * std::tan(rollRadians)) / speedMS;

        double headingChange =
            turnRate * 180.0 / PI * deltaTime;

        yaw += headingChange;
        yaw = std::fmod(yaw, 360.0);

        if (yaw < 0.0)
            yaw += 360.0;
    }

    double pitchRadians = pitch * PI / 180.0;

    double verticalSpeed =
        speedMS * std::sin(pitchRadians);

    altitude += verticalSpeed * deltaTime;

    if (altitude < 0.0)
        altitude = 0.0;

    if (altitude > 20000.0)
        altitude = 20000.0;
}
