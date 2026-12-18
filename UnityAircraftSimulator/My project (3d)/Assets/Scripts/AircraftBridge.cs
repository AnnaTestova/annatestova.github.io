using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class AircraftBridge : MonoBehaviour
{
    private const string LibraryName = "libAircraftSimulator.dylib";

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr aircraft_create();

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    private static extern void aircraft_destroy(IntPtr aircraft);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    private static extern void aircraft_set_throttle(
        IntPtr aircraft, double value);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    private static extern void aircraft_set_pitch_input(
        IntPtr aircraft, double value);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    private static extern void aircraft_set_roll_input(
        IntPtr aircraft, double value);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    private static extern void aircraft_update(
        IntPtr aircraft, double deltaTime);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    private static extern double aircraft_get_speed(IntPtr aircraft);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    private static extern double aircraft_get_altitude(IntPtr aircraft);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    private static extern double aircraft_get_throttle(IntPtr aircraft);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    private static extern double aircraft_get_pitch(IntPtr aircraft);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    private static extern double aircraft_get_roll(IntPtr aircraft);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    private static extern double aircraft_get_yaw(IntPtr aircraft);

    private IntPtr aircraft = IntPtr.Zero;

    public double Speed { get; private set; }
    public double Altitude { get; private set; }
    public double Throttle { get; private set; }
    public double Pitch { get; private set; }
    public double Roll { get; private set; }
    public double Yaw { get; private set; }

    private bool connected = false;

    void Start()
    {
        try
        {
            aircraft = aircraft_create();

            if (aircraft == IntPtr.Zero)
            {
                Debug.LogError("C++ Aircraft creation failed!");
                return;
            }

            connected = true;

            Debug.Log("C++ Aircraft Model Connected!");
        }
        catch (DllNotFoundException e)
        {
            Debug.LogError("C++ library not found: " + e.Message);
        }
        catch (EntryPointNotFoundException e)
        {
            Debug.LogError("C++ function not found: " + e.Message);
        }
        catch (Exception e)
        {
            Debug.LogError("Aircraft connection failed: " + e.Message);
        }
    }

    void Update()
    {
        if (!connected)
            return;

        double pitchInput = 0.0;
        double rollInput = 0.0;

        if (Input.GetKey(KeyCode.W))
            pitchInput = 1.0;

        if (Input.GetKey(KeyCode.S))
            pitchInput = -1.0;

        if (Input.GetKey(KeyCode.A))
            rollInput = -1.0;

        if (Input.GetKey(KeyCode.D))
            rollInput = 1.0;

        aircraft_set_pitch_input(aircraft, pitchInput);
        aircraft_set_roll_input(aircraft, rollInput);

        aircraft_update(aircraft, Time.deltaTime);
        
        Speed = aircraft_get_speed(aircraft);
        Altitude = aircraft_get_altitude(aircraft);
        Throttle = aircraft_get_throttle(aircraft);
        Pitch = aircraft_get_pitch(aircraft);
        Roll = aircraft_get_roll(aircraft);
        Yaw = aircraft_get_yaw(aircraft);
    }

    public void SetThrottle(double value)
    {
        if (connected)
            aircraft_set_throttle(aircraft, value);
    }

    void OnDestroy()
    {
        if (aircraft != IntPtr.Zero)
        {
            aircraft_destroy(aircraft);
            aircraft = IntPtr.Zero;
            connected = false;
        }
    }
}