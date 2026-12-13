# Smart-Home-Automation-Energy-Management-System

# SmartHome System — Web Dashboard + Authentication

## Features
- Web dashboard for devices, rooms, groups, scenes, automation, alerts, and energy policies.
- Cookie-based login and logout.
- Owner can add and delete user accounts and assign Owner, Member, or Guest roles.
- Member can operate the home but cannot manage accounts.
- Guest is assigned exactly one room by the Owner and can only view/control devices assigned to that room.
- Guest room access is checked on the server for every device-control request, not only hidden in the interface.
- Passwords are stored as salted PBKDF2-SHA256 hashes; plaintext passwords are not written to the account file.
- User accounts are stored in `SmartHome.Web/App_Data/users.json` and persist across application restarts. The smart-home device simulation itself remains in memory and resets on restart.

## Demo Owner login
On the first run, if no account file exists, the app creates:
- Username: `owner`
- Password: `Owner@123`

Change these demo credentials in `appsettings.json` under `BootstrapOwner` before using the app beyond a local classroom demonstration. If `App_Data/users.json` already exists, changing the bootstrap settings does not overwrite existing accounts. Back up this file if you need to preserve the user accounts.

## Run the web app
1. Install the .NET 8 SDK.
2. Open a terminal in the `SmartHome.Web` folder.
3. Run `dotnet restore`.
4. Run `dotnet run`.
5. Open the local URL printed by the application.
6. Sign in with the demo Owner credentials above.

The web project references the existing `3th Project (Copy)` core project. Keep both folders in their current relative locations.

## Suggested first-use scenario
1. Sign in as Owner.
2. Create a floor and at least one room.
3. Add devices and assign them to rooms.
4. Open **Users** and create a Member account.
5. Create a Guest account and select one room in the Guest Room field.
6. Sign out and sign in as the Guest. The Guest dashboard should show only devices in the assigned room.
7. Try to submit a device-control request for a device in another room; the server rejects it.

## Role matrix
| Feature | Owner | Member | Guest |
|---|:---:|:---:|:---:|
| View assigned home devices | Yes | Yes | Assigned room only |
| Turn devices on/off | Yes | Yes | Assigned room only |
| Add/remove devices, rooms, groups | Yes | Yes | No |
| Scenes, automation, schedules, energy policies | Yes | Yes | No |
| Add/delete user accounts | Yes | No | No |

## Notes / classroom prototype limits
- Device, room, group, scene, and alert state is simulated in memory; it resets when the web application restarts.
- User accounts persist in a local JSON file. This is intentionally simple for the course prototype, not a production multi-server identity system.
- Use HTTPS and move secrets out of source-controlled configuration for any deployment outside a local demo.
- The included default Owner password is for demonstration only and must be changed.

## Design patterns
See `3th Project (Copy)/Documentation/Design-Pattern-Matrix.md` and `SmartHome-ClassDiagram.puml`.
