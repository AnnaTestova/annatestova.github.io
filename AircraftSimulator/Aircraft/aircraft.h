#ifndef AIRCRAFT_H
#define AIRCRAFT_H

class Aircraft
{
public:
    Aircraft();

    double getSpeed() const;
    double getAltitude() const;
    double getThrottle() const;
    double getPitch() const;
    double getRoll() const;
    double getYaw() const;

    void setThrottle(double newThrottle);
    void setSpeed(double newSpeed);
    void setAltitude(double newAltitude);
    void setPitch(double newPitch);
    void setRoll(double newRoll);
    void setYaw(double newYaw);

    void setPitchInput(double input);
    void setRollInput(double input);

    void update(double deltaTime);

private:
    double speed;       // km/h
    double altitude;    // metres above sea level
    double throttle;    // percent
    double pitch;       // degrees
    double roll;        // degrees
    double yaw;         // degrees (heading)

    double pitchInput;
    double rollInput;

    double maxAcceleration;
    double dragCoefficient;
    double pitchRate;
    double rollRate;
};

#endif