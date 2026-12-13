# Requirements Status Against Supplied Brief

| Brief module / deliverable | Status in this prototype | Notes |
|---|---|---|
| User registration & households | Partial | Household and Owner/Member/Guest role model added. No authentication, multiple persisted households, or complete room/device-specific authorization yet. |
| Device integration & catalog | Partial | Simulated Light, AC, TV, Door, Fan adapter, Plug, and Temperature Sensor. Connection/fault flags are modeled. No real vendor APIs or hardware. |
| Rooms, groups & scenes | Partial | Floors, rooms, room assignment, nested groups, Good Night and Away scenes are available. Room-scoped scene execution is not implemented. |
| Automation rules & schedules | Partial | Temperature-threshold rule with enable/disable and history; daily Away schedule can be checked manually. No always-running scheduler, broad condition/rule builder, or full recurring calendar support. |
| Monitoring, alerts & escalation | Partial | Observer notification, severity labels, and in-memory history. No live telemetry stream, user subscriptions/preferences, escalation routing, or persistent alert storage. |
| Energy policies & reporting | Partial | Comfort/Eco/Away Strategy implementations and simulated load / one-hour kWh estimate. No daily historical totals, measured savings comparison, or tariff/cost reporting. |
| Working user-friendly GUI | Implemented as a web UI (build/runtime verification pending) | `../SmartHome.Web` provides a Razor Pages dashboard for devices, rooms/groups, scenes, household roles, automation, schedules, energy policies, and alerts. It shares the existing domain project. |
| At least seven distinct GoF patterns | Implemented in source | Eight patterns are documented in the pattern matrix and have runnable console scenarios. |
| UML class diagram | Included | See `SmartHome-ClassDiagram.puml`; render with a PlantUML-compatible tool. |
| Pattern matrix and runnable scenarios | Included | See `Design-Pattern-Matrix.md`. |

## Recommended remaining work

1. Build and run the web project with the .NET 8 SDK; test all dashboard workflows and capture demonstration screenshots.
2. Add persistence (database or file storage) for users, homes, devices, rules, alerts, and energy readings.
3. Complete authentication and enforce role permissions for each action and room/device.
4. Run schedules automatically in the background and add recurring schedule management.
5. Add additional sensor types and a general automation condition/action model.
6. Add time-series energy readings, daily totals, and actual policy savings comparison.
7. Add user-specific alert subscriptions and escalation rules.
8. Add validation and automated tests for group cycles, rules, policies, and scene behavior.
9. Add a database for durable storage and avoid relying on process-wide in-memory singleton state for a multi-user deployment.


## Authentication and Authorization (Web)
- Cookie Authentication protects the dashboard.
- Owner can create/delete Owner, Member, and Guest accounts.
- Member can control home features but cannot manage accounts.
- Guest is assigned one Floor / Room and can only view/control devices in that room. Server-side checks enforce this restriction.
- User accounts are stored in SmartHome.Web/App_Data/users.json with salted PBKDF2 password hashes.
