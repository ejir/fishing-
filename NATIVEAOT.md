# NativeAOT Compilation Guide

This HTN library is fully compatible with .NET NativeAOT compilation. NativeAOT compiles your .NET application ahead-of-time to native code, eliminating the need for a JIT compiler at runtime.

## Benefits of NativeAOT

- **Faster Startup**: No JIT compilation needed
- **Lower Memory**: Smaller memory footprint
- **Self-Contained**: No .NET runtime installation required
- **Better Performance**: Native code execution
- **Smaller Deployment**: Trimmed and optimized binaries

## Prerequisites

### Linux
```bash
sudo apt-get install clang zlib1g-dev
```

### macOS
```bash
# Xcode command line tools required
xcode-select --install
```

### Windows
- Visual Studio 2022 or later with "Desktop development with C++" workload

## Library Configuration

The HTN library is configured for NativeAOT compatibility with these settings in `HTNLib.csproj`:

```xml
<PropertyGroup>
  <IsAotCompatible>true</IsAotCompatible>
  <EnableTrimAnalyzer>true</EnableTrimAnalyzer>
  <EnableSingleFileAnalyzer>true</EnableSingleFileAnalyzer>
  <IsTrimmable>true</IsTrimmable>
</PropertyGroup>
```

## Publishing with NativeAOT

The example project (`HTNLib.Example`) is already configured for NativeAOT with:

```xml
<PropertyGroup>
  <PublishAot>true</PublishAot>
  <InvariantGlobalization>false</InvariantGlobalization>
</PropertyGroup>
```

To publish a NativeAOT binary:

```bash
cd examples/HTNLib.Example
dotnet publish -c Release -r <RID>
```

Where `<RID>` is the runtime identifier:
- Linux x64: `linux-x64`
- Linux ARM64: `linux-arm64`
- Windows x64: `win-x64`
- Windows ARM64: `win-arm64`
- macOS x64: `osx-x64`
- macOS ARM64: `osx-arm64`

## Example: Linux x64

```bash
cd examples/HTNLib.Example
dotnet publish -c Release -r linux-x64

# Run the native executable
./bin/Release/net8.0/linux-x64/publish/HTNLib.Example
```

## NativeAOT-Compatible Design

The library follows these best practices for NativeAOT compatibility:

### 1. No Reflection
The library doesn't use reflection APIs that are problematic for AOT:
```csharp
// ❌ Avoid: Type.GetType(), Activator.CreateInstance()
// ✅ Use: Direct instantiation
var task = new PrimitiveTask("TaskName");
```

### 2. Concrete Types
Uses concrete types instead of dynamic:
```csharp
// ❌ Avoid: dynamic
// ✅ Use: Strong typing
public T GetState<T>(string key) { ... }
```

### 3. Value Types for State
Encourages value types in world state:
```csharp
worldState.SetState("health", 100);        // int
worldState.SetState("hasKey", true);       // bool
worldState.SetState("position", "forest"); // string
```

### 4. No Expression Trees
Uses delegates instead of Expression<>:
```csharp
// ✅ Uses Func<> and Action<>
Precondition = state => state.GetState<bool>("hasKey")
Operator = state => state.SetState("doorOpen", true)
```

## Trimming Considerations

The library is trim-safe. When building your own application:

1. **Test with Trimming**: Always test your trimmed application
```bash
dotnet publish -c Release -r linux-x64 -p:PublishTrimmed=true
```

2. **Preserve Required Types**: If you have dynamic behavior, use trimming annotations:
```csharp
using System.Diagnostics.CodeAnalysis;

[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)]
public Type MyType { get; }
```

## Performance Considerations

### Compilation Time
NativeAOT compilation takes longer than regular builds:
- Debug builds: ~10-30 seconds
- Release builds: ~30-120 seconds (depending on app size)

### Output Size
Typical sizes:
- Hello World: ~3-10 MB
- HTNLib.Example: ~15-25 MB (self-contained, no runtime needed)

### Runtime Performance
- **Startup**: 3-10x faster
- **Memory**: 30-50% less
- **Execution**: Usually 0-10% faster (sometimes slower for reflection-heavy code)

## Troubleshooting

### Error: "Cannot find required library: libclang"
**Solution**: Install clang toolchain
```bash
# Linux
sudo apt-get install clang zlib1g-dev

# macOS
xcode-select --install
```

### Error: "AOT analysis warning IL3050"
**Solution**: The code uses reflection. Either:
1. Refactor to avoid reflection
2. Suppress warning if reflection is guarded:
```csharp
[UnconditionalSuppressMessage("AOT", "IL3050")]
```

### Large Binary Size
**Solution**: Enable additional trimming:
```xml
<PropertyGroup>
  <PublishAot>true</PublishAot>
  <StripSymbols>true</StripSymbols>
  <IlcOptimizationPreference>Size</IlcOptimizationPreference>
</PropertyGroup>
```

## Using HTNLib in Your NativeAOT Project

1. **Add the library reference:**
```bash
dotnet add reference path/to/HTNLib/HTNLib.csproj
```

2. **Enable NativeAOT in your project:**
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <PublishAot>true</PublishAot>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="../HTNLib/HTNLib.csproj" />
  </ItemGroup>
</Project>
```

3. **Build and publish:**
```bash
dotnet publish -c Release -r linux-x64
```

## Verification

To verify NativeAOT is working:

```bash
# After publishing, check if the executable is native:
# Linux/macOS:
file ./bin/Release/net8.0/linux-x64/publish/YourApp
# Should output: "ELF 64-bit LSB executable" (Linux) or "Mach-O" (macOS)

# Windows:
# Should be a standalone .exe without .dll files for the .NET runtime
```

## Further Reading

- [.NET NativeAOT Documentation](https://learn.microsoft.com/en-us/dotnet/core/deploying/native-aot/)
- [AOT Warnings](https://learn.microsoft.com/en-us/dotnet/core/deploying/native-aot/fixing-warnings)
- [Trimming Options](https://learn.microsoft.com/en-us/dotnet/core/deploying/trimming/trimming-options)
