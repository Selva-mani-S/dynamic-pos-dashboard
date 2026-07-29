# Lightweight POS Dashboard

A fast, lightweight full-stack web application for Point of Sale (POS) statement & inventory management.

## Features

- **Dashboard**: View summary analytics (Total Sales, Inventory Count, Low Stock Alerts) and a Mermaid.js flow diagram of the system.
- **Inventory Management**: Search and filter inventory live using HTMX. Add new items via an Alpine.js powered modal.
- **Point of Sale (POS)**: Add items to a cart, adjust quantities, and calculate totals instantly using Alpine.js. Checkout securely with an HTMX request that updates the backend inventory and sales records.

## Tech Stack & Architecture

- **Backend**: ASP.NET Core Razor Pages
- **Frontend**: HTMX, Alpine.js, Bootstrap 5, Mermaid.js
- **Architecture**: A clean service layer architecture separating the data access/business logic (`Services/`) from the presentation layer (`Pages/`). It currently uses in-memory lists seeded with dummy data for easy local testing without external database dependencies.

### Why HTMX + Alpine.js?

Instead of adopting a heavyweight Single Page Application (SPA) framework like React or Angular, this project opts for a hypermedia-driven approach:

1. **Simplicity**: No complex build steps (Webpack/Vite), routing layers, or state synchronization between client and server. The server remains the single source of truth.
2. **Performance**: HTMX allows for surgical partial page updates over the wire, reducing payload sizes compared to sending full JSON payloads and re-rendering components on the client.
3. **Progressive Enhancement**: Alpine.js perfectly complements HTMX by handling transient client-side state (like modal visibility or cart calculations before checkout) without the overhead of a virtual DOM.
4. **Developer Velocity**: Writing standard Razor Pages with minimal sprinkles of JavaScript makes it faster to build and maintain the application.

## Screenshots

![Dashboard Placeholder](docs/dashboard-placeholder.png)
*Figure 1: The main dashboard showing analytics and the Mermaid flow diagram.*

![POS Placeholder](docs/pos-placeholder.png)
*Figure 2: The Point of Sale interface with Alpine-driven cart.*

## Local Execution Instructions

### Prerequisites
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download)

### Steps
1. Clone this repository.
2. Open a terminal in the project root.
3. Run the application:
   ```bash
   dotnet run
   ```
4. Open your browser and navigate to the URL provided in the console (usually `http://localhost:5000` or `https://localhost:5001`).

## Data Seeding
The application is pre-seeded with sample inventory items (Coffee Mug, Notebook, Pen, Laptop Stand) and a historical transaction so you can immediately explore the dashboard and POS features.