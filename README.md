# hkmod-GameLibsTemplate

A Hollow Knight: Silksong mod.

```sh
dotnet build # uses the default target specified in GameTemplate.csproj
dotnet build -f hk1512620
dotnet build -f hk1578
dotnet build -f "" # build every supported version

dotnet pack # builds the nuget package in bin/Release/ModName.0.1.0.nupkg
```