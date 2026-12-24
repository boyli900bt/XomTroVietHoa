# Code signing policy

**Status: `XomTroVietHoa.exe` is not digitally signed yet.** This page describes how releases will be signed once a certificate is available. We are applying to the [SignPath Foundation](https://signpath.org/) program for open source projects.

Once the application is approved, the following applies to signed releases:

> Free code signing provided by [SignPath.io](https://about.signpath.io/), certificate by [SignPath Foundation](https://signpath.org/)

## What gets signed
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
