import html
import os
import sys

from PIL import Image

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..")
STORE = os.path.join(ROOT, "Submission", "Store")
OUT_HTML = os.path.join(STORE, "Store_Page_Draft.html")

PRIVACY_URL = "https://dazulet.github.io/DungeonKnight/privacy-policy/"
WEBSITE = "https://dazulet.github.io/DungeonKnight/"
CONTACT = "daulet.baltash@narxoz.kz"

LISTINGS = {
    "en": {
        "language": "English (en-US)",
        "name": "Dungeon Knight",
        "short": "Shoot, dodge and clear three dungeon levels in a fast pixel action game.",
        "full": """Dungeon Knight is a short pixel action game for your phone.

You are a small knight in a dark dungeon. Move with the joystick, shoot magic bolts and clear every room before the time runs out.

THREE ENEMIES THAT PLAY FAIR
• The Patroller walks its route and slams the ground. A red warning shows where it will hit.
• The Shooter aims a line at you and fires. Step to the side and the bolt misses.
• The Charger lowers its horns and dashes. Dodge it and it hits the wall.
Every attack has a clear warning, and enemies attack only when you can see them.

THREE LEVELS AND AN ENDLESS MODE
• Three levels with more enemies and reinforcements.
• Beat your best score and your best time on every level.
• Endless mode: the waves get faster and faster. How long can you last?

MADE FOR PHONES
• A joystick and a shoot button, one for each thumb. Auto aim if you want it.
• Your progress is saved on your phone.
• Kazakh, Russian and English.
• Music and sound volume, screen shake and effects switches.

ADS
The game shows a banner in the main menu and a full-screen ad between levels, at most once every 3 minutes, never in the middle of a fight. When you lose, you can choose to watch a short ad for one extra life.

No account. No in-app purchases.""",
    },
    "ru": {
        "language": "Русский (ru-RU)",
        "name": "Dungeon Knight",
        "short": "Стреляй, уворачивайся и зачисти три уровня подземелья в пиксельном экшене.",
        "full": """Dungeon Knight - короткий пиксельный экшен для телефона.

Ты - маленький рыцарь в тёмном подземелье. Двигайся джойстиком, стреляй магическими зарядами и зачисти каждую комнату, пока не вышло время.

ТРИ ВРАГА, КОТОРЫЕ ИГРАЮТ ЧЕСТНО
• Патрульный ходит по маршруту и бьёт по земле. Красная метка показывает, куда придётся удар.
• Стрелок наводит на тебя линию и стреляет. Шаг в сторону - и заряд пролетит мимо.
• Таран опускает рога и бросается вперёд. Увернись - и он врежется в стену.
У каждой атаки есть понятное предупреждение, и враги атакуют, только когда ты их видишь.

ТРИ УРОВНЯ И БЕСКОНЕЧНЫЙ РЕЖИМ
• Три уровня, больше врагов и подкрепления.
• Побей свой рекорд очков и времени на каждом уровне.
• Бесконечный режим: волны всё быстрее. Сколько ты продержишься?

СДЕЛАНО ДЛЯ ТЕЛЕФОНА
• Джойстик и кнопка выстрела - по одной на каждый большой палец. Автоприцел, если хочешь.
• Прогресс сохраняется на телефоне.
• Казахский, русский и английский языки.
• Громкость музыки и звуков, тряска экрана и эффекты.

РЕКЛАМА
В главном меню есть баннер, а между уровнями - полноэкранная реклама, не чаще одного раза в 3 минуты и никогда посреди боя. После поражения можно по желанию посмотреть короткую рекламу и получить одну дополнительную жизнь.

Без аккаунта. Без встроенных покупок.""",
    },
    "kk": {
        "language": "Қазақша (kk)",
        "name": "Dungeon Knight",
        "short": "Ат, жалтар және пиксельді экшенде зынданның үш деңгейін тазала.",
        "full": """Dungeon Knight - телефонға арналған қысқа пиксельді экшен ойын.

Сен - қараңғы зындандағы кішкентай сері. Джойстикпен жүр, сиқырлы оқ ат және уақыт бітпей тұрып әр бөлмені тазала.

ӘДІЛ ОЙНАЙТЫН ҮШ ЖАУ
• Күзетші өз жолымен жүріп, жерді ұрады. Қызыл белгі соққының қайда түсетінін көрсетеді.
• Мерген саған сызық бағыттап, атады. Бір қадам бүйірге бассаң, оқ тимейді.
• Сүзеген мүйізін төмен түсіріп, алға атылады. Жалтарсаң, ол қабырғаға соғылады.
Әр шабуылдың анық ескертуі бар, ал жаулар сен оларды көргенде ғана шабуыл жасайды.

ҮШ ДЕҢГЕЙ ЖӘНЕ ШЕКСІЗ РЕЖИМ
• Үш деңгей, көбірек жау және көмекке келетін жаулар.
• Әр деңгейде өз рекордың мен ең жақсы уақытыңды жаңарт.
• Шексіз режим: толқындар барған сайын жылдамдайды. Қанша уақыт шыдайсың?

ТЕЛЕФОНҒА АРНАЛҒАН
• Джойстик пен ату батырмасы - әр бас бармаққа біреуден. Қаласаң, автонысана.
• Прогресс телефоныңда сақталады.
• Қазақ, орыс және ағылшын тілдері.
• Музыка мен дыбыс деңгейі, экран дірілі және эффекттер.

ЖАРНАМА
Басты мәзірде баннер бар, ал деңгейлер арасында толық экранды жарнама шығады - 3 минутта бір реттен жиі емес және ешқашан шайқас ортасында емес. Жеңілгеннен кейін қаласаң, қысқа жарнама көріп, бір қосымша өмір аласың.

Аккаунт жоқ. Ішкі сатып алулар жоқ.""",
    },
}

LIMITS = {"name": 30, "short": 80, "full": 4000}

SCREENSHOTS = [
    ("screenshot_1_menu_en.png", "Main menu (English)"),
    ("screenshot_2_gameplay_en.png", "Level 2 fight, HUD and touch controls"),
    ("screenshot_3_endless_en.png", "Endless mode"),
    ("screenshot_4_settings_kk.png", "Settings in Kazakh: language, privacy policy, ad privacy options"),
    ("screenshot_5_extra_life_ru.png", "Game over in Russian with the optional +1 life (ad) button"),
]

DATA_SAFETY = [
    ("Device or other IDs (advertising ID, app set ID)", "Collected and shared", "Google Mobile Ads SDK", "Advertising or marketing, analytics, fraud prevention", "No (ads need it)"),
    ("Approximate location (from IP address)", "Collected and shared", "Google Mobile Ads SDK", "Advertising or marketing, fraud prevention", "No"),
    ("App interactions (ad views and taps)", "Collected and shared", "Google Mobile Ads SDK", "Advertising or marketing, analytics", "No"),
    ("Crash logs and diagnostics", "Collected", "Google Mobile Ads SDK", "App functionality, analytics", "No"),
    ("Game progress and settings (save.json)", "Not collected (stays on the phone)", "The game", "-", "-"),
]

CONTENT_RATING = [
    ("Category", "Game"),
    ("Violence", "Yes: fantasy violence against non-human pixel enemies (monsters, skeletons, slimes). No blood, no gore, no realistic people."),
    ("Fear / horror", "No"),
    ("Sexual content, nudity", "No"),
    ("Bad language", "No"),
    ("Drugs, alcohol, tobacco", "No"),
    ("Gambling or simulated gambling", "No (no loot boxes, no real money)"),
    ("Users can talk to each other or share content", "No"),
    ("Shares the user's location with other users", "No"),
    ("Digital purchases", "No"),
    ("Expected rating", "About PEGI 7 / ESRB Everyone 10+ (IARC sets the final rating)"),
]


def check_texts():
    problems = []
    for code, listing in LISTINGS.items():
        for field, limit in LIMITS.items():
            n = len(listing[field])
            if n > limit:
                problems.append(f"{code}.{field} is {n} characters (limit {limit})")
    return problems


def image_info(name):
    path = os.path.join(STORE, name)
    with Image.open(path) as im:
        mode = im.mode
        size = im.size
    kb = os.path.getsize(path) / 1024
    return size, mode, kb


def esc(text):
    return html.escape(text).replace("\n", "<br>")


def build_html():
    problems = check_texts()
    if problems:
        print("\n".join(problems))
        sys.exit(1)

    icon = image_info("icon_512.png")
    feature = image_info("feature_graphic_1024x500.png")
    shots = [(name, label, image_info(name)) for name, label in SCREENSHOTS]
    en = LISTINGS["en"]

    rows = []
    for code, listing in LISTINGS.items():
        rows.append(f"""
        <section class="lang">
          <h3>{esc(listing['language'])}</h3>
          <table class="kv">
            <tr><th>App name</th><td>{esc(listing['name'])}</td><td class="n">{len(listing['name'])} / 30</td></tr>
            <tr><th>Short description</th><td>{esc(listing['short'])}</td><td class="n">{len(listing['short'])} / 80</td></tr>
            <tr><th>Full description</th><td class="full">{esc(listing['full'])}</td><td class="n">{len(listing['full'])} / 4000</td></tr>
          </table>
        </section>""")

    shot_cells = "".join(
        f'<figure><img src="{name}" alt=""><figcaption>{esc(label)}<br><span class="muted">{s[0]}×{s[1]} px, {m}, {kb:.0f} KB</span></figcaption></figure>'
        for name, label, ((s), m, kb) in [(n, l, (i[0], i[1], i[2])) for n, l, i in shots])

    asset_rows = [
        ("App icon", "512 × 512 px, 32-bit PNG with alpha, up to 1024 KB", f"{icon[0][0]} × {icon[0][1]} px, {icon[1]} PNG, {icon[2]:.0f} KB", icon[0] == (512, 512) and icon[1] == "RGBA" and icon[2] <= 1024),
        ("Feature graphic", "1024 × 500 px, JPEG or 24-bit PNG, no alpha", f"{feature[0][0]} × {feature[0][1]} px, {feature[1]} PNG, {feature[2]:.0f} KB", feature[0] == (1024, 500) and feature[1] == "RGB"),
        ("Screenshots", "2-8, JPEG or 24-bit PNG, each side 320-3840 px; games: 3+ landscape 16:9, 1920 × 1080 or more",
         f"{len(shots)} landscape shots, " + ", ".join(sorted({f'{s[2][0][0]} × {s[2][0][1]} {s[2][1]}' for s in shots})),
         len(shots) >= 4 and all(s[2][0] == (1920, 1080) and s[2][1] == "RGB" for s in shots)),
    ]
    asset_html = "".join(f"<tr><td>{a}</td><td>{esc(r)}</td><td>{esc(v)}</td><td class='{'ok' if ok else 'bad'}'>{'OK' if ok else 'CHECK'}</td></tr>" for a, r, v, ok in asset_rows)
    data_html = "".join(f"<tr><td>{esc(a)}</td><td>{esc(b)}</td><td>{esc(c)}</td><td>{esc(d)}</td><td>{esc(e)}</td></tr>" for a, b, c, d, e in DATA_SAFETY)
    rating_html = "".join(f"<tr><th>{esc(a)}</th><td>{esc(b)}</td></tr>" for a, b in CONTENT_RATING)

    page = f"""<!doctype html>
<html lang="en"><head><meta charset="utf-8"><title>Dungeon Knight - Store Page Draft</title>
<style>
  @page {{ size: A4; margin: 14mm 12mm; }}
  body {{ font: 10.5pt/1.45 "Segoe UI", Arial, sans-serif; color: #1d1b22; margin: 0; }}
  h1 {{ font-size: 20pt; margin: 0 0 2px; }}
  h2 {{ font-size: 13.5pt; margin: 18px 0 6px; padding-top: 6px; border-top: 2px solid #3b2f4a; }}
  h3 {{ font-size: 11.5pt; margin: 10px 0 4px; }}
  .muted {{ color: #6d6577; }}
  table {{ border-collapse: collapse; width: 100%; margin: 4px 0 8px; }}
  th, td {{ border: 1px solid #d6d0dd; padding: 4px 6px; vertical-align: top; text-align: left; }}
  th {{ background: #f3f0f6; width: 22%; }}
  td.n {{ width: 11%; white-space: nowrap; text-align: right; color: #3b6e3b; font-weight: 600; }}
  td.full {{ font-size: 9.2pt; }}
  .ok {{ color: #2f7a2f; font-weight: 700; }} .bad {{ color: #b3261e; font-weight: 700; }}
  .mock {{ border: 1px solid #d6d0dd; border-radius: 10px; padding: 12px; display: grid; grid-template-columns: 96px 1fr; gap: 12px; align-items: center; }}
  .mock img.icon {{ width: 96px; height: 96px; border-radius: 18px; }}
  .mock .title {{ font-size: 16pt; font-weight: 700; }}
  .pill {{ display: inline-block; background: #eef6ee; color: #2f7a2f; border-radius: 10px; padding: 1px 8px; font-size: 9pt; margin-right: 4px; }}
  .install {{ display: inline-block; background: #01875f; color: #fff; border-radius: 6px; padding: 3px 18px; font-weight: 600; }}
  .feature {{ width: 100%; border-radius: 8px; margin-top: 8px; }}
  .shots {{ display: grid; grid-template-columns: 1fr 1fr; gap: 8px; }}
  figure {{ margin: 0; }} figure img {{ width: 100%; border: 1px solid #d6d0dd; border-radius: 4px; }}
  figcaption {{ font-size: 8.5pt; }}
  .lang {{ break-inside: avoid; }}
  .note {{ background: #fff7e0; border: 1px solid #f0d27a; padding: 6px 8px; border-radius: 6px; }}
  .break {{ break-before: page; }}
</style></head><body>
<h1>Dungeon Knight - Google Play store page draft</h1>
<p class="muted">Assignment 14-15 Release Sprint, part C. Prepared 1 December 2026. Everything up to the Publish button - <b>not published</b>.</p>

<div class="mock">
  <img class="icon" src="icon_512.png" alt="">
  <div>
    <div class="title">{esc(en['name'])}</div>
    <div class="muted">Daulet · Action</div>
    <div><span class="pill">Contains ads</span><span class="pill">3 languages: kk · ru · en</span><span class="pill">Rating: IARC (expected 7+)</span></div>
    <div style="margin-top:6px"><span class="install">Install</span></div>
  </div>
</div>
<img class="feature" src="feature_graphic_1024x500.png" alt="">
<p>{esc(en['short'])}</p>

<h2>1. Store listing texts in three languages</h2>
<p class="muted">Google Play limits: app name ≤ 30, short description ≤ 80, full description ≤ 4000 characters. Counted by the script that made this PDF.</p>
{''.join(rows)}

<h2 class="break">2. Graphic assets</h2>
<table><tr><th>Asset</th><th>Google Play rule</th><th>My file</th><th>Check</th></tr>{asset_html}</table>
<div class="shots">{shot_cells}</div>

<h2 class="break">3. App details</h2>
<table class="kv">
  <tr><th>Package name</th><td>com.daulet.dungeonknight</td></tr>
  <tr><th>Version</th><td>1.0.0, version code 2</td></tr>
  <tr><th>Build</th><td>Signed Android App Bundle (.aab), IL2CPP, ARM64, min API 26 (Android 8.0), target API 36</td></tr>
  <tr><th>App category</th><td>Game → Action (tags: Arcade, Shooter, Pixel art, Offline)</td></tr>
  <tr><th>Contact email</th><td>{CONTACT} (required)</td></tr>
  <tr><th>Website</th><td>{WEBSITE}</td></tr>
  <tr><th>Privacy policy URL</th><td>{PRIVACY_URL}<br><span class="muted">Same link in the game: Settings → Privacy policy.</span></td></tr>
  <tr><th>Ads</th><td>Yes, the app contains ads (Google AdMob). Store shows "Contains ads". Banner only in the main menu; interstitial only between levels, ≥ 3 minutes apart; rewarded ad only when the player taps "+1 life (ad)".</td></tr>
  <tr><th>In-app purchases</th><td>None</td></tr>
  <tr><th>Target audience</th><td>13 and older (not designed for children, so the app is not in the Families program)</td></tr>
  <tr><th>Consent</th><td>Google UMP consent message for EEA, UK and Switzerland before any ad request; "Ad privacy options" button in Settings</td></tr>
  <tr><th>App access</th><td>All features available without login</td></tr>
</table>

<h3>Data safety (must match the privacy policy)</h3>
<table><tr><th>Data type</th><th>Collected / shared</th><th>By</th><th>Purpose</th><th>Optional for the user</th></tr>{data_html}</table>
<p>Data is encrypted in transit: <b>Yes</b> (HTTPS by the Google Mobile Ads SDK). Users can request deletion: <b>Yes</b>, by email; game progress can be deleted in Settings → Reset progress. Analytics SDK (Firebase): <b>not used</b>.</p>

<h3>Content rating questionnaire (IARC) - my planned answers</h3>
<table class="kv">{rating_html}</table>

<div class="note"><b>Not published.</b> Publishing needs a Google Play developer account (one-time fee), and new personal accounts must run a closed test with at least 12 testers for 14 days. Test builds use only Google's test ad IDs (ca-app-pub-3940256099942544/...). Real ad unit IDs go only into a future store build.</div>
</body></html>"""
    with open(OUT_HTML, "w", encoding="utf-8", newline="\n") as f:
        f.write(page)
    for code, listing in LISTINGS.items():
        print(code, {k: len(listing[k]) for k in LIMITS})
    print("written", os.path.relpath(OUT_HTML, ROOT))


if __name__ == "__main__":
    build_html()
