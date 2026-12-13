# Smart Home Automation & Energy Management System

This solution contains two entry points: the original console prototype and a Razor Pages web dashboard. Both use the same C# domain classes and design-pattern implementations.

## Web application (GUI)

Run `dotnet run --project "SmartHome.Web/SmartHome.Web.csproj"` from the solution folder, or open `SmartHome.Web/SmartHome.Web.csproj` in Visual Studio. The dashboard provides device management, groups, floors/rooms, household members, Good Night/Away scenes, temperature automation, alerts, schedules, and energy policies.

## Console application

Run `dotnet run --project "3th Project.csproj"` from this folder.

## Design patterns

See `Documentation/Design-Pattern-Matrix.md` and `Documentation/SmartHome-ClassDiagram.puml`. The project uses Singleton, Builder, Composite, Decorator, Adapter, Facade, Observer, and Strategy. `DeviceFactory` is a Simple Factory idiom and is not counted as one of the GoF 23.

## Prototype limitations

The application simulates devices and stores all state in memory. There is no database persistence, physical hardware integration, real authentication, full authorization enforcement, or background schedule service yet. Energy reports are estimates.
