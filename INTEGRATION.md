# Fork integration 1.5.0

Based on upstream `320436985a25f86e9e4518ab54f4dce4d7f83117` and #11 from Arkuda. This is a Windows-focused integration, not an upstream release. Mutually exclusive or high-conflict changes are not blindly applied. Existing GitHub Actions workflow retained. New translated strings are completed in Russian; missing new strings in other translations use English until translated. The full Windows runtime test is performed by CI; cross-compilation alone does not establish runtime correctness.

| PR | Status | Notes |
|---|---|---|
| [#2](https://github.com/brocketdesign/cat-cursor/pull/2) | Deferred / alternative | Zoomies: the cat dashes around the pointer while the mouse rests – Non-Windows or conflicts with integrated changes; not required for Windows build. |
| [#3](https://github.com/brocketdesign/cat-cursor/pull/3) | Deferred / alternative | Add a live Performance tab and render diagnostics – Non-Windows or conflicts with integrated changes; not required for Windows build. |
| [#4](https://github.com/brocketdesign/cat-cursor/pull/4) | Deferred / alternative | Windows: choose and preview the voice for Talk and volume changes – Overlapping voice features in #77/#86; separate fixed voice collection deferred. |
| [#6](https://github.com/brocketdesign/cat-cursor/pull/6) | Deferred / alternative | Windows: add Simplified Chinese localization – Superseded by upstream localization infrastructure. |
| [#10](https://github.com/brocketdesign/cat-cursor/pull/10) | Deferred / alternative | Bring Cat Cursor to Wayland with an experimental Hyprland port – Non-Windows or conflicts with integrated changes; not required for Windows build. |
| [#11](https://github.com/brocketdesign/cat-cursor/pull/11) | Integrated | Windows: hide Cat Cursor during fullscreen games – Merged. |
| [#22](https://github.com/brocketdesign/cat-cursor/pull/22) | Integrated | Windows 7 SP1 compatibility – Merged. |
| [#23](https://github.com/brocketdesign/cat-cursor/pull/23) | Deferred / alternative | Mac: the rainbow circle opens the colour picker again – Alternative colour picker fix #93. |
| [#25](https://github.com/brocketdesign/cat-cursor/pull/25) | Deferred / alternative | Mac: choose the colour of the paws, the chest and the collar's bell – Non-Windows or conflicts with integrated changes; not required for Windows build. |
| [#26](https://github.com/brocketdesign/cat-cursor/pull/26) | Deferred / alternative | Mac: a switch for talking when the volume changes – Non-Windows or conflicts with integrated changes; not required for Windows build. |
| [#27](https://github.com/brocketdesign/cat-cursor/pull/27) | Deferred / alternative | Mac: new ears for cats and foxes, that stay ears when made big – Non-Windows or conflicts with integrated changes; not required for Windows build. |
| [#28](https://github.com/brocketdesign/cat-cursor/pull/28) | Deferred / alternative | Mac: stop sounds before quitting – Non-Windows or conflicts with integrated changes; not required for Windows build. |
| [#31](https://github.com/brocketdesign/cat-cursor/pull/31) | Deferred / alternative | Windows: every cursor, UIAccess (above the taskbar and elevated apps), and the six superheroes – Heroes covered by #77; unsigned UIAccess manifest change not included. |
| [#32](https://github.com/brocketdesign/cat-cursor/pull/32) | Integrated | Mac: choose which sound effects play – Merged. |
| [#33](https://github.com/brocketdesign/cat-cursor/pull/33) | Integrated (adapted) | Windows: fix the frozen cat on a black box – Asynchronous queries retained; Windows hang detection left enabled. |
| [#34](https://github.com/brocketdesign/cat-cursor/pull/34) | Integrated | Add Turkish – Merged. |
| [#36](https://github.com/brocketdesign/cat-cursor/pull/36) | Deferred / alternative | Add Russian Language – #106 chosen as Russian translation; README changes not needed. |
| [#38](https://github.com/brocketdesign/cat-cursor/pull/38) | Integrated | Windows: hide system and custom pointers during browser autoscroll, link hover and resizing – Merged. |
| [#39](https://github.com/brocketdesign/cat-cursor/pull/39) | Integrated | Windows: keep the cat above Start when it takes focus – Merged. |
| [#40](https://github.com/brocketdesign/cat-cursor/pull/40) | Deferred / alternative | Two birds: a jenday conure and a green-cheeked conure – Bird rig/shader overlaps new character implementations; deferred. |
| [#41](https://github.com/brocketdesign/cat-cursor/pull/41) | Deferred / alternative | Add Russian localization for macOS and Windows – #106 chosen as Russian translation. |
| [#45](https://github.com/brocketdesign/cat-cursor/pull/45) | Integrated | feat(mac-performance): stop rendering when the cat is hidden – Merged. |
| [#46](https://github.com/brocketdesign/cat-cursor/pull/46) | Integrated | feat(localization): add German language – Merged. |
| [#48](https://github.com/brocketdesign/cat-cursor/pull/48) | Deferred / alternative | Monster and saber – Monster rig/shader overlaps new character implementations; deferred. |
| [#52](https://github.com/brocketdesign/cat-cursor/pull/52) | Integrated | feat(localization): add Traditional Chinese (zh-Hant) – Merged. |
| [#53](https://github.com/brocketdesign/cat-cursor/pull/53) | Integrated | fix(mac): turn cat toward slow pointer movement (#1) – Merged. |
| [#54](https://github.com/brocketdesign/cat-cursor/pull/54) | Integrated | fix(mac): prevent cape from phasing through tail (#44) – Merged. |
| [#55](https://github.com/brocketdesign/cat-cursor/pull/55) | Deferred / alternative | feat(mac): auto-hide cat cursor when idle in fullscreen (#51) – Non-Windows or conflicts with integrated changes; not required for Windows build. |
| [#58](https://github.com/brocketdesign/cat-cursor/pull/58) | Integrated | Add Korean (한국어) – Merged. |
| [#62](https://github.com/brocketdesign/cat-cursor/pull/62) | Deferred / alternative | Ukrainian language – #65 chosen as Ukrainian translation. |
| [#64](https://github.com/brocketdesign/cat-cursor/pull/64) | Integrated | feat(mac): add option to hide cat cursor in screenshots (#57) – Merged. |
| [#65](https://github.com/brocketdesign/cat-cursor/pull/65) | Integrated | Add Ukrainian (Українська) localization – Merged. |
| [#66](https://github.com/brocketdesign/cat-cursor/pull/66) | Deferred / alternative | feat(mac): add follow speed slider (#21) – Non-Windows or conflicts with integrated changes; not required for Windows build. |
| [#67](https://github.com/brocketdesign/cat-cursor/pull/67) | Deferred / alternative | feat(mac): add cursor distance slider (#12) – Non-Windows or conflicts with integrated changes; not required for Windows build. |
| [#68](https://github.com/brocketdesign/cat-cursor/pull/68) | Deferred / alternative | feat(mac): add opacity slider while typing (#13) – Non-Windows or conflicts with integrated changes; not required for Windows build. |
| [#69](https://github.com/brocketdesign/cat-cursor/pull/69) | Deferred / alternative | Add Ukrainian translation – #65 chosen as Ukrainian translation. |
| [#70](https://github.com/brocketdesign/cat-cursor/pull/70) | Deferred / alternative | feat(linux): add KDE Wayland support – Non-Windows or conflicts with integrated changes; not required for Windows build. |
| [#73](https://github.com/brocketdesign/cat-cursor/pull/73) | Integrated | Improve the Windows colour picker – Merged. |
| [#76](https://github.com/brocketdesign/cat-cursor/pull/76) | Deferred / alternative | Mac: nap and vanish in stars during full-screen video – Non-Windows or conflicts with integrated changes; not required for Windows build. |
| [#77](https://github.com/brocketdesign/cat-cursor/pull/77) | Integrated (adapted) | Windows: superheroes, a long-haired cat, own sounds, lower CPU use – Includes feature changes; preserves upstream Windows workflow. |
| [#81](https://github.com/brocketdesign/cat-cursor/pull/81) | Deferred / alternative | Clicks land at once, and the cat takes a fraction of the GPU time – Rendering rewrite overlaps #77 and other shader changes; deferred pending D3D runtime validation. |
| [#82](https://github.com/brocketdesign/cat-cursor/pull/82) | Deferred / alternative | Mac: replace hardware arrow cursor for zero-lag native-refresh dot – Non-Windows or conflicts with integrated changes; not required for Windows build. |
| [#84](https://github.com/brocketdesign/cat-cursor/pull/84) | Integrated | Add Lihua (狸花), a Chinese brown tabby cat – Merged. |
| [#85](https://github.com/brocketdesign/cat-cursor/pull/85) | Deferred / alternative | Windows: prevent a black box behind the cat when the mouse is idle – #88 and #77 cover black-square fix without extra WM_NULL. |
| [#86](https://github.com/brocketdesign/cat-cursor/pull/86) | Integrated (adapted) | Add per-sound effect toggles on macOS and Windows – Windows portion; Mac retains #32. |
| [#87](https://github.com/brocketdesign/cat-cursor/pull/87) | Deferred / alternative | Rounder cats with smoother moves – Depends on #81 and conflicts with shared animation/rig; deferred. |
| [#88](https://github.com/brocketdesign/cat-cursor/pull/88) | Integrated | Windows: no black box behind the cat when the mouse rests or the app starts – Merged. |
| [#92](https://github.com/brocketdesign/cat-cursor/pull/92) | Integrated (adapted) | Add hamsters and rats (Mac and Windows) – Windows portion; macOS portion overlaps earlier changes. |
| [#93](https://github.com/brocketdesign/cat-cursor/pull/93) | Integrated | Mac: make the custom colour button clear and clickable – Merged. |
| [#94](https://github.com/brocketdesign/cat-cursor/pull/94) | Deferred / alternative | Linux: add native Rust port (Wayland wlr-layer-shell + evdev, and X11) – Non-Windows or conflicts with integrated changes; not required for Windows build. |
| [#96](https://github.com/brocketdesign/cat-cursor/pull/96) | Integrated | Add Bahasa Indonesia with casual Indonesian–English UI copy – Merged. |
| [#97](https://github.com/brocketdesign/cat-cursor/pull/97) | Integrated | Add a four-paw landing after scrolling and keep fast rolls flowing into a run – Merged. |
| [#98](https://github.com/brocketdesign/cat-cursor/pull/98) | Deferred / alternative | Linux: standalone GTK desktop pet with GNOME 48 Wayland pointer helper – Non-Windows or conflicts with integrated changes; not required for Windows build. |
| [#100](https://github.com/brocketdesign/cat-cursor/pull/100) | Deferred / alternative | Mac: step aside for the screenshot picker, so window screenshots work – Non-Windows or conflicts with integrated changes; not required for Windows build. |
| [#102](https://github.com/brocketdesign/cat-cursor/pull/102) | Integrated | Windows: change the size from the tray menu – Merged. |
| [#103](https://github.com/brocketdesign/cat-cursor/pull/103) | Integrated (adapted) | Windows: hide Cat Cursor in full-screen and borderless games – Toggle and geometry checks combined with #11. |
| [#106](https://github.com/brocketdesign/cat-cursor/pull/106) | Integrated | Add Russian localization with shorter labels for the style editor – Merged. |
| [#107](https://github.com/brocketdesign/cat-cursor/pull/107) | Integrated | feat(windows): add Polite space hover-avoidance with corner rotation – Merged. |
| [#108](https://github.com/brocketdesign/cat-cursor/pull/108) | Integrated | Windows: add a Corgi character – Merged. |
| [#109](https://github.com/brocketdesign/cat-cursor/pull/109) | Integrated | Windows: let users adjust follow speed – Merged. |
| [#110](https://github.com/brocketdesign/cat-cursor/pull/110) | Integrated | Windows: adjust the distance between the pet and pointer – Merged. |
| [#111](https://github.com/brocketdesign/cat-cursor/pull/111) | Integrated | Windows: hide the pet after a chosen idle delay – Merged. |
| [#112](https://github.com/brocketdesign/cat-cursor/pull/112) | Integrated | Windows: adjust pet opacity while typing – Merged. |
| [#113](https://github.com/brocketdesign/cat-cursor/pull/113) | Deferred / alternative | Mac: reduce Metal rendering cost and idle CPU use – Non-Windows or conflicts with integrated changes; not required for Windows build. |
| [#114](https://github.com/brocketdesign/cat-cursor/pull/114) | Integrated | Add Vietnamese translation and Vietnamese bubble font fallback – Merged. |
| [#115](https://github.com/brocketdesign/cat-cursor/pull/115) | Deferred / alternative | Windows: move the cat aside when it covers the pointer – #107 chosen as the optional pointer-clearance implementation. |
| [#120](https://github.com/brocketdesign/cat-cursor/pull/120) | Deferred / alternative | Add Russian localization – #106 chosen as Russian translation. |
