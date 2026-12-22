# World map: what is where

A field guide to the VRChat world this project automates (the "pocopoco farm" world), gathered by flying the in-game
stream camera around the world through OSC. It is meant for anyone building their own automation or just trying to
understand how the world is laid out. Everything here was observed directly; nothing is inferred from the world's
source. Numbers read from in-world boards may change when the world is updated.

## Layout at a glance

![Overhead view of the farm](images/world-overhead.jpg)

Seen from above (camera at height 30, pitch 88; people are hidden with the camera layer settings, see below):

| Area | What it is |
| --- | --- |
| Soil clearing, left block | 8 farm plots in a 2 x 4 grid (12 planting cells each, 96 in total; see [Farm plots](#farm-plots)) |
| Right block | Orchard ("かじゅえん"): fruit trees on separate beds |
| Bottom | Round pond used for fishing, a picnic cloth, crates and benches |
| Edges | Red-roofed signboards (seed shop, orchard shop, requests, achievements, calendar, cooking menu) and a wooden fence |
| Around the clearing | Dense forest with fog. Nothing else is reachable from the clearing |

At height 60 the whole playable area is a small clearing in a large forest, so there is nothing to explore beyond it.

## Signboards (the game's menus)

All shop and progress features are world-space signboards you interact with by pointing and clicking. None of them are
needed to fish.

![Seed shop board](images/board-seeds.jpg)

### Seeds ("たね")

Read from the seed board (prices in coins). Growth time is the base time, before the seed-level bonuses described on
the board.

| Crop | Grows in | Sell price | Harvest | Seed price (1 / 5 / 12) | Unlock |
| --- | --- | --- | --- | --- | --- |
| Potato (じゃがいも) | 1 h 24 min | 72 | 4-5 | 39 / 195 / 468 | - |
| Sweet potato (さつまいも) | 2 h 48 min | 208 | 3-5 | 78 / 390 / 936 | - |
| Rice (お米) | 1 h 10 min | 100 | 1-2 | 55 / 275 / 660 | - |
| Melon (メロン) | 5 h | 800 | 1 | - | Level 50 |

Seeds can be upgraded per crop (the board shows "たね Lv 6/7" style levels), which shortens the growth time and raises
the sell value (see [Seed levels](seed-levels.md)). The page navigation buttons ("まえ" / "つぎ") flip between pages of the shop.

### Tools ("どうぐ")

| Tool | What it does | Upgrade |
| --- | --- | --- |
| Watering can (じょうろ) | Watering a planted plot removes 2 seconds of remaining growth time every 3 seconds for 15 minutes | Level 4 of 7 on the read board; next level 30,000 coins, which changes it to 2 seconds per 2 seconds |
| Basket (カゴ) | Hold and drag to harvest the ripe crops of one plot at once | Level 1 of 4; next level 1,500 coins, which widens the reach to a cross of 5 plots |

The board also says that the fishing rod is bought at the pond, behind the mirror, and that bought tools are picked up
from the rack on the right.

### Orchard ("かじゅえん")

![Orchard board](images/board-orchard.jpg)

Fruit trees are planted into free spots by clicking the spot, and the trees stay and bear fruit repeatedly. Fruit can
turn golden when harvested and sells for more.

| Tree | Sapling price | Unlock |
| --- | --- | --- |
| Apple (りんご) | 260 coins | - |
| Peach (もも) | 520 coins | - |
| Mandarin (みかん) | 600 coins | - |
| Star fruit (スターフルーツ) | 2,000 coins | Level 50 |

### Other boards

- **Requests ("おつかい")**: a list of items to hand in (milk, butter, eggs, meat, sugar and so on) for a reward.
- **Cooking menu ("りょうり")**: recipes made at the campfire and cooking tables, built from harvested crops.
- **Achievements ("じっせき")**: progress list with the player's level and total experience.
- **Calendar ("カレンダー")**: a monthly calendar with daily bonus markers.
- **Helper cat ("お手伝いさん (ねこちゃん)")**: a small board that lets a cat helper do chores. The bot's
  `NekoCollector` reads this one.
- **Community sign ("みんなの箱庭")**: a small sign by the fence; its content was not read.

## Farm plots

- There are 8 plots, each a small soil square with a dark border holding 12 planting cells (96 in total).
- A planted, unwatered cell and a watered cell look different (watering darkens the soil and the sprout), which is how
  the project's `FarmGrid` decides cell state.
- Signboards stand close to the plots. At the default overhead angle the board roof can overlap the upper-left plots,
  which is why the camera pose uses a steep pitch of 88 degrees and a narrow offset from the plot centre.

## The pond and the fishing board

The pond is where all fishing happens. A signboard titled "つり" stands next to it. It sells the rod (levels 1 to 8; see
the multipliers below) and lists the fish the pond can give on two pages. Caught fish are sold at a shipping box. A rod
bought at the board is taken from the rod rack on its right.

Rod facts seen on the board in December 2026 (the recorded account holds a level 7 rod): level 5 adds the saltwater
fish, faster bites and 2.4 times experience; level 7 gives 3 times experience; level 8 is unlocked at player level 80
for 30,000,000 coins, gives 3.2 times experience, faster bites, and adds four more species. The multiplier is printed in
every catch toast ("竿×3"). The level 6 multiplier has not been recorded.

| Fish | Rod level needed | Sell price (coins) |
| --- | --- | --- |
| Crucian carp (フナ) | 1 | 3 |
| Loach (ドジョウ) | 1 | 5 |
| Carp (コイ) | 2 | 12 |
| Catfish (ナマズ) | 2 | 20 |
| Rainbow trout (ニジマス) | 3 | 28 |
| Shrimp (エビ) | 3 | 30 |
| Golden carp (金色のコイ) | 3 | 150 |
| Salmon (サケ) | 4 | 50 |
| Huchen (イトウ) | 4 | 400 |
| Flounder (ヒラメ) | 5 | 4,000 |
| Yellowtail (ブリ) | 5 | 4,500 |
| Sea bream (タイ) | 5 | 5,000 |
| Tuna (マグロ) | 5 | 6,000 |
| Bonito (カツオ) | 8 | 12,000 |
| Grouper (クエ) | 8 | 15,000 |
| Octopus (タコ) | 8 | 250 |
| Crab (カニ) | 8 | 300 |

The tuna price was 8,000 in earlier recordings and is 6,000 on the board now. The four level 8 species have not been
caught by this tool yet, so their experience values are unknown.

The instruction toast says "cast from 1-5 m away, point the rod tip at the
water" ("池から 1~5 m くらいの所で、竿の先を水へ向けて"). Casting while the view is not facing the water produces the
toast "池の水に向けて投げよう", which the bot treats as an aiming error.

## Using the stream camera to look around

You can fly the user camera anywhere with OSC (`/usercamera/Pose`, 7 floats: position x y z, rotation pitch yaw roll,
zoom) once the camera is open and streaming to Spout. The poses below were used to produce the pictures above.

| Pose (x, y, z, pitch, yaw, roll, zoom) | View |
| --- | --- |
| `0, 30, 0, 88, 0, 0, 56.6` | Straight down on the whole clearing |
| `0, 60, 0, 88, 0, 0, 56.6` | Straight down, wide: shows the forest around the clearing |
| `0, 3, 0, 0, 0, 0, 56.6` | Ground level looking at the seed board |
| `0, 3, 0, 0, 90, 0, 56.6` | Orchard board and the cooking area |
| `0, 3, 0, 0, 270, 0, 56.6` | Calendar, achievements and the music poster |

The zoom value is the camera's field of view in degrees: smaller is wider (28 shows far more than 56.6, and 90 or more
works as a telephoto). Pose `-4.5, 2.0, -6.8, 5, 100, 0, 180` reads the fishing board from the path.

Photos around the pond are deliberately not included here, because other players and their pen drawings are often near
it.

Coordinates are world coordinates, and the origin is close to the middle of the farm clearing. The tour used the in-app
farm shot command, then restored the saved pose, so a normal run is unaffected.

## Hiding people in photos

The stream camera has layer switches over OSC: `/usercamera/LocalPlayer`, `/usercamera/RemotePlayer` and
`/usercamera/ShowUIInCamera` (booleans). The project sets all three to false while it takes a farm photo (setting
`farm_hide_people`, on by default) and back to true afterwards. This removes avatars (yours and other players') from
the picture; it does not remove drawings made with pens, which belong to the world.

## Notes for automation authors

- Everything useful is readable from screenshots: boards use large, high-contrast Japanese text, so Windows OCR reads
  them reliably at 1280 px wide or more.
- The stream camera shows the world from any pose without moving the player, which makes it the safest way to inspect
  plots, boards, and other players without interfering with the avatar.
- The camera must be open for Spout to carry the picture; with it closed the stream shows the player's own view. The
  project pauses fishing around each shot so a cast click cannot land while the camera is open.

### Camera findings (2026-12-22, snowy world)

Measured with `pocofarm camera-poc` (opens the camera, streams, moves it to the pose in `data/poc/pose.txt`, saves the Spout frame to `data/poc/shot_N.png`; write `close` to send `Mode 0` while streaming).

- Opening the camera no longer hides the in-game UI: the coin counter, level and toasts stay on the desktop and in the Spout frame, and fishing keeps working while the camera is open (34 of 37 casts caught during one farm shot taken with `farm_shot_pause=false`).
- The Spout frame is 3840x2160. Right after opening, the camera shows the view from the player's position (here: the pond seen from the path).
- A large snow-covered roof now stands in the middle of the clearing. Poses below about y = 15 look into it, so the old farm pose (`0, 10, -0.6, 88, 0, 0, 56.6`) shows only snow and no plot is found. From `0, 30, 0, 88, 0, 0, 56.6` the eight plots are visible at the right edge of the frame; the old calibration limit of 8 from the saved pose does not reach it, so the farm pose needs to be re-measured.
- After `Mode 0` the stream stays up (`IsStreaming` stays true) and the frame stays on the last pose; further `/usercamera/Pose` messages are ignored until the camera is opened again.
- The eight 3 x 4 plots still exist; in winter they are inside a greenhouse under the snow-covered roof, so an overhead pose from outside sees only the roof. The fenced 4 x 4 field in the clearing is the orchard, not the farm. Soil is orange-brown and the floor has dark dirt stains.
- The greenhouse is framed from inside: pose `[0, 4, -0.6, 88, 0, 0, 20]` (x y z pitch yaw roll zoom; zoom 20 is the widest) looks straight down from under the roof and fits all eight plots (4 x 2). From outside (y 30) only the roof is visible. `/usercamera/Pose` and `Zoom` work on a camera the tool opened itself; a camera opened and moved by hand ignored them (cause not confirmed). `farm_keep_camera` makes the farm shot use an already-streaming hand-placed camera as-is. `FarmGrid` finds all eight plots: fence detection requires brown (red clearly above blue) to ignore dirt stains, and the width limit allows the larger lower row.
- Recommended setup for farm shots without disturbing fishing: open the camera by hand once, enable Spout Stream, place it over the greenhouse, then close the camera UI with its X button. The Spout sender keeps streaming and no camera UI is drawn over the pond (while the UI is open it covers the screen centre and breaks fishing). Set `farm_keep_camera: true` and `farm_shot_pause: false`; a shot then takes about 1 s and needs no menu operation. The tool builds this state itself when no live stream with plots in view exists (for example after a VRChat restart): it pauses fishing, opens the camera by the menu, applies `camera_pose.json`, shoots, then clicks the preview's X button (template `ui_camera_close.png`) to close only the UI (about 25 s once). `Mode 0` is different: it stops the stream (the sender stays listed but its frames freeze). The setup is lost when VRChat restarts. `camera-poc --attach` leaves such a camera and stream untouched, and `click rx ry` in `data/poc/pose.txt` clicks a screen ratio for experiments.
- Boards can be read through the camera: from `0, 3, 0, 0, <yaw>, 0, 56.6` (yaw 0, 90, 180, 270) the seed board, orchard board, calendar and achievements boards are in frame in the 4K Spout image, and Windows OCR returns recognizable text (growth time, sell price, "持っているタネ") from a crop of a board. The boards are small at that framing, so each board needs its own closer pose before the text can be parsed reliably. The tent roof hides nothing at pitch 0.

