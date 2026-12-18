#ifndef AIRCRAFT_API_H
#define AIRCRAFT_API_H

#ifdef __cplusplus
extern "C" {
#endif

void* aircraft_create();
void aircraft_destroy(void* aircraft);

void aircraft_set_throttle(void* aircraft, double value);
void aircraft_set_pitch_input(void* aircraft, double value);
void aircraft_set_roll_input(void* aircraft, double value);

void aircraft_update(void* aircraft, double deltaTime);

double aircraft_get_speed(void* aircraft);
double aircraft_get_altitude(void* aircraft);
double aircraft_get_throttle(void* aircraft);
double aircraft_get_pitch(void* aircraft);
double aircraft_get_roll(void* aircraft);
double aircraft_get_yaw(void* aircraft);

#ifdef __cplusplus
}
#endif

#endif