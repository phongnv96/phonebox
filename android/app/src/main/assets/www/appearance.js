// Shared by the panel and desktop editor. Omitted values preserve the original look.
(() => {
  'use strict';
  const presets = Object.freeze({
    default: {},
    cards: { radius: 18, gap: 12, padding: 12, border: true, shadow: false },
    flat: { radius: 12, gap: 12, padding: 12, border: false, shadow: false },
    borderless: { radius: 0, gap: 12, padding: 12, border: false, shadow: false },
    glass: { radius: 18, gap: 12, padding: 12, border: true, shadow: false },
    seamless: { radius: 0, gap: 0, padding: 12, border: true, shadow: false },
  });
  const fonts = Object.freeze({
    default: '',
    sans: 'Roboto, "Segoe UI", system-ui, sans-serif',
    rounded: '"SF Pro Rounded", "Hiragino Maru Gothic ProN", Quicksand, Nunito, "Trebuchet MS", Roboto, system-ui, sans-serif',
    condensed: '"Roboto Condensed", "Arial Narrow", "Liberation Sans Narrow", sans-serif',
    serif: 'Georgia, "Times New Roman", "Noto Serif", serif',
    mono: '"Roboto Mono", "Cascadia Mono", ui-monospace, SFMono-Regular, Menlo, Consolas, monospace',
  });
  const limits = { radius: 32, gap: 24, padding: 24, pagePadding: 32 };
  // which part of a picture or clip wallpaper stays in view (percent) and how far it is zoomed in
  const fitLimits = { wallpaperX: [0, 100], wallpaperY: [0, 100], wallpaperZoom: [100, 300] };
  // Dark, low-detail page backgrounds: they stream well to car screens (few edges for the video encoder) and keep light
  // widget text readable. Credits are in docs/APPEARANCE.md. `moving` layers drift from drift(), never a CSS animation.
  const glow = (at, rgba, size = '55% 75%') => 'radial-gradient(' + size + ' at ' + at + ', ' + rgba + ', transparent 70%)';
  const wallpapers = Object.freeze({
    none: { css: '' },
    moonlit: { css: 'linear-gradient(120deg, #0f2027, #203a43 55%, #2c5364)' },
    royal: { css: 'linear-gradient(120deg, #141e30, #243b55)' },
    frost: { css: 'linear-gradient(120deg, #000428, #00305c 60%, #004e92)' },
    bliss: { css: 'linear-gradient(120deg, #360033, #12324a 60%, #0b8793)' },
    witching: { css: 'linear-gradient(120deg, #240b36, #4a0d33 60%, #7a1030)' },
    nord: { css: glow('80% 20%', 'rgba(136,192,208,.22)') + ', ' + glow('10% 100%', 'rgba(94,129,172,.25)') + ', linear-gradient(160deg, #2e3440, #242933)' },
    mocha: { css: glow('82% 25%', 'rgba(203,166,247,.2)') + ', ' + glow('12% 95%', 'rgba(137,180,250,.16)') + ', linear-gradient(160deg, #1e1e2e, #11111b)' },
    dracula: { css: glow('85% 20%', 'rgba(189,147,249,.2)') + ', ' + glow('8% 100%', 'rgba(255,121,198,.13)') + ', linear-gradient(160deg, #282a36, #191a21)' },
    tokyo: { css: glow('80% 15%', 'rgba(122,162,247,.2)') + ', ' + glow('15% 100%', 'rgba(187,154,247,.14)') + ', linear-gradient(160deg, #1a1b26, #16161e)' },
    rosepine: { css: glow('80% 20%', 'rgba(196,167,231,.17)') + ', ' + glow('10% 100%', 'rgba(235,188,186,.11)') + ', linear-gradient(160deg, #191724, #12101a)' },
    blueprint: { css: 'linear-gradient(rgba(120,170,255,.13) 1px, transparent 1px) -1px -1px / 80px 80px, linear-gradient(90deg, rgba(120,170,255,.13) 1px, transparent 1px) -1px -1px / 80px 80px, linear-gradient(rgba(120,170,255,.05) 1px, transparent 1px) -1px -1px / 16px 16px, linear-gradient(90deg, rgba(120,170,255,.05) 1px, transparent 1px) -1px -1px / 16px 16px, linear-gradient(160deg, #0d1b2a, #08121d)' },
    // the moving layers are a square that rotates under the page, so their glows sit near its middle band
    aurora: { moving: true, css: glow('32% 42%', 'rgba(45,212,191,.32)', '30% 22%') + ', ' + glow('68% 56%', 'rgba(167,139,250,.26)', '30% 22%') + ', ' + glow('55% 38%', 'rgba(132,204,22,.14)', '26% 18%') + ', #04080d' },
    nebula: { moving: true, css: glow('35% 45%', 'rgba(255,0,204,.2)', '30% 22%') + ', ' + glow('66% 55%', 'rgba(70,70,200,.4)', '32% 24%') + ', #07050f' },
    // sunrays turn faster; the two city washes are a tile twice the page wide that slides one tile per `pan` seconds
    sunrays: { moving: 80, css: glow('50% 50%', 'rgba(255,214,140,.2)', '30% 30%') + ', repeating-conic-gradient(from 0deg at 50% 50%, rgba(255,196,120,.13) 0deg, transparent 10deg, rgba(255,196,120,.13) 20deg), #0b0a10' },
    nightdrive: { pan: 60, css: glow('10% 58%', 'rgba(255,70,70,.5)', '6% 12%') + ', ' + glow('16% 62%', 'rgba(255,70,70,.4)', '5% 10%') + ', ' + glow('34% 66%', 'rgba(255,244,214,.42)', '7% 13%') + ', ' + glow('52% 60%', 'rgba(255,176,60,.38)', '5% 10%') + ', ' + glow('70% 64%', 'rgba(255,70,70,.42)', '6% 12%') + ', ' + glow('86% 57%', 'rgba(255,244,214,.36)', '6% 12%') + ', linear-gradient(0deg, rgba(120,140,255,.12), transparent 38%), linear-gradient(180deg, #07090f, #0c0f18)' },
    neoncity: { pan: 100, css: 'linear-gradient(90deg, transparent 4%, rgba(255,0,204,.24) 16%, transparent 30%, rgba(0,200,255,.2) 46%, transparent 60%, rgba(167,100,255,.26) 74%, transparent 90%), linear-gradient(0deg, rgba(255,0,204,.2), transparent 46%), #08060f' },
    ambient: { moving: true, css: glow('34% 44%', 'rgba(var(--ambient),.3)', '32% 22%') + ', ' + glow('66% 56%', 'rgba(var(--ambient),.16)', '30% 22%') + ', var(--bg)' },
  });
  // A file the user put in the agent's wallpapers folder: stored as "file:name", only the name of a plain file.
  const fileRule = /^file:([^\\/:*?"<>|]{1,80}\.(?:png|jpe?g|webp|gif|mp4|webm))$/i;
  const DRIFT_SECONDS = 120; // a moving wallpaper's default seconds per turn
  const scaledSheets = new WeakSet();
  const skipScale = /^(inherit|initial|unset|revert|revert-layer|xx-small|x-small|small|medium|large|x-large|xx-large|smaller|larger|-?\d*\.?\d+(em|%))$/i;

  function scaleRuleList(rules) {
    if (!rules) return;
    for (const rule of rules) {
      if (rule.cssRules) scaleRuleList(rule.cssRules);
      const size = rule.style && rule.style.fontSize;
      if (!size || size.includes('--widget-font-scale') || skipScale.test(size.trim())) continue;
      if (rule.selectorText && /^(?:html|body|:root)(?:[\s,{[]|$)/i.test(rule.selectorText.trim())) continue;
      const priority = rule.style.getPropertyPriority('font-size');
      rule.style.setProperty('font-size', 'calc((' + size + ') * var(--widget-font-scale, 1))', priority);
    }
  }

  function scalePanelSheets() {
    if (typeof document === 'undefined' || !document.styleSheets) return;
    for (const sheet of document.styleSheets) {
      if (scaledSheets.has(sheet)) continue;
      const href = sheet.href || '';
      if (!/\/(?:style|controls)\.css(?:[?#]|$)/i.test(href)) continue;
      try {
        scaleRuleList(sheet.cssRules);
        scaledSheets.add(sheet);
      } catch (_) {}
    }
  }

  if (typeof window !== 'undefined' && window.addEventListener) {
    scalePanelSheets();
    window.addEventListener('load', scalePanelSheets, { once: true });
  }

  function resolve(...layers) {
    let result = {};
    for (const layer of layers) {
      if (!layer || typeof layer !== 'object') continue;
      if (typeof layer.style === 'string' && Object.prototype.hasOwnProperty.call(presets, layer.style)) {
        result = layer.style === 'default' ? { style: 'default' } : { ...result, ...presets[layer.style], style: layer.style };
      }
      if (typeof layer.font === 'string' && Object.prototype.hasOwnProperty.call(fonts, layer.font)) {
        result.font = layer.font;
      }
      if (typeof layer.fontScale === 'number' && Number.isFinite(layer.fontScale)) {
        result.fontScale = Math.max(50, Math.min(200, Math.round(layer.fontScale)));
      }
      for (const [key, max] of Object.entries(limits))
        if (typeof layer[key] === 'number' && Number.isFinite(layer[key])) result[key] = Math.max(0, Math.min(max, Math.round(layer[key])));
      for (const [key, [low, high]] of Object.entries(fitLimits))
        if (typeof layer[key] === 'number' && Number.isFinite(layer[key])) result[key] = Math.max(low, Math.min(high, Math.round(layer[key])));
      for (const key of ['border', 'shadow']) if (typeof layer[key] === 'boolean') result[key] = layer[key];
      if (typeof layer.wallpaper === 'string' && (Object.prototype.hasOwnProperty.call(wallpapers, layer.wallpaper) || fileRule.test(layer.wallpaper))) result.wallpaper = layer.wallpaper;
    }
    return result;
  }
  function widget(element, appearance = {}) {
    scalePanelSheets();
    const fontStack = appearance.font ? fonts[appearance.font] : '';
    element.classList.toggle('has-widget-font', Boolean(fontStack));
    if (fontStack) element.style.setProperty('--widget-font', fontStack);
    else element.style.removeProperty('--widget-font');
    const scaled = appearance.fontScale != null && appearance.fontScale !== 100;
    element.classList.toggle('has-widget-font-scale', scaled);
    if (scaled) element.style.setProperty('--widget-font-scale', String(appearance.fontScale / 100));
    else element.style.removeProperty('--widget-font-scale');
    for (const key of ['radius', 'padding']) {
      const active = appearance[key] != null;
      element.classList.toggle('has-widget-' + key, active);
      if (active) element.style.setProperty('--widget-' + key, appearance[key] + 'px');
      else element.style.removeProperty('--widget-' + key);
    }
    for (const key of ['border', 'shadow']) {
      if (appearance[key] != null) element.dataset['widget' + key[0].toUpperCase() + key.slice(1)] = String(appearance[key]);
      else delete element.dataset['widget' + key[0].toUpperCase() + key.slice(1)];
    }
    if (appearance.style && appearance.style !== 'default') element.dataset.widgetSurface = appearance.style;
    else delete element.dataset.widgetSurface;
  }
  function page(element, grid, appearance = {}, load) {
    grid.style.gap = appearance.gap != null ? appearance.gap + 'px' : '';
    if (appearance.pagePadding != null) {
      const n = appearance.pagePadding + 'px';
      element.style.padding = 'max(' + n + ', env(safe-area-inset-top)) max(' + n + ', env(safe-area-inset-right)) max(' + n + ', 17px, env(safe-area-inset-bottom)) max(' + n + ', env(safe-area-inset-left))';
    } else element.style.padding = '';
    const file = fileRule.exec(appearance.wallpaper || '');
    const paper = wallpapers[appearance.wallpaper] || (file && { css: '#05070b' });
    let layer = element.querySelector(':scope > .wp');
    element.classList.toggle('has-wp', Boolean(paper && paper.css));
    if (!paper || !paper.css) { if (layer) layer.remove(); return; }
    if (!layer) { layer = document.createElement('div'); element.prepend(layer); }
    layer.className = 'wp' + (paper.moving ? ' moving' : paper.pan ? ' pan' : file ? ' file' : '');
    layer.style.background = paper.css;
    layer.style.backgroundSize = paper.pan ? '50% 100%' : '';
    layer.style.transform = '';
    if (file) showFile(layer, file[1], load, appearance); else { delete layer.dataset.file; layer.replaceChildren(); }
    layer.dataset.s = typeof paper.moving === 'number' ? paper.moving : paper.pan || DRIFT_SECONDS;
    if (paper.moving || paper.pan) drift(element);
  }
  /** Fills its box with a picture or clip, keeping the chosen spot (percent from the left and top) in view and zooming
   *  in around it; also used by the settings page's framing preview so both show the same crop. */
  function fit(media, appearance = {}) {
    const x = appearance.wallpaperX ?? 50, y = appearance.wallpaperY ?? 50, zoom = appearance.wallpaperZoom ?? 100;
    media.style.cssText = 'display:block;width:100%;height:100%;object-fit:cover;object-position:' + x + '% ' + y + '%;transform-origin:' + x + '% ' + y + '%;'
      + (zoom > 100 ? 'transform:scale(' + zoom / 100 + ');' : '');
  }
  /** Puts the user's picture or clip into a page's wallpaper layer once `load` (name -> blob URL) has it; until then, and if it
   *  cannot be had, the layer stays plain dark. */
  function showFile(layer, name, load, appearance) {
    layer.dataset.file = name;
    layer.replaceChildren();
    if (typeof load !== 'function') return;
    load(name).then((url) => {
      if (layer.dataset.file !== name) return;
      const video = /\.(?:mp4|webm)$/i.test(name);
      const media = video
        ? Object.assign(document.createElement('video'), { muted: true, loop: true, playsInline: true, preload: 'metadata', src: url })
        : Object.assign(document.createElement('img'), { src: url, alt: '' });
      fit(media, appearance);
      layer.append(media);
      // a clip only plays while its page is the one in view: the panel's tick starts and stops them, since several
      // clips decoding at once can exhaust a small machine's memory
    }, () => {});
  }
  /** Turns a page's moving wallpaper to where the clock says it is: called from the panel's 250 ms tick, a few small
   *  steps a second instead of an animation that redraws on every display refresh. */
  function drift(element, now = Date.now()) {
    const layer = element && element.querySelector(':scope > .wp.moving, :scope > .wp.pan');
    if (!layer) return;
    const turn = (now / 1000 / layer.dataset.s) % 1;
    layer.style.transform = layer.classList.contains('pan') ? 'translateX(-' + (turn * 50).toFixed(2) + '%)' : 'rotate(' + (turn * 360).toFixed(2) + 'deg)';
  }
  globalThis.PhoneBoxAppearance = Object.freeze({ presets, fonts, wallpapers, resolve, widget, page, drift, fit });
})();
