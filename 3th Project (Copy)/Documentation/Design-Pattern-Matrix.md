# Design Pattern Matrix

The brief requires at least seven distinct GoF patterns across Creational, Structural, and Behavioral categories. This version implements eight GoF patterns; `DeviceFactory` is also used as a Simple Factory idiom but is **not counted** among the GoF seven.

| Pattern | GoF category | Participating classes | Problem / usage scenario | Benefit and trade-off |
|---|---|---|---|---|
| Singleton | Creational | `HomeHubController` | One shared controller owns the simulated home's device/group collections. | Central access and one instance; global state makes isolated tests harder. |
| Builder | Creational | `SceneBuilder`, `GoodNightSceneBuilder`, `AwayModeSceneBuilder`, `SceneDirector`, `Scene` | Build different multi-action scenes through a consistent sequence. | Separates scene construction from use; builder hierarchy adds classes. |
| Composite | Structural | `IHomeComponent`, `Device`, `DeviceGroup` | Operate a device or nested group through the same component contract. | Recursive group operations; cycles must be prevented. |
| Decorator | Structural | `IScene`, `Scene`, `SceneDecorator`, `SceneLoggingDecorator` | Add execution logging without modifying `Scene`. | Adds behavior dynamically; wrapper layers can make debugging less direct. |
| Adapter | Structural | `LegacyFan`, `FanAdapter`, `Device` | Integrate a legacy fan exposing `StartFan` / `StopFan` into the `Device` API. | Reuses incompatible legacy code; introduces a wrapper. |
| Facade | Structural | `HomeFacade`, builders, director, decorator | Offer `LeaveHome()` and `GoodNight()` as simple high-level operations. | Hides orchestration; facade can grow if it absorbs unrelated responsibilities. |
| Observer | Behavioral | `AlertManager`, `IHomeObserver`, `ConsoleAlertObserver`, `HomeAlert` | Notify subscribers when monitoring/automation publishes an alert. | Publishers are decoupled from receivers; observer failures/lifecycle need management in production. |
| Strategy | Behavioral | `IEnergyPolicy`, `ComfortPolicy`, `EcoPolicy`, `AwayEnergyPolicy`, `EnergyManager` | Switch energy behavior without changing the manager. | Policies are interchangeable; each policy needs clear, tested rules. |

## Runnable scenarios

1. **Singleton:** all menu operations use `HomeHubController.Instance`.
2. **Builder:** menu 5/6 invokes the Good Night / Away builder through the facade.
3. **Composite:** create two groups, nest one inside the other, then turn the parent group on/off.
4. **Decorator:** run menu 5 or 6 and observe `[LOG]` messages before and after the scene.
5. **Adapter:** add a `Fan`, then turn it on/off; the adapter calls `LegacyFan.StartFan()` / `StopFan()`.
6. **Facade:** menu 5 and 6 each invoke one high-level facade operation.
7. **Observer:** add a Temperature sensor and AC, configure a threshold, then simulate a reading at/above the threshold; the console observer receives an alert.
8. **Strategy:** menu 21, choose Comfort, Eco, or Away; each policy applies a different device-state rule.

`DeviceFactory` is a Simple Factory implementation used to centralize device creation, but it is not included in the GoF count.
