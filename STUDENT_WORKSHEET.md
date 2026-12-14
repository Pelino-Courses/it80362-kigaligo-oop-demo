# Student Worksheet: KigaliGo — OOP Pillars & Interfaces Live Practical

**Course:** IT80362 OOP With C#  
**Duration:** 2 Hours (Interactive Live Demo + 3 Timed Micro-Tasks)  
**Domain:** **KigaliGo** — Kigali Mobility & Parcel Dispatch (`MotoTaxi`, `CityBus`, `ElectricShuttle`, `CampusVan`, `ParcelLocker`, and Mobile Money / Cash payment gateways).

---

## How to Use This Worksheet

Follow along on your laptop as the lecturer refactors `src/` step by step. At each act, **predict** what the code will do before running it, **observe** the compiler errors and runtime output, and **build** the three timed micro-tasks yourself.

Run the starter project right now to confirm your environment works:

```bash
dotnet run --project src
```

---

## Act 1 — Predict & Observe: The Broken Prototype (00:00–00:12)

Before the lecturer runs `src/Program.cs`, read `src/BrokenVehiclePrototype.cs` and answer:

1. **Predict:** What stops external code from setting `moto.EnergyPercent = -250`?
   - Your prediction: _______________________________________________
2. **Predict:** What does `BrokenVehicle.CalculateFare(shuttle, 6m)` return when `VehicleKind` is `"shuttle"`?
   - Your prediction: _______________________________________________
3. **Why is that dangerous in a real company?**
   - It compiles cleanly and runs without crashing, yet silently corrupts fuel levels and bills `0 RWF` for a real trip.

---

## Act 2 — Encapsulation, Invariants & Custom Exceptions (00:12–00:37)

**Key idea:** A class owns its rules. Never let outside code write raw fields directly; protect state with `{ get; private set; }`, constructor guard clauses, and domain-specific exceptions.

### Observe
- Why did `moto.EnergyPercent = -250;` fail to compile once `EnergyPercent` became `{ get; private set; }`?
- Why did `CompleteTrip` throw `InsufficientEnergyException` instead of returning `-1` or `0`?

### Micro-Task 1 (7 Minutes): Guard `ParcelLocker` State

Write or complete `src/Models/ParcelLocker.cs` with the following invariants:
1. Read-only `LockerCode` (`{ get; }`) and `CampusLocation` (`{ get; }`), plus `TotalSlots` (`{ get; }`) and `AvailableSlots` (`{ get; private set; }`).
2. Constructor rejects empty `lockerCode` or `campusLocation` (`ArgumentException` with `nameof(...)`) and rejects `totalSlots <= 0` (`ArgumentOutOfRangeException`).
3. `AvailableSlots` starts equal to `TotalSlots`.
4. `StoreParcel()` decrements `AvailableSlots` by 1, or throws `InvalidOperationException` if `AvailableSlots == 0`.
5. `CollectParcel()` increments `AvailableSlots` by 1, or throws `InvalidOperationException` if `AvailableSlots >= TotalSlots`.

**Self-Check:** Can any caller set `locker.AvailableSlots = -5` from `src/Program.cs`? It must fail to compile.

---

## Act 3 — Abstraction, Inheritance & `sealed` (00:37–01:02)

**Key idea:** Before inheriting (`class B : A`), always test **"is B genuinely a kind of A?"** Move shared state and invariants into an `abstract` base class, and force subclasses to supply their own specific rules with `override`.

### Observe
- `TransportVehicle` is `abstract`: why does `new TransportVehicle(...)` fail to compile (`CS0144`)?
- `ElectricShuttle` is `sealed`: why does `class MiniShuttle : ElectricShuttle` fail to compile (`CS0509`)?
- In `MethodHidingGotchaDemo`, why did calling `GetRateLabel()` on a `BaseMeter` reference pointing to `HiddenNewMeter` print `"Base standard rate"` instead of the subclass message?

### Micro-Task 2 (7 Minutes): Add `CampusVan : TransportVehicle`

Create `src/Models/CampusVan.cs` inheriting from `TransportVehicle`:
1. Constructor chains to `: base(plateNumber, driverName, initialEnergyPercent)`.
2. `BaseFareRwf => 600m`
3. `EnergyUnit => "fuel"`
4. `MaxPassengers => 8`
5. `CalculateFare(decimal distanceKm)` validates `distanceKm > 0` and returns `BaseFareRwf + (distanceKm * 180m)`.
6. `CalculateEnergyCost(decimal distanceKm)` returns `Math.Max(2, (int)Math.Ceiling(distanceKm * 2.5m))`.

**Self-Check:** Drop `new CampusVan("RAD-330C", "Grace Mukeshimana", 65)` into `List<TransportVehicle>` and pass it to `DispatchCenter.RunShift(...)`. Did you have to edit a single line inside `src/Services/DispatchCenter.cs`? (Answer should be **no**.)

---

## Act 4 — Polymorphism, Overloading vs Overriding & `is`/`as` (01:07–01:25)

Fill in the comparison table as the lecturer demonstrates both concepts:

| Feature | Compile-Time Overloading | Runtime Overriding |
|---|---|---|
| Example in KigaliGo | `TopUpEnergy(int)` vs `TopUpEnergy()` | `TransportVehicle.CalculateFare` vs `MotoTaxi.CalculateFare` |
| How C# picks which method runs | Parameter types/count at compile time | Actual object type in memory at runtime |
| Keywords used | Same method name, different signature | `abstract`/`virtual` + `override` |

**`is` vs `as` Rule:**
- Use `if (vehicle is MotoTaxi moto)` when you want a boolean check + safe typed variable in one line.
- Use `var bus = vehicle as CityBus;` when you want `null` instead of an exception if the cast does not match (and always check `if (bus is not null)` before using it).
- Never use `is`/`as` to replace normal polymorphic methods like `CalculateFare` or `Describe`.

---

## Act 5 — Interfaces, Multiple Contracts & Dependency Inversion (01:25–01:50)

**Key idea:** Inheritance models **what an object is** (one parent class). Interfaces model **what an object can do** (many contracts, even across completely unrelated classes).

### Observe
- Why does `ParcelLocker` implement `ITrackable` instead of inheriting from `TransportVehicle`?
- How many classes can `ElectricShuttle` inherit from? How many interfaces can it implement?
- Why does `DispatchCenter` accept `IPaymentGateway` in its constructor instead of creating `new MomoPaymentGateway()` inside `RunShift`?

### Micro-Task 3 (8 Minutes): Implement `CashPaymentGateway`

1. Create `src/Services/CashPaymentGateway.cs` implementing `IPaymentGateway`.
2. `ProviderName => "Cash On Delivery"`.
3. `Charge(string customerPhone, decimal amountRwf)` returns `false` if `amountRwf <= 0m`; otherwise prints a driver cash-collection message and returns `true`.
4. Instantiate `new DispatchCenter(new CashPaymentGateway())` in `src/Program.cs` and run a shift.

**Self-Check:** Did you modify `src/Services/DispatchCenter.cs`? If not, you achieved true dependency inversion.

---

## Stretch Challenge (If You Finish Early)

1. Look at `src/Services/FakePaymentGateway.cs` (on the `solution` branch after class). Write a small helper method in `src/Program.cs` that creates a `FakePaymentGateway`, runs `DispatchCenter.RunShift` with 2 vehicles, and asserts in code (`if (fake.Receipts.Count != 2) throw new Exception(...)`) that exact receipts were recorded without calling any real payment network.
2. Design a new `IReceiptPrintable` interface with `string FormatReceipt()`, implement it on two unrelated classes (such as `MotoTaxi` and `ParcelLocker`), and write a loop over `List<IReceiptPrintable>`.

---

## Decision Cheat Sheet: Which OOP Tool Should I Reach For?

| Problem You Are Facing | Best OOP Tool | Example from KigaliGo |
|---|---|---|
| Outside code can corrupt an object's data | **Encapsulation** (`private set`, guard clauses, custom exception) | `EnergyPercent`, `InsufficientEnergyException` |
| Subtypes share identity AND shared state/code | **Abstract Base Class + Inheritance** | `MotoTaxi : TransportVehicle` |
| Want one loop to run different behavior per subtype | **Polymorphism** (`virtual`/`abstract` + `override`) | `DispatchCenter.RunShift(List<TransportVehicle>)` |
| Need to prevent further subclassing of a leaf type | **`sealed` class** | `sealed class ElectricShuttle` |
| Unrelated classes share a capability (`can-do`) | **Interface** | `ITrackable` on `MotoTaxi` and `ParcelLocker` |
| One class needs two or more independent capabilities | **Multiple Interfaces** | `ElectricShuttle : TransportVehicle, ITrackable, IChargeable` |
| Class is coupled to a concrete external service | **Dependency Inversion** (constructor-injected interface) | `DispatchCenter(IPaymentGateway)` |

---

## Be Able to Explain Out Loud (Confidence Checklist)

Before leaving class, make sure you can explain every point below in your own words without looking at your notes:

- [ ] What is the difference between a **public field** and a **property with `{ get; private set; }`**?
- [ ] Why do constructors use **guard clauses** (`throw new ArgumentException(..., nameof(...))`)?
- [ ] When should you create a **custom exception** like `InsufficientEnergyException` instead of throwing `Exception`?
- [ ] Why does `abstract` exist on `TransportVehicle` and why can't you call `new TransportVehicle(...)`?
- [ ] What is the difference between **`override`** and **`new`** (method hiding) when calling through a base-typed variable?
- [ ] What does **`sealed`** do on a class, and why would you add it intentionally?
- [ ] When do you choose an **interface** instead of an **abstract class**?
- [ ] Why can a C# class inherit from **only one class** but implement **multiple interfaces**?
- [ ] How does **constructor injection** (`DispatchCenter(IPaymentGateway)`) make code easier to extend and unit test?
