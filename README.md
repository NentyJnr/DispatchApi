# Garki Hospital Emergency Dispatch API

A Decision Support System (DSS) designed to optimize ambulance dispatch routing for Garki Hospital, Abuja. This API calculates the shortest and fastest path for emergency vehicles using Dijkstra's Algorithm, mitigating delays caused by traffic and poor route planning.

## Features

* **Secure Authentication:** JWT-based role authorization to ensure only verified system analysts can dispatch ambulances.
* **Dynamic Map Uploads:** Instead of hardcoded routes, administrators can upload dynamic GIS traffic data (Nodes and Edges) via CSV to update the city's road network instantly.
* **Emergency Call Logging:** Records inbound caller and phone metadata for permanent, time-stamped hospital records.
* **Algorithmic Routing:** Utilizes Dijkstra's Algorithm to evaluate the uploaded road network and determine the absolute fastest path to the emergency location.
* **Automated Dispatch Sheets:** Instantly generates a downloadable CSV dispatch sheet containing the optimal turn-by-turn route and estimated time cost for the ambulance driver.

## Technology Stack

* **Framework:** .NET 10 (C#)
* **Architecture:** Minimal APIs
* **Database:** SQL Server & Entity Framework Core
* **Authentication:** JSON Web Tokens (JWT)
* **Documentation/UI:** Scalar & OpenAPI (Swagger)

## Prerequisites
* [.NET 10 SDK](https://dotnet.microsoft.com/download)
* SQL Server (LocalDB or full instance)
* Visual Studio 2022, VS Code, or Rider

## Getting Started


## System Walkthrough (Defense Demo Guide)

To successfully demonstrate the system's capabilities:
1. **Authenticate (`POST /api/auth/login`)**
* **Username:** `admin`
* **Password:** `Admin123!`
* *Action:* Copy the returned JWT token and authorize your Scalar session using the Bearer token configuration at the top of the UI.

2. **Upload the Map (`POST /api/map/upload`)**
* *Action:* Upload your `AbujaMap.csv` file containing the `Source`, `Target`, and `Cost` columns. This populates the database with the current traffic conditions.

3. **Log Emergency Call (`POST /api/calls/caller` & `/phone`)**
* *Action:* Submit the JSON payload containing the caller's details and phone metadata.

4. **Calculate Route & Dispatch (`POST /api/routing/calculate-dispatch`)**
* *Action:* Submit the start node (e.g., `"A"` for Garki Hospital) and the destination node (e.g., `"N"` for the caller).
* *Result:* The system will calculate the fastest route using the uploaded map and automatically trigger a download for `Ambulance_Dispatch_Sheet.csv`.

## API Endpoints Summary
| Endpoint | Method | Description | Auth Required |
| --- | --- | --- | --- |
| `/api/auth/login` | `POST` | Authenticates the admin and returns a JWT. | No |
| `/api/auth/update-credentials` | `PUT` | Updates the admin password. | Yes |
| `/api/calls/caller` | `POST` | Logs the citizen's personal details. | Yes |
| `/api/calls/phone` | `POST` | Logs the incoming phone hardware/time data. | Yes |
| `/api/map/upload` | `POST` | Uploads the CSV road network to the database. | Yes |
| `/api/routing/calculate-dispatch` | `POST` | Calculates the route and downloads the CSV sheet. | Yes |


**Author:** Nenty Otoabasi
*Developed for the Final Year Project Defense - 2026*
