# LinkLaunderer
An app to clean up URLs for sharing.

## Supported Platforms

|   | Platform | Status |
|:-:|:---------|:-------|
| ⚠️ | Android | Currently in development, working but unstable |
| ⛔ | iOS     | Future development |
| ⛔ | macOS   | Future development |
| ⛔ | Windows | Future development |

## Pre-releases

Every push to `main` publishes a GitHub pre-release containing a debug-signed Android APK named
`LinkLaunderer_<version>.apk`. Install it on a connected device with:

```sh
adb install LinkLaunderer_0.0.1-pre.<build>.apk
```

Pre-release APKs are signed with the CI runner's debug key; if a newer pre-release won't install over an older one, uninstall the old version first.
