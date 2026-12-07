# Appendix B: Web Services (.NET 10 ASP.NET Core Web API)

## Why This Replaced `.asmx` XML Web Services

In the Student Guide (Appendix B), web services are built as **`.asmx` XML Web Services** inheriting from `System.Web.Services.WebService`, exposing `[WebMethod]` operations formatted with **SOAP/XML**, described by **WSDL**, and consumed via Visual Studio's **Add Web Reference** (`SoapHttpClientProtocol`) proxy.

In **.NET 10**:
- `System.Web.Services` and `.asmx` files **do not exist** (they were exclusive to .NET Framework / IIS).
- The modern replacement is **ASP.NET Core Web API** (`Microsoft.NET.Sdk.Web`), using **Controllers** (`[ApiController]`) and **Minimal APIs** (`app.MapGet` / `app.MapPost`) returning lightweight **JSON** over HTTP.
- Clients consume services using **`HttpClient`** + `System.Net.Http.Json` and `async`/`await` (replacing `BeginAdd`/`EndAdd` APM callbacks and `AddAsync`/`AddCompleted` EAP events from pages B-36 to B-41).

### Side-by-Side Comparison

| Student Guide (`.NET Framework 4.x`) | This Demo (`.NET 10`) |
| :--- | :--- |
| `Service.asmx` + `Service : WebService` | `Program.cs` + `Controllers/CalculatorController.cs` |
| `[WebMethod(Description="...")]` | `[HttpGet("add")]` / `app.MapGet("/api/hello", ...)` |
| SOAP XML envelope (`text/xml`) | JSON payloads (`application/json`) via `System.Text.Json` |
| `DataSet GetStores()` | `StoreDto[]` returned as JSON (`GET /api/stores`) |
| Throwing `new Exception()` for missing employee | `404 Not Found` (`Results.NotFound(...)`) |
| `Add Web Reference` / `SoapHttpClientProtocol` | `HttpClient` + `GetFromJsonAsync<T>()` |
| `BeginAdd`/`EndAdd` & `AddAsync`/`AddCompleted` | `await httpClient.GetFromJsonAsync<CalculationResult>(...)` |

## Running the Service

```bash
dotnet run --project appendix-b-web-services
```

The API listens on **`http://localhost:5090`** (configured in `Properties/launchSettings.json`).

## Sample Browser URLs & `curl` Commands

Open in a browser or run in a second terminal while the server is running:

```bash
# Endpoint directory (replaces browsing Service.asmx)
curl http://localhost:5090/

# HelloWorld (Student Guide page B-12)
curl http://localhost:5090/api/hello

# Calculator Controller (Student Guide pages B-15 to B-16)
curl "http://localhost:5090/api/calculator/add?x=3.1&y=4.2"
curl "http://localhost:5090/api/calculator/subtract?x=10&y=4"
curl "http://localhost:5090/api/calculator/multiply?x=6&y=7"
curl "http://localhost:5090/api/calculator/divide?x=20&y=4"

# POST JSON DTO to Calculator Controller
curl -X POST http://localhost:5090/api/calculator/calculate \
  -H "Content-Type: application/json" \
  -d '{"operation":"add","x":3.1,"y":4.2}'

# Complex Data & User-Defined Types (Student Guide pages B-22 & B-34)
curl http://localhost:5090/api/teams
curl http://localhost:5090/api/products
curl http://localhost:5090/api/employees/1
curl http://localhost:5090/api/employees/2
curl -i http://localhost:5090/api/employees/999   # Returns HTTP 404 Not Found
curl http://localhost:5090/api/stores
```

## Modern Async Client Replacement (Replaces Pages B-36 to B-41)

```csharp
using System.Net.Http;
using System.Net.Http.Json;

using HttpClient client = new HttpClient { BaseAddress = new Uri("http://localhost:5090") };

// Modern async/await call — replaces myProxy.BeginAdd / myProxy.AddAsync + AddCompleted
var calc = await client.GetFromJsonAsync<CalculationResult>("/api/calculator/add?x=3.1&y=4.2");
var emp  = await client.GetFromJsonAsync<EmployeeDto>("/api/employees/2");
```
