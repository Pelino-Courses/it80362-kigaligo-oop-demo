namespace KigaliGo;

// ACT 1 STARTING POINT:
// Everything is public, nothing guards invalid state, and adding a new vehicle
// type forces us to edit CalculateFare's if/else chain.
public class BrokenVehicle
{
    public string PlateNumber = "";
    public string DriverName = "";
    public string VehicleKind = "";
    public int EnergyPercent;
    public int TripsCompleted;

    public static decimal CalculateFare(BrokenVehicle vehicle, decimal distanceKm)
    {
        if (vehicle.VehicleKind == "moto")
        {
            return 500m + (distanceKm * 250m);
        }
        else if (vehicle.VehicleKind == "bus")
        {
            return distanceKm <= 10m ? 350m : 550m;
        }
        else
        {
            // Silent failure: unknown kinds quietly return 0 RWF.
            return 0m;
        }
    }
}
