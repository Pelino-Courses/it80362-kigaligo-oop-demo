# KigaliGo — OOP Pillars & Interfaces Live-Demo Practical (IT80362)

A 2-hour, beginner-friendly C# live-coding practical for **IT80362 OOP With C#** (University of Rwanda, BSc IT Year 2). You start on branch `main` with a broken procedural prototype and refactor it live into a clean, extensible object-oriented system covering **Encapsulation**, **Abstraction**, **Inheritance**, **Polymorphism**, and **Interfaces / Dependency Inversion**.

---

## The Scenario: KigaliGo — Kigali Mobility & Parcel Dispatch

**KigaliGo** is a campus-and-city transport and parcel dispatch platform operating across Kigali. The company manages a mixed fleet and campus infrastructure:

- **MotoTaxis (`MotoTaxi`)** operating in Kigali zones (such as Nyarugenge Campus Gate and Remera Taxi Park). Each moto carries 1 passenger, tracks whether a passenger helmet is ready, runs on fuel, and bills `500 RWF` base + `250 RWF/km`.
- **City Buses (`CityBus`)** running fixed municipal routes (such as Nyabugogo–Remera) with configurable seat capacity, running on diesel, and charging flat zone fares (`350 RWF` up to `10 km`, `550 RWF` beyond `10 km`).
- **Electric Shuttles (`ElectricShuttle`)** running campus loops (such as CST–Remera) with 12 seats, running on rechargeable batteries, offering a 10% eco-subsidy on rides (`800 RWF + 200 RWF/km` discounted by 10%), and reporting live GPS locations.
- **Campus Vans (`CampusVan`)** added mid-session to prove that a well-designed dispatcher accepts brand-new vehicle types with zero edits to existing dispatch logic.
- **Stationary Smart Parcel Lockers (`ParcelLocker`)** bolted to walls at campus gates (such as `UR CST Main Gate`). A locker is **not** a vehicle—it does not drive trips or charge fares—yet operations still want it on the same live tracking board (`ITrackable`) as motos and electric shuttles.
- **Swappable Payment Gateways (`IPaymentGateway`)** so trips can be billed through **MTN MoMo**, **Airtel Money**, **Cash On Delivery**, or an in-memory **Fake Test Gateway** without editing the dispatch engine.

---

## The Problem We Start With (Act 1 on `main`)

The `main` branch begins with a Friday-afternoon prototype in `src/BrokenVehiclePrototype.cs` and `src/Program.cs` that compiles and runs, yet hides two serious design flaws:

1. **No Encapsulation (Broken State):** `BrokenVehicle` exposes raw `public` fields (`PlateNumber`, `DriverName`, `EnergyPercent`, `TripsCompleted`). Any caller can set `moto.EnergyPercent = -250`, overwrite `TripsCompleted = 999` without driving a meter, or leave `DriverName` blank.
2. **Type-Flag `if/else` Branching (Fragile Dispatch):** `CalculateFare` switches on a plain `string` (`VehicleKind == "moto"`, `"bus"`). When a new `"shuttle"` vehicle arrives (or someone types `"Moto"` with a capital `M`), the `if/else` falls through and silently bills **`0 RWF`**.

Over the 2-hour session, we fix every flaw step by step, introducing each OOP keyword only after seeing the exact bug it prevents.

---

## 2-Hour Session Roadmap & Micro-Tasks

| Act | Focus | Key Concepts Covered | Student Micro-Task |
|---|---|---|---|
| **Act 1** | The Broken Prototype | Public fields, silent state corruption, `if/else` type-flag smell | Predict output before running `src/` |
| **Act 2** | **Encapsulation** | `{ get; private set; }`, `{ get; }`, constructor guard clauses, `nameof`, overloaded `TopUpEnergy`, `InsufficientEnergyException`, targeted `try/catch` | **Micro-Task 1 (7 min):** Guard `ParcelLocker` invariants |
| **Act 3** | **Abstraction & Inheritance** | `is-a` test, `abstract` class & members, `: base(...)`, `virtual`/`override`, `base.Describe()`, `sealed` leaf class, `override` vs `new` method hiding | **Micro-Task 2 (7 min):** Add `CampusVan : TransportVehicle` |
| **Act 4** | **Polymorphism** | `List<TransportVehicle>` dispatch with zero `if/else`, Open/Closed payoff, overloading vs overriding, safe downcasting with `is` and `as` | Trace `RunShift` and `RunSafetyAudit` |
| **Act 5** | **Interfaces & Dependency Inversion** | `ITrackable` across unrelated classes, default interface method, multiple interfaces (`ITrackable`, `IChargeable`), constructor-injected `IPaymentGateway` & `FakePaymentGateway` | **Micro-Task 3 (8 min):** Implement `CashPaymentGateway` |

Follow along using [STUDENT_WORKSHEET.md](STUDENT_WORKSHEET.md).

---

## Quick Start

1. Clone the repository and enter the project folder:
   ```bash
   git clone https://github.com/Pelino-Courses/it80362-kigaligo-oop-demo.git
   cd it80362-kigaligo-oop-demo
   ```
2. Build and run the Act 1 starter on `main`:
   ```bash
   dotnet build src -nologo
   dotnet run --project src
   ```
3. Expected starter output:
   ```text
   === KigaliGo: Act 1 — The Broken Prototype ===

   Before sabotage: RD-402K, driver=Jean Bosco, energy=80%, trips=0
   Normal 4 km moto fare: 1,500 RWF
   After sabotage:  RD-402K, driver="", energy=-250%, trips=999
   6 km shuttle fare (unknown to if/else): 0 RWF  <-- Silent 0 RWF revenue bug!
   ```

---

## Viewing the `solution` Branch After Class

The `solution` branch is held back during the live session so you can work through the prediction prompts and micro-tasks without spoilers. Once the lecturer pushes `solution` at the end of class:

1. Save your local edits on `main` so Git does not block the branch switch:
   ```bash
   git stash
   git fetch origin
   git switch solution
   ```
2. Run any individual Act or the full sequence on `solution`:
   ```bash
   dotnet run --project src -- broken
   dotnet run --project src -- encapsulation
   dotnet run --project src -- inheritance
   dotnet run --project src -- polymorphism
   dotnet run --project src -- interfaces
   dotnet run --project src -- all
   ```
3. Compare the starter code directly against the finished OOP design:
   ```bash
   git diff main..solution
   ```
