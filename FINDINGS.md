# Test results and versions

The test system ran Devuan GNU/Linux 7 (Ceres), amd64, with Intel graphics and XWayland. The scripts use no systemd commands. Other Debian-based systems can use the same APT script. Package versions depend on the configured repositories.

## What worked

- Browser sign-in and license activation succeeded.
- The editor opened the sample catalog and a copy of a session with 29 Nikon NEF files. It displayed thumbnails, RAW previews, the histogram, and adjustment controls.
- Capture One exported two full-size sRGB JPEGs. An independent decoder read both files at 8071 × 5381 and 5504 × 6880 pixels.
- A clean installation reached the sign-in screen. The editing and export tests used the original activated test prefix.

OpenCL found no usable device. Processing ran on the CPU. We did not verify calibrated display output, tethering, printing, or long editing sessions.

## How the fixes work

The setup script extracts Capture One with innoextract. It installs Wine fonts and Arial because missing fonts caused a crash when Windows Presentation Foundation drew the welcome screen. It omits the Open With plugin because that plugin timed out. The initial settings disable the Resource Hub because its web view failed. Setup skips WebView2, camera drivers, and .NET Framework 4.7.2.

The launcher loads [Compat.cs](Compat.cs) as a compiled .NET startup hook. Harmony changes three behaviors in memory. The application binaries stay unchanged.

| Symptom | Cause and fix |
| --- | --- |
| Crash after activation in `LazyFileInfo` | Wine failed to find the virtual **This PC** folder. The hook asks the Windows shell for that folder by ID and supplies missing names. |
| Blank main viewer | Capture One received an empty display profile. The hook uses the bundled sRGB profile if the default profile file is missing. WPF hardware rendering remains enabled. |
| Repeated dialogs after export | The Windows notification service failed. Capture One retried every 250 ms. The hook suppresses Windows notifications. |

The hook depends on private method names in this build. A different version needs a new test.

## Tested versions

| Component | Version |
| --- | --- |
| Capture One Pro for Windows | 22, build 15.4.2.10 |
| Wine | 12.0-rc3, package `12.0~rc3~repack-1` for wine64, libwine, and wine-common |
| libz-mingw-w64 | `1.4+dfsg-1` |
| innoextract | `1.13.0-1+b2` |
| binutils and unzip | `2.47.50.20261212-1` and `6.0-32` |
| curl and ca-certificates | `8.24.0-1` and `20261130` |
| Bash and coreutils | `5.3-4+b2` and `9.12-0.3devuan1` |
| Mesa | `26.3.3-1` |
| Microsoft Visual C++ Redistributable x64 | 14.28.29325.2 |
| Microsoft .NET Desktop Runtime x64 | 6.0.5 |
| Microsoft.Net.Compilers.Toolset | 4.3.1 |
| Lib.Harmony | 2.3.3 |
| Microsoft Arial | 2.82 |

The tests used locally extracted Wine packages and local Arial files. The test system did not have `contrib` enabled. We checked the font filenames and file hashes against Debian's `ttf-mscorefonts-installer` 3.8.1. We did not install that package. APT uses the versions in your configured repositories.

Setup reads the application version from `CaptureOne.dll` and the .NET version from the bundled runtime filename. It does not check the Windows installer hash. Only the two NuGet downloads have pinned SHA-256 hashes.
