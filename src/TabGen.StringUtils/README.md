# TabGen.StringUtils

Small, dependency-free string extension methods.

## Install

```
dotnet add package TabGen.StringUtils
```

## Usage

```csharp
using TabGen.StringUtils;

"Hello world".Truncate(5);   // "Hello..."
"   ".IsBlank();             // true
```