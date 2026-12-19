# LinkLaunderer
An app to clean up URLs for sharing.

## Supported Platforms

|   | Platform | Status |
|:-:|:---------|:-------|
| ⚠️ | Android | Currently in development, working but unstable |
| ⛔ | iOS     | Future development |
| ⛔ | macOS   | Future development |
| ⚠️ | Windows | Currently in development, working but unstable |

On Windows, LinkLaunderer registers as a share target, so links shared from
other apps are laundered the same way as on Android. The share target only
exists in the packaged (MSIX) build.

## Building and running

### Windows

A normal build is unpackaged, so the build output can be launched directly:

```powershell
dotnet build src/LinkLaunderer.App/LinkLaunderer.App.csproj `
  -f net11.0-windows10.0.19041.0 -c Debug
.\src\LinkLaunderer.App\bin\Debug\net11.0-windows10.0.19041.0\win-x64\LinkLaunderer.App.exe
```

To try the share target, build the packaged app, register the loose package
(Windows Developer Mode, no signing needed), and launch it from the Start menu
or with its AUMID:

```powershell
dotnet build src/LinkLaunderer.App/LinkLaunderer.App.csproj `
  -f net11.0-windows10.0.19041.0 -c Debug -p:WindowsPackageType=MSIX
Add-AppxPackage -Register `
  .\src\LinkLaunderer.App\bin\Debug\net11.0-windows10.0.19041.0\win-x64\AppxManifest.xml
```

`-p:PackageWindowsMSIX=true` produces the distributable self-contained MSIX in
`src/LinkLaunderer.App/AppPackages`. Use `-t:Rebuild` with it, because an
incremental build after a normal build can leave a `resources.pri` without the
merged WinUI resources, and the installed app then crashes on launch.

## Continuous integration

| Job | Runner | What it does |
|:----|:-------|:-------------|
| Build | Windows | Restores, compiles the solution, packages the Android APK and Windows MSIX, and uploads the test binaries and unsigned packages. |
| Test | Linux | Runs the prebuilt unit-test binaries. |
| Sign Android APK | Linux | Re-signs the APK produced by Build with the persistent keystore. |
| Sign Windows MSIX | Windows | Signs the MSIX produced by Build with Azure Trusted Signing when it is configured. |
| Publish pre-release | Linux | Publishes the APK and MSIX on pushes to `main`. |

Build must run on Windows because it compiles the iOS, Mac Catalyst and Windows
target frameworks and packages the MSIX. Windows signing also uses a Windows
runner, while tests and APK signing run on Linux, which is cheaper.

## Pre-releases

Every push to `main` publishes a GitHub pre-release containing:

- `LinkLaunderer_<version>.apk`
- `LinkLaunderer_<version>_x64.msix`

where `<version>` is `0.0.<build>`.

Install the APK on a connected device with:

```sh
adb install LinkLaunderer_0.0.<build>.apk
```

Install the x64 MSIX on Windows 10 1809 (build 17763) or later by opening it,
or with:

```powershell
Add-AppxPackage .\LinkLaunderer_0.0.<build>_x64.msix
```

The packages are intended for sideloading. Pre-release APKs are signed with the
project's persistent CI keystore, so a newer pre-release installs over the
previous one. The MSIX is self-contained, so it does not require the .NET or
Windows App SDK runtimes to be installed. It is signed when Azure Trusted
Signing is configured (see below); when it is not configured, enable Windows
Developer Mode or sign the package with a trusted certificate before installing
it.

> If you compiled the APK yourself or are using an older build, you may need to
> uninstall and reinstall to upgrade. Future upgrades should not encounter this
> issue as long as they're coming from the same source.

### Android signing secrets

The Build job compiles and packages the APK. The Android job then re-signs it with a keystore
stored in these repository secrets, so every release is signed with the same key and can install
over the previous one:

| Secret | Description |
|:-------|:------------|
| `ANDROID_KEYSTORE` | The keystore file, base64-encoded |
| `ANDROID_KEY_ALIAS` | Alias of the signing key inside the keystore |
| `ANDROID_KEY_PASSWORD` | Password for the signing key |
| `ANDROID_KEYSTORE_PASSWORD` | Password for the keystore itself |

To create `ANDROID_KEYSTORE`, base64-encode an existing keystore:

```powershell
[Convert]::ToBase64String([IO.File]::ReadAllBytes("release.keystore")) | Set-Clipboard
```

All four secrets are required. The Android job fails when a secret is missing, the keystore can't be decoded, or no signed APK is produced.
Note that pull requests from forks don't receive secrets, so their Android job fails too.

### Windows signing

The Windows job signs the MSIX with [Azure Trusted Signing](https://learn.microsoft.com/azure/trusted-signing/)
when these repository secrets and variables are configured:

| Kind | Name | Description |
|:-----|:-----|:------------|
| Secret | `AZURE_TENANT_ID` | Entra tenant ID |
| Secret | `AZURE_CLIENT_ID` | App registration client ID; its presence enables signing |
| Secret | `AZURE_CLIENT_SECRET` | App registration client secret |
| Variable | `TRUSTED_SIGNING_ENDPOINT` | Trusted Signing endpoint, such as `https://eus.codesigning.azure.net/` |
| Variable | `TRUSTED_SIGNING_ACCOUNT` | Trusted Signing account name |
| Variable | `TRUSTED_SIGNING_PROFILE` | Certificate profile name |

The certificate subject must match the `Publisher` in
`src/LinkLaunderer.App/Platforms/Windows/Package.appxmanifest`, otherwise SignTool fails
with `SignerSign() failed ... 0x8007000B`. The checked-in publisher is
`CN=ParkerReno.net, O=ParkerReno.net, L=Woodinville, S=Washington, C=US, PostalCode=98077`;
update both together if the certificate changes.

When `AZURE_CLIENT_ID` is not set, the Windows job publishes an unsigned MSIX and adds a
warning to the workflow log. Pull requests from forks also publish an unsigned MSIX because
they don't receive the Azure secrets.
