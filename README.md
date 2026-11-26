<div align="center">

# ☯️ Zen Snip & OCR

### Instant Offline Screen Text Extractor & Pixel Color Picker for Windows

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%2F%2011-0078D4?style=for-the-badge&logo=windows)](https://github.com/836982756578/Zen-SnipOCR)
[![Portable](https://img.shields.io/badge/Distribution-Portable%20.exe-10B981?style=for-the-badge)](https://github.com/836982756578/Zen-SnipOCR/releases/latest)
[![Languages](https://img.shields.io/badge/Languages-English%20%7C%20T%C3%BCrk%C3%A7e-38BDF8?style=for-the-badge)](#key-features)
[![License](https://img.shields.io/badge/License-MIT-F59E0B?style=for-the-badge)](LICENSE)
[![Latest Release](https://img.shields.io/github/v/release/836982756578/Zen-SnipOCR?label=Download%20Latest&style=for-the-badge&color=00BFA5)](https://github.com/836982756578/Zen-SnipOCR/releases/latest)

<br />

<img src="docs/screenshots/showcase.png" alt="Zen Snip & OCR Showcase" width="100%" />

</div>

---

## Overview

**Zen Snip & OCR** is a featherweight (~2 MB RAM) Windows system-tray utility that lets you extract uncopyable text from images, videos, protected PDFs, or error dialogs using the native offline Windows OCR engine — and includes a precision pixel color eyedropper (HEX & RGB) accessible from any screen via global hotkeys.

---

## Key Features

| Feature | Description |
| :--- | :--- |
| ✂️ **Instant Offline OCR (`Ctrl + Shift + S`)** | Draw a rectangle over any region on your screen to extract text straight to your clipboard using Windows' built-in local OCR engine. |
| 📷 **Automatic Screenshot Fallback** | Captures the selected region to the clipboard as an image as well, ready to paste directly into chat apps or editors. |
| 🎨 **Precision Color Eyedropper (`Ctrl + Shift + C`)** | Hover over any pixel to preview its live swatch, **HEX**, and **RGB** values, then click once to copy the HEX code. |
| 🔔 **Modern Floating HUD** | Clean, non-intrusive on-screen pill notification confirms copied text snippets or color codes immediately. |
| 🌐 **English & Turkish (`EN / TR`) UI** | Built-in bilingual system-tray menu, overlay prompts, HUD notifications, and dialogs with a one-click `EN / TR` language toggle. |
| 🔒 **100% Local & Private** | Zero cloud APIs or external uploads — everything runs offline on your machine. |
| 🪶 **Ultra-Lightweight Tray App** | Periodic memory trimming keeps footprint around ~2 MB RAM; single portable `.exe` with no installer. |

---

## Global Shortcuts

| Shortcut | Action |
| :--- | :--- |
| **`Ctrl + Shift + S`** | Start Screen Snip & Offline OCR Text Copy |
| **`Ctrl + Shift + C`** | Start Pixel Color Picker / Eyedropper (HEX & RGB) |
| **`Esc`** | Cancel active overlay selection |

---

## Installation & Usage

1. Download the latest **`ZenSnip.exe`** from the [Releases](https://github.com/836982756578/Zen-SnipOCR/releases/latest) page.
2. Double-click `ZenSnip.exe` to start it silently in the Windows system tray.
3. Press **`Ctrl + Shift + S`** to snip and extract text, or **`Ctrl + Shift + C`** to pick any pixel color.
4. Right-click the **☯️** tray icon to trigger actions or click **🌐 Language: EN / TR** to switch between English and Turkish anytime.

---

## Build from Source

Requires Windows 10/11 with the built-in .NET Framework 4.x C# compiler (`csc.exe` — no Visual Studio installation required):

```powershell
git clone https://github.com/836982756578/Zen-SnipOCR.git
cd Zen-SnipOCR
.\build.ps1
```

This compiles `ZenSnip.exe` directly in the repository root.

---

## License

This project is licensed under the **MIT License** — see the [LICENSE](LICENSE) file for details.

Developed by **[Serkan ŞENTÜRK](https://github.com/836982756578)** · © 2026 All Rights Reserved.
