import sys

import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import FancyBboxPatch, FancyArrowPatch

OUT = sys.argv[1]
BG = "#16131c"
TEXT = "#f2ecdd"
MUTED = "#d8cfbf"
GOLD = "#ffd14d"
EDGE = "#cfc4b3"
COL = {"ui": "#503c2a", "sys": "#3d3450", "data": "#2e4a6b", "rel": "#2f5a3e", "save": "#6b5a24"}
HEAD = {"ui": "#ffb070", "sys": "#cfa8ff", "data": "#9cc4ff", "rel": "#8fe0a8"}

fig = plt.figure(figsize=(19.2, 10.8), dpi=100)
ax = fig.add_axes([0, 0, 1, 1])
ax.set_xlim(0, 1920)
ax.set_ylim(1080, 0)
ax.axis("off")
fig.patch.set_facecolor(BG)

ax.text(40, 42, "DUNGEON KNIGHT - SCRIPT MAP: RELEASE SPRINT (ASSIGNMENT 14-15)", color=GOLD, fontsize=22, fontweight="bold", va="center")
ax.text(40, 85, "Screens ask small static systems for ads, texts and pooled objects. Rules live in Ads.cs, not in the Google SDK. save.json keeps the language. Builders + ReleaseBuilder make the signed AAB.",
        color=TEXT, fontsize=11.5, va="center")

cols = [(40, "1  SCREENS AND GAMEPLAY", "ui"), (500, "2  SYSTEMS (new)", "sys"), (980, "3  DATA AND SDK", "data"), (1480, "4  BUILD AND RELEASE", "rel")]
for x, title, key in cols:
    ax.text(x, 143, title, color=HEAD[key], fontsize=13, fontweight="bold", va="center")

boxes = {}


def box(name, x, y, w, h, title, body, key):
    ax.add_patch(FancyBboxPatch((x, y), w, h, boxstyle="round,pad=0,rounding_size=10", facecolor=COL[key], edgecolor=EDGE, linewidth=1.4))
    ax.text(x + w / 2, y + 30, title, color=TEXT, fontsize=13, fontweight="bold", ha="center", va="center")
    ax.text(x + w / 2, y + 30 + (h - 30) / 2, body, color=MUTED, fontsize=10, ha="center", va="center", linespacing=1.45)
    boxes[name] = (x, y, w, h)


def arrow(a, b, label="", side_a="r", side_b="l", rad=0.0, dy_a=0, dy_b=0, lx=0, ly=-8):
    ax_, ay, aw, ah = boxes[a]
    bx, by, bw, bh = boxes[b]
    pa = {"r": (ax_ + aw, ay + ah / 2 + dy_a), "l": (ax_, ay + ah / 2 + dy_a), "b": (ax_ + aw / 2 + dy_a, ay + ah), "t": (ax_ + aw / 2 + dy_a, ay)}[side_a]
    pb = {"r": (bx + bw, by + bh / 2 + dy_b), "l": (bx, by + bh / 2 + dy_b), "b": (bx + bw / 2 + dy_b, by + bh), "t": (bx + bw / 2 + dy_b, by)}[side_b]
    ax.add_patch(FancyArrowPatch(pa, pb, arrowstyle="-|>", mutation_scale=13, color=EDGE, linewidth=1.3, connectionstyle=f"arc3,rad={rad}"))
    if label:
        ax.text((pa[0] + pb[0]) / 2 + lx, (pa[1] + pb[1]) / 2 + ly, label, color=GOLD, fontsize=9.5, ha="center", va="bottom")


box("menu", 35, 180, 350, 120, "MainMenuController", "Start: Ads.ShowMenuBanner()\nSettings / Level select: HideBanner()\nOnDestroy: DestroyBanner()", "ui")
box("settings", 35, 320, 350, 120, "SettingsPanel", "language buttons kk / ru / en\nPrivacy policy (OpenURL)\nAd privacy options (UMP form)", "ui")
box("gameover", 35, 460, 350, 140, "GameOverPanel", "+1 LIFE (AD) only if CanRevive\nand a rewarded ad is loaded\nNext / Retry / Menu -> Leave()\n= interstitial at a natural break", "ui")
box("game", 35, 620, 350, 120, "GameManager + PlayerHealth", "CanRevive: died, once per attempt\nRevive(): 1 heart, 2 s invulnerable\nstate back to Playing", "ui")
box("combat", 35, 760, 350, 140, "PlayerCombat, ShooterAI,\nEnemyHealth, Projectile ...", "\nPools.Spawn instead of Instantiate\nPools.Despawn instead of Destroy", "ui")
box("hud", 35, 920, 350, 120, "HUD, LevelButton, Pause", "LocalizedText.Show(key, args)\nPOOL ON/OFF button (dev builds)", "ui")

box("ads", 495, 180, 380, 200, "Ads (static rules)", "ShowRewarded(giveReward): reward only\nin the onEarned callback, never on close\nShowInterstitialThen(next): only if\n180 s since the last full-screen ad\nbanner wanted only on the menu", "sys")
box("gma", 495, 400, 380, 150, "GoogleAdNetwork : IAdNetwork", "UMP consent -> CanRequestAds()\n-> MobileAds.Initialize, load ads\ncallbacks -> MainThreadQueue (main thread)", "sys")
box("loc", 495, 570, 380, 150, "Loc + LocalizedText", "Loc.Get(key) for kk / ru / en\nLoc.Changed -> every text refreshes\nSetLanguage -> SaveManager (save.json)", "sys")
box("pools", 495, 740, 380, 160, "Pools + PrefabPool", "UnityEngine.Pool.ObjectPool per prefab\nGet: position, SetActive(true)\nRelease: SetActive(false), no double release\nbolts prewarmed (8), max 64", "sys")
box("save", 495, 920, 380, 120, "SaveManager", "settings.language (new field)\nold saves -> \"\" = phone language", "sys")

box("units", 975, 180, 400, 120, "AdUnits + AdsSettings", "Google TEST IDs only\nca-app-pub-3940256099942544/...\nUMP test device IDs (Inspector)", "data")
box("sdk", 975, 320, 400, 120, "Google Mobile Ads 11.7.0", "UPM package (OpenUPM) + EDM4U\nbanner 6300978111, interstitial 1033173712\nrewarded 5224354917", "data")
box("strings", 975, 460, 400, 120, "Resources/Localization/UiStrings.json", "59 keys, each with en / ru / kk\nchecked: no empty text, same {0} {1}", "data")
box("font", 975, 600, 400, 120, "PixelFont.ttf (Tools/generate_font.py)", "Latin + Cyrillic + Ә Ғ Қ Ң Ө Ұ Ү Һ І\nlowercase drawn as small caps", "data")
box("fx", 975, 740, 400, 160, "Pooled prefabs", "Projectile, EnemyBolt, Coin\nHitEffect / DeathPuff (flipbook)\n5 particle FX: Stop Action -> None,\nReleaseWhenParticlesEnd", "data")
box("json", 975, 920, 400, 120, "save.json", "progress + settings + language\nstays on the phone", "save")

box("release", 1475, 180, 410, 170, "ReleaseBuilder (Editor)", "com.daulet.dungeonknight 1.0.0 (code 2)\nIL2CPP, ARM64, min API 26, target 36\nicons, AdMob TEST app ID\nmenu: AAB / QA APK / Profiler APK", "rel")
box("check", 1475, 370, 410, 140, "ReleaseBuildCheck", "IPreprocessBuildWithReport\nfails the build on a real ad ID\nor a keystore inside the project", "rel")
box("keystore", 1475, 530, 410, 140, "Keystore (outside the repo)", "Keystore Manager, own passwords\n.gitignore: *.keystore *.jks\n2 backups: cloud + USB", "rel")
box("aab", 1475, 690, 410, 130, "Signed .aab + QA .apk", "Builds/Release (ignored by Git)\nAAB for the store, APK for 2 phones", "rel")
box("policy", 1475, 840, 410, 130, "docs/privacy-policy (GitHub Pages)", "public URL in Settings and on the\nstore page; matches Data safety", "rel")

arrow("menu", "ads", "banner", dy_b=-60)
arrow("gameover", "ads", "rewarded / interstitial", dy_a=-20, dy_b=40, rad=0.08, lx=45, ly=-30)
arrow("gameover", "game", "giveReward -> Revive()", side_a="b", side_b="t", lx=95, ly=-2)
arrow("ads", "gma", "IAdNetwork", side_a="b", side_b="t", lx=55, ly=-4)
arrow("gma", "sdk", "", dy_a=-40)
arrow("ads", "units", "", dy_a=-60)
arrow("settings", "loc", "SetLanguage", dy_b=-30, rad=-0.05)
arrow("settings", "gma", "privacy options", dy_a=30, dy_b=20, rad=0.05)
arrow("hud", "loc", "", dy_b=50, rad=0.12)
arrow("loc", "strings", "", dy_a=-20)
arrow("loc", "font", "", dy_a=30, rad=0.05)
arrow("save", "json", "write")
arrow("combat", "pools", "Spawn / Despawn")
arrow("pools", "fx", "Get / Release")
arrow("release", "check", "", side_a="b", side_b="t")
arrow("check", "keystore", "", side_a="b", side_b="t")
arrow("keystore", "aab", "signs", side_a="b", side_b="t", lx=30, ly=0)
arrow("units", "check", "", side_a="r", side_b="l", dy_b=-20, rad=-0.1)

fig.savefig(OUT, facecolor=BG)
print("written", OUT)
