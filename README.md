# Product Importer

Full-stack CSV product importer built with .NET, SQL Server, and React.

The application lets a user upload a CSV file, stores the imported products with exchange rates captured at import time, and provides a UI to browse, filter, sort, and paginate the imported data.

## Stack

- Backend: ASP.NET Core
- Database: SQL Server with Entity Framework Core migrations
- Frontend: React + Vite
- Runtime: Docker Compose

## Project Structure

```text
ProductImporter/
  ProductImporter/                 ASP.NET Core API
  ProductImporter.Application/     Application services, DTOs, mapping, CSV parsing
  ProductImporter.Domain/          Domain entities
  ProductImporter.Infrastructure/  EF Core persistence, migrations, repositories
  ProductImporter.Application.Tests/
  product-importer-ui/             React frontend
  docker-compose.yml
```

## Run With Docker

From the `ProductImporter` folder:

```bash
docker compose up --build
```

Then open:

```text
Frontend: http://localhost:5173
API:      http://localhost:8080
SQL:      localhost,1433
```

Stop the containers with:

```bash
docker compose down
```

To remove the SQL Server volume as well:

```bash
docker compose down -v
```

## Run Locally

Start the API:

```bash
dotnet run --project ProductImporter/ProductImporter/ProductImporter.API.csproj
```

Start the React app:

```bash
cd ProductImporter/product-importer-ui
npm install
npm run dev
```

The React app reads the API URL from `VITE_API_BASE_URL`. See `ProductImporter/product-importer-ui/.env.example`.

## API Overview

There is also a Postman collection available at `ProductImporter.postman_collection.json`.

Import products from CSV:

```http
POST /api/product/import
```

List imported products:

```http
GET /api/product
```

The list endpoint supports filters and pagination, including:

- `name`
- `minPrice`
- `maxPrice`
- `expirationFrom`
- `expirationTo`
- `sortBy`
- `order`
- `page`
- `pageSize`

## Frontend Overview

The React UI focuses on the required workflow:

- Select a CSV file from the device
- Upload it to the API
- Show upload progress and processing status
- Display success or error feedback
- Browse imported products in a table
- Filter, sort, and paginate results

Utility functions for formatting and validation live under `product-importer-ui/src/utils`.

## Implementation Notes

- The API applies EF Core migrations on startup.
- Product imports are handled in batches to support large CSV files.
- Exchange rates are fetched during import and stored with the imported products.
- The frontend validates price and expiration ranges before calling the API.
"# ProductImporter" 
"# ProductImporter" 
