# Code signing policy

**Status: `XomTroVietHoa.exe` is not digitally signed.** Windows may show a SmartScreen warning the first time you open it. To check your download, compare its SHA256 with the one on the [launcher release page](https://github.com/boyli900bt/XomTroVietHoa/releases/tag/launcher).

If a certificate becomes available later, the rules below apply to signed releases.

## What would be signed
Only `XomTroVietHoa.exe`, built from the source code in [`launcher`](launcher) by the [Build launcher](.github/workflows/build-launcher.yml) workflow on GitHub Actions. Translation packages and game files are not signed.

## Team roles
- Author, reviewer and approver: [boyli900bt](https://github.com/boyli900bt)

Changes proposed by anyone else are reviewed by the maintainer before merging. Every signing request is approved manually by the maintainer.

## Privacy
The launcher has no telemetry and does not collect personal information. It connects to:
- GitHub, to download the game list, images, translation packages, and a new launcher version when you click the update button;
- xomtroviethoa.com, to download the game list if GitHub cannot be reached;
- Steam's image servers, to download game images.

As with any download, these services can see your IP address and the launcher's version in the request. See the [GitHub privacy statement](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement) and the [Steam privacy policy](https://store.steampowered.com/privacy_agreement/).

## System changes and uninstalling
The launcher copies translation files into the game folder you choose, after backing up the original files to `%LOCALAPPDATA%\XomTroVietHoa`. The uninstall button restores them. Some packages include their own installer, which the launcher starts when you install that translation.

The launcher itself needs no installation. To remove it, uninstall the translations first, then delete `XomTroVietHoa.exe` and the folder `%LOCALAPPDATA%\XomTroVietHoa`.
