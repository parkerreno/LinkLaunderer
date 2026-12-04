# LinkLaunderer
An app to clean up URLs for sharing.

## Supported Platforms

|   | Platform | Status |
|:-:|:---------|:-------|
| ⚠️ | Android | Currently in development, working but unstable |
| ⛔ | iOS     | Future development |
| ⛔ | macOS   | Future development |
| ⛔ | Windows | Future development |

## Continuous integration

| Job | Runner | What it does |
|:----|:-------|:-------------|
| Build | Windows | Restores, compiles the solution, packages the Android APK, and uploads the test binaries and APK. |
| Test | Linux | Runs the prebuilt unit-test binaries. |
| Sign Android APK | Linux | Re-signs the APK produced by Build with the persistent keystore. |
| Publish pre-release | Linux | Publishes the signed APK on pushes to `main`. |

Only the Build job needs Windows, because it compiles the iOS, Mac Catalyst and Windows target
frameworks. Tests and APK signing run on Linux, which is cheaper.

## Pre-releases

Every push to `main` publishes a GitHub pre-release containing a signed Android APK named
`LinkLaunderer_<version>.apk`, where `<version>` is `0.0.<build>`. Install it on a connected
device with:

```sh
adb install LinkLaunderer_0.0.<build>.apk
```

Pre-release APKs are signed with the project's persistent CI keystore, so a newer pre-release
installs over the previous one.  If you compiled the apk yourself or are using an older build, you may need to uninstall and reinstall to upgrade.  Future upgrades should not encounter this issue as long as they're coming from the same source.

### Signing secrets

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
