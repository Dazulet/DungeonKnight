# A14-15 Editor probe

`ReleaseProbe.cs` is an Editor test for Assignment 14-15. It is kept here (outside `Assets`) so Unity does not compile it into the project.

Run (Unity Editor closed):

```powershell
New-Item -ItemType Directory -Force Assets\ZzA14Probe\Editor | Out-Null
Copy-Item Tools\Probes\A14\ReleaseProbe.cs Assets\ZzA14Probe\Editor\
& "C:\Program Files\Unity\Hub\Editor\6000.6.0f1\Editor\Unity.exe" -batchmode -nographics -projectPath . -executeMethod DungeonKnight.Probe.ReleaseProbe.Run -logFile Logs\a14probe.log
Get-Content Logs\A14Probe\checks-results.txt
Remove-Item -Recurse -Force Assets\ZzA14Probe, Assets\ZzA14Probe.meta
```

- `ReleaseProbe.Run` - static checks (player settings, test ad IDs, keystore, font, string table, every scene text localized, old save files) and Play mode checks (banner, languages, text fit, pooling, rewarded, interstitial). Results: `Logs/A14Probe/checks-results.txt`.
- `ReleaseProbe.Shots` - needs graphics (run without `-nographics`). Writes the store screenshots to `Submission/Store` and the language screenshots to `Submission/Screenshots/A14`.

The probe deletes `save.json` in `%USERPROFILE%\AppData\LocalLow\Narxoz University\Dungeon Knight` before and after the run.
Ads use a fake ad network inside the probe; no real or test ad is requested. These are Editor results, not phone results.
