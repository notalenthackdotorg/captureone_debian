# Capture One 22 Linux Guide and Scripts

Tired of having your photos mangled by C1 under Windows or OSX? Now C1 can trash your stuff in Linux too! The most recent C1 (15.x / C1 22) seems to (mostly) work on Debian without crashing (often). It's stable enough for me to not use the Mac at least.

Other versions of C1 may or may not work, this is the only version I have a license for.

**This repo does not contain any Capture One software. You must supply this yourself!**

## Gotchas

1. Hardware acceleration doesn't work, although it performs fairly well on a modern CPU alone
2. I couldn't get it to use anything other than sRGB as a color space
3. It requires external dependencies (a font, Lib.Harmony, MSFT .Net toolset), so treat them with the suspicion they deserve
4. Other C1 versions weren't tested. If you have luck with different versions open an issue or PR and I'll add them.

## Installation

1. Install the dependencies (see below)
2. Run the setup script
3. Activate C1 when it says

## Dependencies

1. You need the C1 15.x Windows installer. Visit the official Capture One site, log in, get the version you're entitled to.
2. Arial font. See below.
3. Wine
4. Lib.Harmony - https://github.com/pardeike/Harmony
5. The .Net compiler toolset.

4 & 5 are fetched from Nuget, or you can install them yourself.

### Arial Font

* Debian puts the *ttf-mscorefonts-installer* in the "contrib" repo: https://packages.debian.org/sid/ttf-mscorefonts-installer
* Ubuntu puts it in the "multiverse" repo: https://packages.ubuntu.com/noble/ttf-mscorefonts-installer

You'll need to edit the appropriate file in */etc/apt/sources.list* or */etc/apt/sources.list.d/*, or get it from elsewhere. The font package is a self extracting zip / executable, just use *unzip* or something for it.

You can also get it from Sourceforge or any number of other sites.

### Distro Dependencies / Packages

Run the install-deps script (or read it and do it yourself)

```sh
sudo ./install-deps
```
Or, if you want to deal with the font situation yourself:

```sh
sudo ./install-deps --no-fonts
export ARIAL_DIR="$HOME/Fonts/Arial"
```

## 3. Install Capture One

Run the installer with the --installer option:

```sh
./setup --installer "$HOME/Downloads/CaptureOne22.Win.15.4.2.10.exe"
```
Run C1 and activate it when it tells you:

```sh
./capture-one
```

* Setup calls *fetch-deps* to download and verify the compiler and Lib.Harmony from NuGet
* Visual C++ and .NET runtimes from your installer
* It copies Arial from the local font directory.

Activate it when it tells you, and after that you'll need to give C1 your serial as normal. If you're just experimenting don't forget to deactivate your host on the C1 website when done.

## Test C1

Run *./capture-one* to start the editor. It can take a filename as an argument as well:

```sh
./capture-one "~/Pictures/Test/Test.cosessiondb"
./capture-one "~/Pictures/Test/photo.NEF"
```

## Troubleshooting

- *Wine needs 32-bit Windows support* The Microsoft installers use 32-bit code, because MSFT. You'll need to use a WoW64 Wine build
- *Try another Wine build*
- *Blank viewer or incorrect colors* Start the editor with *./capture-one* so it loads the fixes. It uses sRGB
