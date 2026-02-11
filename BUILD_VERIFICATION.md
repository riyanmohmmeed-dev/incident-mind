# Build verification

After pulling or changing code, run:

```bash
dotnet restore
dotnet build src/IncidentMind.Web/IncidentMind.Web.csproj
```

If the build succeeds, run the app:

```bash
dotnet run --project src/IncidentMind.Web/IncidentMind.Web.csproj
```

## Fixes applied (for reference)

- **Migration**: Uses fully qualified `[Microsoft.EntityFrameworkCore.Infrastructure.DbContextAttribute(typeof(AppDbContext))]` so the attribute resolves regardless of usings.
- **AiIncidentAnalysisService**: Uses `$$"""` for the prompt (so JSON `{}` are literal) and `System.Net.Http.Json` package + using for `PostAsJsonAsync`.
- **ComingSoon.cshtml**: Variable renamed from `section` to `sectionName` so Razor does not treat `@section` as the `@section` directive.
- **Edit.cshtml / Index.cshtml**: `<option selected>` is set with `@if`/`else` blocks instead of C# inside the attribute (avoids option tag helper error RZ1031).
- **Infrastructure.csproj**: References `Microsoft.EntityFrameworkCore`, `System.Net.Http.Json`, and other required packages.
