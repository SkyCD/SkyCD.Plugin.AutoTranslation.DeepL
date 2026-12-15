# SkyCD.Plugin.AutoTranslation.DeepL

Adds DeepL to SkyCD. Configure its methods under **Options → Auto Translators**, then select a configured translator in the plugin that uses it.

The .NET 10 build expects the SkyCD host source in `.host/SkyCD`. Set `SkyCDHostRoot` to use another checkout.

```sh
git clone https://github.com/SkyCD/SkyCD .host/SkyCD
dotnet restore SkyCD.Plugin.AutoTranslation.DeepL.slnx --locked-mode
dotnet test SkyCD.Plugin.AutoTranslation.DeepL.slnx -c Release --no-restore
dotnet pack src/SkyCD.Plugin.AutoTranslation.DeepL -c Release --no-restore
```
