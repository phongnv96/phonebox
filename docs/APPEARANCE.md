# Appearance

Appearance is optional. Existing settings without appearance overrides retain their original theme, spacing,
widget-specific padding and responsive corner radii.

## Desktop editor

Open **General → Appearance** for global defaults. Choose a surface preset, then adjust:

| Setting | Range | Scope |
|---|---|---|
| Font | Original / sans / rounded / condensed / serif / mono | Global, page, widget |
| Font size | 50–200% | Global, page, widget |
| Corner radius | 0–32 CSS pixels | Global, page, widget |
| Widget spacing | 0–24 CSS pixels | Global, page |
| Widget inner padding | 0–24 CSS pixels | Global, page, widget |
| Page edge padding | 0–32 CSS pixels | Global, page |
| Widget border | Inherit / on / off | Global, page, widget |
| Widget shadow | Inherit / on / off | Global, page, widget |
| Wallpaper | Inherit / none / built-in wallpaper | Global, page |

Use **Show live appearance preview** and choose a page to see unsaved settings in the real panel renderer.
Save applies changes to connected phones. The preview does not save the settings by itself.

In **Pages**, open **Page appearance** to override global defaults. Select a widget and open **Widget appearance**
in its inspector to override that page. Widget duplication and page export/import keep these settings; Smart Stack
children inherit their stack's appearance.

## Presets and inheritance

- **Original appearance** restores the original renderer at that scope, including responsive corners and each
  widget's original padding. It can restore one original page or widget underneath a customized global preset.
- **Rounded cards** uses 18px corners, 12px spacing/padding, borders and no shadow.
- **Flat surfaces** uses solid surfaces, 12px corners/spacing/padding, no border and no shadow. Radius and spacing
  remain independent controls: a flat surface can have rounded corners.
- **Glass cards** uses a pale see-through film with a light edge, 18px corners and no shadow, so a wallpaper shows through.
  Pair it with a page that has few widgets.
- **Content only** uses transparent surfaces, square corners, 12px spacing/padding and no border/shadow.
- **Seamless panel** uses square corners, zero grid spacing, 12px inner padding and borders.

Choosing a preset replaces overrides at that scope. Individual adjustments then override its defaults. **Inherit**
on an individual control removes only that explicit adjustment, restoring the preset/parent value.
**Reset to inherited appearance** removes all appearance overrides at that scope.

Theme and accent remain under Display. Flat removes decorative surface gradients/blur/shadow defaults while
retaining meaningful content such as album art, signal-meter colors and circular dials. Explicit shadow and border
choices take precedence over a preset. Page edge padding always reserves the device safe area and page-navigation
space. Grid spacing uses CSS grid gap, keeping widget coordinates unchanged.

## Wallpapers

### Your own picture or clip

Put a png, jpg, webp, gif, mp4 or webm file (200 MB at most; big files take memory on the phone, so keep them as small as looks good) into the `wallpapers` folder beside `config.json` (the
Wallpaper list shows its full path under the picker), reopen the page's appearance and choose it under **My pictures and
clips**. Only the file name is saved (`"wallpaper": "file:clip.mp4"`); the agent serves nothing but plain files from that
folder, and the phone gets them over the same USB or paired Wi-Fi link as everything else. A darkening layer keeps card
text readable. Page and global scope only, like the built-in ones.

Instead of copying a file there you can drop it (a file with the same name is replaced, so the list keeps one entry per name; an open panel shows the new picture after it reloads) on the **Drop a picture or clip here** box under the picker (or click it to
choose one). Once a file is chosen, a frame in the shape of the car screen shows what the panel will show: **drag the
picture** to pick the part you want in view and use **Zoom** to come closer; **Reset framing** undoes both. The panel
crops exactly like the frame (`wallpaperX` and `wallpaperY` in percent, `wallpaperZoom` 100 to 300, page and global
scope). A wide screen shows a slice of a 16:9 picture, so dragging up or down decides which slice.

Only the clip of the page in view plays (the rest wait paused), so many pages with clips cost no more than one.

On a car-screen cast keep clips short, slow and soft: video is the costliest thing the panel can show, and fast or
detailed motion is what an H.264 stream of about 6 Mbit/s turns blocky. A still picture costs nothing. Pictures and clips
are your own to choose; PhoneBox bundles none, so check the licence of anything you download.

The last three were inspired by the dark, neon and night-drive themes on 4kwallpapers.com's dual-monitor collection. None of its pictures (game art, cars, people) is licensed for reuse, so nothing from there is bundled: these are drawn from gradients.

A wallpaper is a layer behind the page's widgets. On a wallpaper, widget cards get a darker translucent fill so light
text stays readable; **Content only** surfaces stay transparent, so pick a calm wallpaper with them. A page can choose
its own wallpaper or **No wallpaper** to drop the global one. The **Original appearance** preset also clears it.

| Id | Name | Kind | Source (license) |
|---|---|---|---|
| `moonlit` | Moonlit | Gradient | [uiGradients](https://github.com/Ghosh/uiGradients) "Moonlit Asteroid" (MIT) |
| `royal` | Royal | Gradient | uiGradients "Royal" (MIT) |
| `frost` | Frost | Gradient | uiGradients "Frost", darkened (MIT) |
| `bliss` | Purple bliss | Gradient | uiGradients "Purple Bliss", darkened (MIT) |
| `witching` | Witching hour | Gradient | uiGradients "Witching Hour", darkened (MIT) |
| `nord` | Nord | Gradient and glows | [Nord](https://github.com/nordtheme/nord) palette (MIT) |
| `mocha` | Catppuccin | Gradient and glows | [Catppuccin](https://github.com/catppuccin/catppuccin) Mocha palette (MIT) |
| `dracula` | Dracula | Gradient and glows | [Dracula](https://github.com/dracula/dracula-theme) palette (MIT) |
| `tokyo` | Tokyo night | Gradient and glows | [Tokyo Night](https://github.com/enkia/tokyo-night-vscode-theme) palette (MIT) |
| `rosepine` | Rosé Pine | Gradient and glows | [Rosé Pine](https://github.com/rose-pine/rose-pine-theme) palette (MIT) |
| `blueprint` | Blueprint | Fine grid | After the "Blueprint grid" in [CSS3 Patterns](https://github.com/leaverou/css3patterns) (MIT), dimmed |
| `aurora` | Aurora | Slow drift | PhoneBox, from the panel's own teal, lime and violet |
| `nebula` | Nebula | Slow drift | PhoneBox, colors after uiGradients "Cosmic Fusion" (MIT) |
| `sunrays` | Sun rays | Slow drift | PhoneBox (original); light rays turning once in 80 s |
| `nightdrive` | Night drive | Slow drift | PhoneBox (original); tail- and headlight bokeh sliding past, one screen in 60 s |
| `neoncity` | Neon city | Slow drift | PhoneBox (original); magenta, cyan and violet washes sliding past, one screen in 100 s |
| `ambient` | Accent glow | Slow drift | PhoneBox, follows the accent color |

The drifting wallpapers turn once every four minutes. They move in small steps on the panel's existing 250 ms tick, not
with a CSS animation, which would make the WebView draw a frame on every display refresh; they stop when the panel is
hidden, idle or on the night screen, and stay still when the device asks for reduced motion. All wallpapers are dark
with soft edges, so they cost little when the panel is streamed as video (for example to a car screen).

Only these built-in ids are stored. A wallpaper is never an image URL or CSS from the settings file, and the panel
loads nothing from the network for it. Themes of sensor-panel apps such as turing-smart-screen-python and Lively
Wallpaper (both GPL-3.0) were looked at for ideas only; none of their code or images are included.

## Configuration

The same optional object is supported at `display.appearance`, `pages[].appearance` and
`pages[].widgets[].appearance`. Grid spacing and page edge padding are ignored at widget scope.

```json
{
  "display": {
    "appearance": {
      "style": "flat",
      "font": "sans",
      "fontScale": 120,
      "radius": 18,
      "gap": 12,
      "padding": 10,
      "border": false,
      "shadow": false,
      "wallpaper": "aurora"
    }
  }
}
```

Supported style values are `default`, `cards`, `flat`, `borderless`, `glass` and `seamless`. `wallpaper` takes `none` or an
id from the table above and is ignored at widget scope. Supported font values are
`default`, `sans`, `rounded`, `condensed`, `serif` and `mono`, and `fontScale` is clamped between `50` and `200`.
Omitted/null properties inherit. Zero and false are explicit choices. Imported numeric values are bounded;
unknown style or font names are discarded, and appearance does not accept arbitrary CSS.
