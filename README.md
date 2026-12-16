[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.AutoTranslation.DeepL?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.AutoTranslation.DeepL?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.AutoTranslation.DeepL/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.AutoTranslation.DeepL/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.AutoTranslation.DeepL/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.AutoTranslation.DeepL/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.AutoTranslation.DeepL/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# DeepL

Translate text in your catalog automatically with [DeepL](https://www.deepl.com), a machine translation service. This plugin makes DeepL available to SkyCD's automatic translation features, so text can be translated without leaving the app. You need a DeepL account and an API key; the free plan works for modest use.

![The DeepL page under Options, Auto Translators](.github/images/SkyCD.Plugin.AutoTranslation.DeepL-options.png)

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "DeepL" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.AutoTranslation.DeepL.<version>.nupkg` from the [releases page](https://github.com/SkyCD/SkyCD.Plugin.AutoTranslation.DeepL/releases).
2. Rename the package to `.zip`, extract it, and copy the plugin file from `lib/net10.0` into a new folder under your SkyCD plugin folder (set under **Options → Plugins → Plugin folder**).
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

## Usage

1. Open **Options → Auto Translators → DeepL**.
2. Under **Method**, choose **DeepL API Free** or **DeepL API Pro**. Both are plans of the [DeepL API](https://www.deepl.com/en/api); Free has a monthly character limit and needs no billing details, Pro is billed per character.
3. Choose **Open DeepL API keys**, sign in to DeepL, create an API key for the plan you picked, and paste it into **API key**.
4. Choose **Test**. SkyCD sends a short sample translation and reports whether the key works. The test may use your plan quota or incur charges.
5. Choose **Save**. A method counts as configured once its API key is saved, and translation features offer it for translating your text.

## Configuration

All settings live on the DeepL page under **Options → Auto Translators**:

- **Method**: picks the plan to use. Each plan keeps its own saved API key, so you can store both and switch between them.
- **API key**: the key for the selected plan. Translation fails with a reminder to enter it if the field is empty.
- **Test**: verifies the selected plan with a live sample request. Outcomes are reported separately: rejected key, quota or rate limit, network failure, timeout, or an unusable response.

## Limits

- Translation needs an internet connection; there is no offline mode.
- Requests carry at most 25 text values and stay under a 128 KB request size. SkyCD splits larger work into several requests automatically. A single value larger than the limit is rejected before it is sent.
- Each request times out after 20 seconds.
- The Free plan has a monthly character limit set by DeepL; check your account for current limits.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.AutoTranslation.DeepL/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK; check out [SkyCD](https://github.com/SkyCD/SkyCD) at `main` under `.host/SkyCD` (or point the MSBuild property `SkyCDHostRoot` at that checkout); restore requires access to the SkyCD GitHub Packages feed.
- Build and test:

```sh
dotnet restore SkyCD.Plugin.AutoTranslation.DeepL.slnx --locked-mode
dotnet test SkyCD.Plugin.AutoTranslation.DeepL.slnx -c Release --no-restore
dotnet pack src/SkyCD.Plugin.AutoTranslation.DeepL -c Release --no-restore
```