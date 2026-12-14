using KigaliGo;

Console.WriteLine("=== KigaliGo: Act 1 — The Broken Prototype ===");
Console.WriteLine();

// LIVE DEMO ACT 1: Construct a naive object with public fields and corrupt it.
var moto = new BrokenVehicle
{
    PlateNumber = "RD-402K",
    DriverName = "Jean Bosco",
    VehicleKind = "moto",
    EnergyPercent = 80,
    TripsCompleted = 0
};

Console.WriteLine($"Before sabotage: {moto.PlateNumber}, driver={moto.DriverName}, energy={moto.EnergyPercent}%, trips={moto.TripsCompleted}");
Console.WriteLine($"Normal 4 km moto fare: {BrokenVehicle.CalculateFare(moto, 4m):N0} RWF");

// Problem 1 (No Encapsulation): any caller can write impossible state directly.
moto.EnergyPercent = -250;
moto.TripsCompleted = 999;
moto.DriverName = "";

Console.WriteLine($"After sabotage:  {moto.PlateNumber}, driver=\"{moto.DriverName}\", energy={moto.EnergyPercent}%, trips={moto.TripsCompleted}");

// Problem 2 (Type-flag if/else): a typo or new vehicle kind silently breaks billing.
var shuttle = new BrokenVehicle
{
    PlateNumber = "RAC-118E",
    DriverName = "Aline Uwase",
    VehicleKind = "shuttle",
    EnergyPercent = 90
};

decimal shuttleFare = BrokenVehicle.CalculateFare(shuttle, 6m);
Console.WriteLine($"6 km shuttle fare (unknown to if/else): {shuttleFare:N0} RWF  <-- Silent 0 RWF revenue bug!");

// LIVE DEMO ACT 2: Replace BrokenVehicle fields with guarded properties, constructor
// validation, a private setter on TripsCompleted, and InsufficientEnergyException.

// LIVE DEMO ACT 3: Promote TransportVehicle to an abstract base class and split
// MotoTaxi, CityBus, and sealed ElectricShuttle using virtual/override.

// LIVE DEMO ACT 4: Run a polymorphic DispatchCenter.RunShift(List<TransportVehicle>)
// loop, add CampusVan with zero edits to DispatchCenter, and demonstrate is / as.

// LIVE DEMO ACT 5: Introduce ITrackable (shared by MotoTaxi and ParcelLocker),
// IChargeable (multiple interfaces on ElectricShuttle), and IPaymentGateway
// (constructor injection into DispatchCenter).
