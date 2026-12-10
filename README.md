# PioneerRxAPI

A C# client library for the PioneerRx Enterprise API. Work with your PioneerRx system from code instead of the Windows UI.

## Features

- Request signing handled for you (`prx-api-key`, `prx-timestamp`, `prx-signature`)
- One class per PioneerRx method, with typed parameters and results
- Every method can run four ways: live, against the test database, validate-only, or mock data
- Built for dependency injection with `IHttpClientFactory`

## Requirements

- .NET 10.0 or later
- PioneerRx Enterprise API enrollment: API URL, API key and shared secret (plus the separate test key and secret if you use the test database)

## Installation

```
dotnet add package PioneerRxAPI
```

## Dependencies

- `Microsoft.Extensions.Http` (v9.0.0)
- `Newtonsoft.Json` (v13.0.3)

## How the PioneerRx API works

PioneerRx is not a REST API. It exposes a few fixed URLs, and every call posts the same body shape naming the method to run:

```json
{ "MethodName": "GetFacility", "Version": "1.0", "ParameterCollection": [ { "Name": "FacilityID", "Value": "..." } ] }
```

| URL | Library call |
|---|---|
| `POST method/process` | `ProcessAsync`: runs against live data |
| `POST method/test/process` | `TestAsync`: runs against the test database with the test key and secret |
| `POST method/validate` | `ValidateAsync`: checks parameters without running the method |
| `POST method/sample` | `SampleAsync`: returns mock data in the real result shape |
| `POST IsAuthenticated` | `IsAuthenticated` |
| `GET method/list` | `MethodList` |

PioneerRx enables methods per customer. Call `MethodList` to see which ones your API key can use.

## Quick Start

### Register the HttpClient

PioneerRx serves the API with a self-issued certificate. Register the named client with a handler that trusts that certificate. Pin its thumbprint; don't turn validation off.

```csharp
using PioneerRxAPI.Models.Helper;

builder.Services.AddHttpClient(PioneerRxOptions.HttpClientName)
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (_, cert, _, errors) =>
            errors == System.Net.Security.SslPolicyErrors.None
            || string.Equals(cert?.GetCertHashString(), "YOUR-PIONEERRX-CERT-THUMBPRINT", StringComparison.OrdinalIgnoreCase)
    });
```

### Options

```csharp
var options = new PioneerRxOptions
{
    BaseUrl = "https://your-pioneerrx-api-host",
    ApiKey = "your-api-key",
    SharedSecret = "your-shared-secret",
    TestApiKey = "your-test-api-key",          // only for TestAsync
    TestSharedSecret = "your-test-secret",     // only for TestAsync
    RequestedByEmployeeID = "your-employee-id" // labeled Employee ID in the PioneerRx UI
};
```

Almost every method requires `RequestedByEmployeeID`. Set it once on the options, or on a single call to override it.

### Check your credentials

```csharp
using PioneerRxAPI.Methods.Api;

var auth = await new IsAuthenticated().ProcessAsync(httpClientFactory, options);
Console.WriteLine(auth.Success ? "Connected" : auth.Message);
```

### Get a facility

```csharp
using PioneerRxAPI.Methods.Facilities;

var getFacility = new GetFacility { FacilityID = facilityId };
var result = await getFacility.ProcessAsync(httpClientFactory, options);

if (result.Success)
{
    Console.WriteLine(result.Data.Facility?.FacilityName);
    foreach (var address in result.Data.Addresses)
        Console.WriteLine($"{address.Address}, {address.City} {address.StateCode}");
}
else
{
    Console.WriteLine($"{(int)result.StatusCode}: {result.Message}");
}
```

### Search with wildcards

Search criteria are ANDed together. A `%` in a value switches that criterion from equals to LIKE.

```csharp
using PioneerRxAPI.Methods.Items;

var search = new ItemSearch { NDC = "69315%", GCN = "8209" };
var items = await search.ProcessAsync(httpClientFactory, options);
```

### Validate, sample and test

```csharp
var check = await search.ValidateAsync(httpClientFactory, options);   // Data = true, or Message says what's wrong
var mock = await search.SampleAsync(httpClientFactory, options);      // same result type, mock data
var test = await search.TestAsync(httpClientFactory, options);        // test database
```

## Available Methods

| Area | Method | Returns |
|---|---|---|
| Api | `IsAuthenticated` | `bool` |
| Api | `MethodList` | `List<MethodDefinition>` |
| Facilities | `GetFacility` | `FacilityDetail` (facility, wings, categories, addresses, inventory groups, phones) |
| Facilities | `GetFacilityAddress` | `List<FacilityAddress>` |
| Facilities | `SearchFacility` | `List<FacilitySearchResult>` |
| Facilities | `GetPatientFacility` | `List<PatientFacility>` |
| Items | `ItemGet` | `List<Item>` |
| Items | `ItemSearch` | `List<ItemSearchResult>` |
| Items | `ItemInventoryGroupGet` | `List<ItemInventoryGroup>` |
| Items | `MedicationGet` | `List<Medication>` |
| Prescriptions | `GetRx` | `List<Rx>` |
| Prescriptions | `GetRxTransaction` | `JObject` (raw result sets; no documented shape yet) |
| Prescriptions | `RxTransactionIDSearch` | `List<RxTransactionIdResult>` |

## Notes

- Errors come back as `400` or `401` with a short message such as `Invalid Method` or `FacilityID is a required parameter`. It lands in `result.Message`.
- PioneerRx returns flags as `0`/`1`, so the models keep them as `int`.
- A few PioneerRx field names are misspelled in the API (`defualtDirections`, `recommendedDaysSuuply`). The models map them to correctly spelled properties.
- PioneerRx update methods clear any field you don't pass. This library is read-only today; if update methods are added, read the record first and send it back whole.

## License

MIT
