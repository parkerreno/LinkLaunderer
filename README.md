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

Every push to `main` publishes a GitHub pre-release containing a signed Android APK named
`LinkLaunderer_<version>.apk`. Install it on a connected device with:

```sh
adb install LinkLaunderer_0.0.1-pre.<build>.apk
```

Pre-release APKs are signed with the project's persistent CI keystore, so a newer pre-release
installs over the previous one.  If you compiled the apk yourself or are using an older build, you may need to uninstall and reinstall to upgrade.  Future upgrades should not encounter this issue as long as they're coming from the same source.

### Signing secrets

The Android job signs with a keystore stored in these repository secrets:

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
Note that pull requests from forks don't receive secrets, so their Android builds fail too.
