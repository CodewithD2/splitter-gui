<div align="center">

<img src="assets/icon-512.png" width="128" alt="Splitter icon">

# Splitter

**Split huge files into fixed-size parts — with a clean, simple Windows app.**

[![Release](https://img.shields.io/github/v/release/CodewithD2/splitter-gui?style=flat-square&color=4f46e5)](https://github.com/CodewithD2/splitter-gui/releases/latest)
![Platform](https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-0ea5e9?style=flat-square)
![Size](https://img.shields.io/badge/exe-~100%20KB-22c55e?style=flat-square)
[![License](https://img.shields.io/github/license/CodewithD2/splitter-gui?style=flat-square&color=64748b)](LICENSE)

[**⬇ Download**](https://github.com/CodewithD2/splitter-gui/releases/latest) · [Features](#features) · [How to use](#how-to-use) · [Build](#build-from-source) · [العربية](#بالعربي)

<img src="docs/main.png" alt="Splitter main window" width="600">

</div>

---

## Why?

Some drives and file systems can't hold a single 40 GB file (FAT32 tops out at 4 GB), and some tools — like PS4/PS5 package installers — expect big `.pkg` files as numbered `.pkgpart` pieces. **Splitter** does exactly that, without the command line.

## Features

- 🖱️ **Drag & drop** — drop a file on the window (or on the exe itself)
- 📏 **Any part size** — type it in MB, or pick 1 / 2 / 3 / 4 / 15 GB
- 💾 **Free-space check** before starting, so you never end up with half a split
- 📊 **Live progress** — percentage, current part, speed and time left
- ⏹️ **Cancel any time** — the half-written part is cleaned up
- 🛡️ **Asks before overwriting** existing parts
- 🌍 **Arabic interface** and full support for Arabic / Unicode file names
- 📦 **One tiny exe** — no installer, nothing to install; runs on any Windows 10/11 (.NET Framework 4.8 is built in)

<div align="center">
<img src="docs/about.png" alt="About dialog" width="380">
</div>

## How to use

1. [Download `SplitterGui.exe`](https://github.com/CodewithD2/splitter-gui/releases/latest) and run it.
2. Click **اختيار...** (Choose) or drag your file onto the window.
3. Set the part size — e.g. **3 GB**.
4. Click **ابدأ التقسيم** (Start).

Parts are saved in a `parts` folder next to the original (you can change it):

```
MyGame.pkg  (41.6 GB)
└── parts/
    ├── MyGame_001.pkgpart   3 GB
    ├── MyGame_002.pkgpart   3 GB
    ├── ...
    └── MyGame_014.pkgpart   2.6 GB
```

> **Sizes are decimal:** 1 MB = 1,000,000 bytes, so a "3 GB" part is exactly 3,000,000,000 bytes.

### Putting the file back together

PS4/PS5 package installers read `.pkgpart` files directly. To rebuild the original yourself:

```powershell
cmd /c copy /b "MyGame_001.pkgpart+MyGame_002.pkgpart+MyGame_003.pkgpart" MyGame.pkg
```

> Windows may show a **SmartScreen** warning the first time because the exe isn't code-signed. Click **More info → Run anyway**.

## Build from source

You need **Visual Studio 2022 or newer** (any edition) — only for its C# compiler. No .NET SDK required.

```powershell
git clone https://github.com/CodewithD2/splitter-gui.git
cd splitter-gui
powershell -ExecutionPolicy Bypass -File build.ps1
```

The exe lands in `bin\SplitterGui.exe`.

To regenerate the icon (optional, needs [uv](https://docs.astral.sh/uv/)):

```powershell
uv run --no-project --with pillow tools/make_icon.py
```

### Project layout

| Path | What it is |
|---|---|
| `SplitterGui.cs` | The whole app — split engine, main window and About box |
| `build.ps1` | One-command build with Visual Studio's `csc` |
| `assets/` | App icon (`.ico` + 512 px PNG) |
| `tools/make_icon.py` | Draws the icon |
| `docs/` | Screenshots for this page |

## Credits

The `.pkgpart` naming and size rules follow an existing open-source command-line `splitter` tool, so parts made by either one are identical. This GUI is a separate, from-scratch C# implementation.

## Author

**Diaa Eldin Atya**

- GitHub: [@CodewithD2](https://github.com/CodewithD2)
- Email: [diaa2.eldin.atya@gmail.com](mailto:diaa2.eldin.atya@gmail.com)

If this saved you some time, a ⭐ on the repo is appreciated!

## License

[MIT](LICENSE) © 2026 Diaa Eldin Atya

---

<div dir="rtl">

## بالعربي

**Splitter** برنامج صغير لويندوز بيقسم الملفات الكبيرة (زي ملفات الألعاب `.pkg`) لأجزاء بحجم ثابت بامتداد `.pkgpart`.

### المميزات

- اسحب الملف وارميه على البرنامج
- اختار حجم الجزء بالـ MB أو من القائمة (1 / 2 / 3 / 4 / 15 جيجا)
- بيتأكد إن المساحة كفاية قبل ما يبدأ
- شريط تقدم فيه النسبة والسرعة والوقت المتبقي
- تقدر تلغي في أي وقت
- بيدعم أسماء الملفات العربي
- ملف `exe` واحد صغير، مش محتاج تسطيب أي حاجة

### الاستخدام

1. نزّل `SplitterGui.exe` من [صفحة الإصدارات](https://github.com/CodewithD2/splitter-gui/releases/latest)
2. اختار الملف أو اسحبه على البرنامج
3. حدد حجم الجزء
4. دوس **ابدأ التقسيم**، والأجزاء هتتحفظ في فولدر `parts` جنب الملف

لو ويندوز طلعلك تحذير SmartScreen، دوس **More info** وبعدين **Run anyway**.

</div>
