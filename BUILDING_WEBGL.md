# Building Cousin Jimmy for the browser (WebGL)

This build is for the free Play page on the Pixelwarp Studios website.
The phone build is unchanged: everything browser-specific only switches on for the WebGL target.

## What is different in the browser build

| Area | Browser behaviour |
|------|-------------------|
| Facebook SDK | Not started (`FacebookManager` is a no-op on WebGL). |
| GameAnalytics | No events are sent (`GameAnalyticsManager` is a no-op on WebGL). |
| Vibration (Nice Vibrations) | Already does nothing off Android/iOS, so no change was needed. |
| Controls | Computer: hold the left mouse button and keep the crosshair on an enemy until the ring fills. Phone or tablet: drag a finger, as in the app. |
| Saving | Progress is saved to the browser (IndexedDB) after every level, after accepting the terms, and when the page loses focus. |
| Frame rate | The browser sets it (no 120 fps cap). |
| Canvas | Portrait. Fills a phone, and is a tall page in the middle of a wide screen (`Assets/WebGLTemplates/CousinJimmy`). |
| Graphics | WebGL 2.0 only (URP needs it). Works in current Chrome, Edge, Firefox and Safari 15+. |
| Compression | Gzip with decompression fallback, so it runs on any static host without special server headers. |

## No Unity? Let GitHub build it

`.github/workflows/webgl-build.yml` builds the game on GitHub's servers.

1. Make a free Unity account at https://id.unity.com.
2. On any computer, install Unity Hub (https://unity.com/download) and sign in. The editor itself is not needed.
3. Unity Hub > Preferences (gear) > Licenses > **Add** > **Get a free personal license**.
4. Copy the license file's contents (show hidden files if you can't see the folder):
   - Windows: `C:\ProgramData\Unity\Unity_lic.ulf`
   - macOS: `/Library/Application Support/Unity/Unity_lic.ulf`
   - Linux: `~/.local/share/unity3d/Unity/Unity_lic.ulf`
5. Sign out of Unity Hub (this frees the license seat for GitHub).
6. In the GitHub repo: Settings > Secrets and variables > Actions > New repository secret. Add `UNITY_LICENSE` (the file contents), `UNITY_EMAIL` and `UNITY_PASSWORD`.
7. Actions tab > **Build WebGL** > Run workflow. The first run takes 30 to 60 minutes. Download the `CousinJimmy-WebGL` artifact from the run page, then continue at step 4 below.

## 1. Install the right Unity

1. Install **Unity Hub**.
2. Install **Unity 2020.1.6f1** (Hub > Installs > Install Editor > Archive, or the Unity download archive).
   Other 2020.x versions will probably work but will re-import and may change files.
3. In the install dialog, tick the **WebGL Build Support** module.
   Already installed? Hub > Installs > the gear icon > Add modules > WebGL Build Support.

## 2. Open the project

1. Clone or pull this repository and check out the branch with these changes.
2. Unity Hub > Open > pick the `CousinJimmy-personal` folder.
3. The first open takes a while (it builds the `Library` folder).

## 3. Build

**Easy way (menu):**

1. In Unity, choose **Pixelwarp > Build WebGL (Play page)** from the top menu.
2. Unity switches the platform to WebGL (slow the first time, it re-imports textures), applies the settings above, and builds.
3. When it finishes, the output folder opens: `Builds/WebGL/CousinJimmy`.

**Command line (no editor window):**

Windows (PowerShell):
```powershell
& "C:\Program Files\Unity\Hub\Editor\2020.1.6f1\Editor\Unity.exe" -batchmode -quit `
  -projectPath "C:\path\to\CousinJimmy-personal" `
  -executeMethod WebGLBuilder.BuildFromCommandLine -logFile build-webgl.log
```

macOS:
```bash
"/Applications/Unity/Hub/Editor/2020.1.6f1/Unity.app/Contents/MacOS/Unity" -batchmode -quit \
  -projectPath ~/path/to/CousinJimmy-personal \
  -executeMethod WebGLBuilder.BuildFromCommandLine -logFile build-webgl.log
```

The process exits with code 0 on success. Close the Unity editor first, a project can only be open once.

## 4. Test it locally

Opening `index.html` straight from disk does not work, the browser blocks it. Serve the folder instead:

```bash
cd Builds/WebGL/CousinJimmy
python -m http.server 8000
```

Then open http://localhost:8000. Check that:

- The game loads, the terms window can be accepted, and START THE JOB in the speakeasy starts job 1.
- Holding the mouse button aims, and Jimmy shoots when the ring is full.
- After finishing a level, reloading the page keeps your cash, level and gun progress.

## 5. Put it on the Play page

Upload the whole `Builds/WebGL/CousinJimmy` folder (`index.html`, `Build/`, `TemplateData/`) to the site, for example at `/play/cousin-jimmy/`.
Then embed it on the Play page:

```html
<iframe src="/play/cousin-jimmy/index.html"
        width="540" height="960"
        style="border:0; max-width:100%; aspect-ratio:9/16; height:auto;"
        allow="autoplay; fullscreen" loading="lazy"
        title="Cousin Jimmy"></iframe>
```

The build is roughly tens of MB, so a "Click to play" cover that loads the iframe on click keeps the page fast.

## Troubleshooting

- **Errors mentioning `Facebook` during the build:** open Facebook > Edit Settings once so the SDK creates its settings, then build again. If it still fails, send the Console output back to the thread.
- **Pink / missing materials:** make sure the graphics API list for WebGL holds only WebGL 2.0 (the build menu sets this).
- **"Out of memory" in the browser:** raise `PlayerSettings.WebGL.memorySize` in `Assets/Editor/WebGLBuilder.cs` (currently 256 MB).
- **Game loads but does not react to keys:** click the game once so the canvas has keyboard focus.

## Files changed for WebGL

- `Assets/Editor/WebGLBuilder.cs`: build menu, command line entry point, and WebGL player settings.
- `Assets/Plugins/WebGL/WebGLFileSync.jslib`: flushes the save file to IndexedDB.
- `Assets/Scripts/Global/SDK/FacebookManager.cs`, `GameAnalyticsManager.cs`: disabled on WebGL.
- `Assets/Scripts/GameManager.cs`: mouse aiming in the browser, browser frame rate, saving between levels.
- `Assets/Scripts/Global/Managers/Data/DataManager.cs`: calls the save flush.
- `Assets/Scripts/Global/Managers/GameStartupManager.cs`: browser frame rate.
- `Assets/Scripts/Global/ConsentWindow.cs`: saves the accepted terms.
- `GameUiManager.cs`, `SoundManager.cs`: an editor-only import removed.
- `ProjectSettings/ProjectSettings.asset`: portrait canvas, WebGL 2 only, memory, decompression fallback.

## Adding jobs, guns, drinks and models

- **Jobs:** `Assets/Scripts/Jobs/JobCatalog.cs`. A job is a list of rooms, and a room is a line of text such as `"E -3 8; K 3 9"` (what, x, z). The comment above the list explains the letters. `JobBuilder.cs` turns it into a level. Every room is a white step of its own, in another direction than the one before (`turns` in `JobBuilder.cs`), and Jimmy nearly stops there until the fight is over. Keep bystanders at least 3.7 m from a powder keg and 4.1 m from a car, and nothing solid within 1.4 m of the middle, where Jimmy runs.
- **The look:** everything is white, except what a bullet does something to: kegs, crates, cars, prizes, things on ropes and furniture that breaks. `JobBuilder.Whiten` paints a level when it is ready, the original ones as well, so models can keep their colours. `Plain` in a chapter lists the pieces that only stand around, `Focus` the ones that break; every step gets one of those. A name with a capital is a prefab in `Assets/Resources/Pieces` (the original pieces), the others are models. Only the sky has a colour per chapter.
- **Twists:** `A` runs in from behind a folding screen, `R` does that when the others are down, `E^` stands on a tower, `P` is a screen to shoot through, `L` a piano on a rope, `V` a car that drives in and can be blown up. `V4` is a car with four men, who jump out and shoot; if there are others in the room, it comes when those are down. `H` is a chandelier to shoot down (only in the `hall` and the `mansion`).
- **Places:** `"@park E -3 8"` puts a room in the park with the statue. The others are `street`, `opera`, `hall` (the inside of the opera), `casino`, `mansion`, `station`, `docks`, `roof`, `circus`, `museum`, `church`, `bowling`, `bank`, `brewery`, `greenhouse`, `cinema`, `airfield` and `fair` (`Tools/Models/places2.py`). `Assets/Scripts/Jobs/Places.cs` builds them, and `Tools/Models/places.py` makes their models (the same way as `bar_props.py`). Inside, everybody has to stand within 4 m of the middle, because the walls are at 5.7 m.
- **Things that are thrown:** `T` throws grenades and `O` burning bottles (`Assets/Scripts/Jobs/Thrown.cs`), 0.6 seconds after he sees Jimmy, and again later. They fly for 2.5 seconds with a bullseye around them and have to be shot. No dodge helps.
- **The clocks:** every enemy has one over his head. `LevelPhaseScript.CallWave` sets them, from the `Patience` of the job: `firstPart`, `partPerMan` and `partPerShot` at its top say how much of it everybody gets. `&pace=80` tries a job with clocks that are a fifth shorter.
- **Dodging:** once in a job. The DODGE button only appears while a bullet is in the air (the space bar and the right mouse button work too). That bullet is slow (`slowFlight` in `BulletScript.cs`), those after it are fast. After a dodge every enemy hesitates (`surprise` in `EnemyScript.cs`).
- **Boss armour:** a boss with a strength of 4 or more puts on armour at half of it (`Assets/Scripts/Humans/BossArmour.cs`). Then only the bullseye that goes round him counts, he throws grenades, and after two or three hits on it he can be hurt again.
- **Points:** `GameManager.Reward` gives points and cash, and a small "+20" goes up where they were earned (`JobHud.ShowGain`). It shows the cash instead when no blueprint is worked on.
- **Prizes:** blueprints and suitcases hang in front of a bullseye that bobs up and down, see `ShootTarget.CreatePrize` and `Update` there for how far, how quickly and how much it grows.
- **Sniper jobs:** `Assets/Scripts/Sniper`. `SniperCatalog.cs` has all of them, one entry each: after how many jobs they turn up, the place, the wind and who stands where. A rescue (`RescueMission.cs`) has stages, a hit (`HitMission.cs`) has a walk and the moments when nobody hears a shot. The numbers of the rifle (breath, zoom, bolt) are at the top of `SniperRifle.cs`, the camera of the bullet time is in `BulletTime.cs`. `?job=5&sniper=2` opens the second one, `&auto=1` plays it.
- **Shields and pigeons:** `W` is a man behind a door, which takes three shots, or one over the top. `MoneyPigeon.cs` flies over a fight in some of the jobs, `&pigeon=1` sends one to the first fight.
- **Aiming:** the crosshair sways like breathing (`Breath` and the `sway` numbers in `GameManager.cs`), more with a heavy gun. `&sway=50` halves it. After every shot the gun rests for its `Cooldown`.
- **Tough enemies:** a number after the letter (`E3`, `A2`) is how many pistol shots he takes. Without one, the job's `Muscle` pattern decides (`"112"`: every third man takes two). `D` is a dodger, `N` a marked man who dodges once, and bosses always dodge. The hats and vests are in `Assets/Scripts/Humans/EnemyLook.cs`.
- **Guns:** `Assets/Scripts/Guns/Arsenal.cs`. Points for the blueprint, weight, aiming time, burst, pellets, cooldown and the rest are one line each. `Tools/Models/gun_icons.py` draws their pictures for the cabinet.
- **Twin guns:** `Twin = true` in `Arsenal.cs`. Both fire at the same spot. `PlayerScript.TakeSecondGun` hangs the second one in the left hand as in a mirror, `HoldSecondGun` lifts the arm in a fight.
- **Headshots:** only when the crosshair is on the middle of a head (`middleOfHead` in `GameManager.cs`), the ring is gold then. One counts as one more bullet (`HumanBodyPartScript`).
- **Aim help:** `aimHelp`, `looseAim` and `friendAim` in `GameManager.cs`: how near counts, and how fast the ring fills beside an enemy and on a bystander.
- **Hearts:** Jimmy takes two hits in a job, `FullHearts` in `PlayerScript.cs`.
- **Shop:** `Assets/Scripts/Hideout/Decor.cs` has the things for the bar (models: `Tools/Models/decor.py`), `Assets/Scripts/Guns/Skins.cs` the paint for the guns. `&rich=1` fills the purse and the bar, `&skin=4` paints the gun.
- **Wardrobe:** `Assets/Scripts/Guns/Wardrobe.cs` has every single piece, with eyewear, beards and hats for sale (models: `Tools/Models/wear.py`). `OutfitPanel.cs` is the list, and `ClothesPhotos.cs` takes its pictures while it is open, so new pieces need none.
- **Easter egg:** `Assets/Scripts/Hideout/StillParty.cs`.
- **Outfits:** `Assets/Scripts/Guns/Outfits.cs`, one line each: which clothes, their colours, and how to get it (boss, suitcase, cash or stars). `Tools/Models/outfits.py` makes the hats, and draws a picture of all outfits. `&outfit=6` wears one, `&case=1` puts a suitcase into the job.
- **Blueprints:** `Assets/Scripts/Guns/Blueprints.cs`. When they turn up, how many count at once (new ones start by themselves while there is room), and what dodges, headshots, kegs and crates are worth. Scenery is in `JobCatalog.WorthOf`, enemies in `EnemyScript.Points`.
- **Story:** `Assets/Scripts/Jobs/StoryCatalog.cs` has the words before every job, and which comic follows which job.
- **Comic trailers:** `Tools/Models/story_panels.py` has the scenes and words, `trailer.py` renders and packs them, and `comic.js` in the WebGL template has the layout and timing. The first lines of `trailer.py` explain the commands.
- **Trying a job:** add `?job=12` to the page address, with `&gun=6` for a gun and `&auto=1` to let the game aim (`&dodge=1` lets it dodge too, `&slow=6` makes it think for 0.6 seconds before every target). Nothing is saved then. `&bp=3` hides the blueprint of gun 3 in the job and works on another one, `&story=1` shows the story card.
- **Drinks:** `Assets/Scripts/Hideout/Drinks.cs`.
- **Models:** `Tools/Models/bar_props.py` makes all scenery and new guns. Run `python3 bar_props.py` to write them to `Assets/Resources/Models/Props`, together with the layout of the speakeasy (`Assets/Resources/Hideout.txt`). `bar_props.py hideout picture.png` draws a preview with Blender's `bpy` module.
