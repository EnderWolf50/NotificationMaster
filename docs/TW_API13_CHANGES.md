# NotificationMaster Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/NightmareXIV/NotificationMaster> (remote `upstream`, default branch `master`). The fork <https://github.com/EnderWolf50/NotificationMaster> is remote `origin`.
- Base: `7ff2f3921ebcdfa7eeb461b47400e340c556997a` ("7.3", 2025-08-07). No tag; `git describe --tags` gives `2.1.1.6-18-g7ff2f39`. At this commit `NotificationMaster/NotificationMaster.csproj` targets `net9.0-windows7.0` with `DalamudPackager` 13.0.0, `ECommons` 3.0.0.18-api13 (NuGet, not a submodule) and `Version` 2.1.1.11, and `NotificationMaster/NotificationMaster.json` declares `DalamudApiLevel` 13.
- Evidence: the next first-parent upstream commit, `e15270b6d96e3ba999e9fc89dde114112dc5d2f2` ("7.4", 2025-12-18), has the base as its first parent. It moves the target framework to `net10.0-windows7.0`, `DalamudPackager` to 14.0.0, `ECommons` to 3.1.0.2, and the `NotificationMasterAPI` submodule from `b2dec96` to `c8da62b`.
- Not included: `fdb64ea` ("Feature: Test button"), `75ef8e1` ("Feature: Support for basic auth in http") and `8674bc5` ("Hide basic auth unless debug build"), all 2025-11-05. They sit on a pull-request branch that starts at the base and reached upstream `master` only through merge `a83ba23` (2025-12-29), after the API 14 transition. They are API 13 code but were never part of an API 13 upstream release, and they add features, so they are left out.
- Submodules: `NotificationMasterAPI` at `b2dec963ceb1a3b9f67306612c3a369f02bf6f4d`, as pinned by the base.
- Other remotes compared: `reference`, <https://github.com/cycleapple/NotificationMaster> branch `api13-tw` (tip `3168c39`). Its merge base with upstream is `8674bc5`, and its two commits on top (`9df646f`, `3168c39`) translate the interface and change packaging metadata only. None of its changes is a Taiwan client fix, so none is ported.

## Changes

- Traditional Chinese (Taiwan) interface localization: added `NotificationMaster/Loc.cs` (`#nullable enable`, since the project leaves nullable off; `Loc.Init` in the `NotificationMaster` constructor after `ECommonsMain.Init`, `Loc.Dispose` at the end of `Dispose`), embedded `NotificationMaster/Localization/zh-TW.json` (152 catalog entries) in `NotificationMaster.csproj`, recorded the string audit in `docs/zh-TW-inventory.tsv`, and wrapped player-facing strings with `Loc.T`/`Loc.F` in `Audio/AudioPlayer.cs`, `Audio/AudioSelector.cs`, `Gui/ConfigGui.cs`, `Gui/HttpMaster.cs`, `Gui/SoundSettingsGui.cs`, every `Gui/Notificators/*Gui.cs`, `HttpMaster.cs`, `NotificationMaster.cs` (including the `/pnotify` help message), and the notifications in `Notificators/ApproachingMapFlag.cs`, `CfPop.cs`, `ChatMessage.cs`, `CutsceneEnded.cs`, `GpNotify.cs` (including the `/gp` help message), `LoginError.cs`, `MobPulled.cs` and `PartyFinder.cs`. The catalog applies only while Dalamud's `UiLanguage` is `tw`; any other language shows the English text. The `Duty roulette` fallback duty name also fills the `$N` HTTP placeholder, so it is sent translated under `tw`. Hard-coded: `Description` and `Punchline` in `NotificationMaster.json`. Not translated: command tokens, HTTP methods and content types, the NUL-separated file dialog filter, and the tray icon tooltip.
- Traditional Chinese, gap round: the Chat Message tab's chat-type combo drew `XivChatType` enum names; `Gui/Notificators/ChatMessageGui.cs` now maps each member to a `Loc.T` literal (the English text is the enum name as before) and keeps each checkbox ID stable with `###<type>`. Channel names come from the Taiwan chat log filter rows (Addon 1907-1933, 4398, 4500-4508, 8389-8396, 10902).
- Traditional Chinese, review fixes: the chat-type checkboxes in `Gui/Notificators/ChatMessageGui.cs` have upstream's IDs again (the enum name, no `###<type>` suffix); `ChatTypeName` returns `Loc.Label`, so the English is unchanged and under `tw` the ID stays the enum name.
- Traditional Chinese kept-English decisions (2026-12-01): localized the Windows sound-file dialog filter labels `Media foundation formats` (`音訊格式`) and `All files` (`所有檔案`) in `Audio/AudioSelector.cs` via `Loc.T` while preserving the NUL-separated filter format and English fallback.
- Translation breakage fix: on a duty roulette pop, `$N` of the user's HTTP requests gets upstream's English `Duty roulette` again (`Notificators/CfPop.cs`); only the tray toast shows the translation 隨機任務.

## Build and package

`$DALAMUD_HOME` (machine-local environment variable) points at the Taiwan Dalamud API 13 injector directory. The commands pass it explicitly as `DalamudLibPath`, which also reaches the `NotificationMasterAPI` project reference.

Build command, run from the repository root after `git submodule update --init --recursive`:

```bash
dotnet restore NotificationMaster/NotificationMaster.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build NotificationMaster/NotificationMaster.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

The build warns that `NotificationMasterAPI` cannot resolve `ImGui.NET`; the API 13 Dalamud no longer ships it and the build succeeds without it.

Last verified build: 2026-11-27, commit `7ff2f3921` (the base; the branch source is identical apart from documentation):

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 2.1.1.11.
- Package: `NotificationMaster/bin/Release/NotificationMaster/latest.zip`.
- `latest.zip` SHA-256: `b8666279972f8cf58d215105126a0bf94e14ce1ece57c55dc434dc4fa7bd4e2f`.

## Runtime verification

Confirmed in game: none.

Mechanical checks, 2026-11-27:

- The home repo's `scripts/sigscan.py` matched 2 of the 3 byte patterns in the checkout against the Taiwan `ffxiv_dx11.exe`. The one missing pattern, `E8 ?? ?? ?? ?? 0F 57 FF 48 85 C0` in `NotificationMaster/ActionManager.cs`, sits in a file that is commented out entirely, so it is never compiled. The `ShowLogMessage` hook in `NotificationMaster/Notificators/PartyFinder.cs` matched.
- No plugin code switches on `ClientLanguage` or reads a sheet in a fixed language. Chat and mob-name matching compare against text the user enters, and party finder events use `LogMessage` row IDs, so no game text is hard-coded.

Pending in the Taiwan client:

- Load and reload NotificationMaster; the settings window opens.
- Duty pop notification, including the 30-second reminder.
- Party finder join, leave and delisting notifications (`LogMessage` IDs 981 to 986, 7448, 7451, 7452).
- Chat message triggers with Traditional Chinese text, and mob pulled notifications with Traditional Chinese mob names.
- GP restoration notification, including the potion cooldown check through `ActionManager`.
- Login error notification on the `Dialogue` addon, map flag approach, and cutscene end.
- Signatures inside the bundled `ECommons.dll` are not scanned. The plugin initializes ECommons with `Module.DalamudReflector` only, and the reference fork runs in game with the same `ECommons` 3.0.0.18-api13.
- Chat Message tab: with Dalamud's language set to `tw`, the chat-type combo lists 說話, 小隊, 通訊貝1 and the rest, a single chosen type shows translated in the closed combo, and ticking a type still triggers on that channel; in English it lists the enum names as before.
- Localization: with Dalamud's language set to `tw`, open `/pnotify` and check every tab of the settings window, the pause banner after `/pnotify s 1`, the `/pnotify` and `/gp` chat replies, and the tray, chat and toast notifications in Traditional Chinese; then switch Dalamud to English and check the same texts revert to English.
- Chat Message tab after the review fixes: in English the combo and checkboxes read the enum names exactly as upstream and ticked types survive; under `tw` they read 說話, 小隊 and the rest, and ticking still works after switching the language back and forth.
- Kept-English decisions: with Dalamud's language `tw`, open the sound-file picker and verify the file-type dropdown shows `音訊格式` and `所有檔案` and still filters audio files; switch to English and verify `Media foundation formats` and `All files` return.
- Duty roulette after the breakage fix: with Dalamud language `tw` and an HTTP request whose body or URL contains `$N`, queue a duty roulette and let it pop: the toast reads 隨機任務 and the request receives `Duty roulette`; a specific duty sends its game name, as before.

## Rebase policy

Do not fast-forward `api13` across the API 14 transition `e15270b`; the base is its first parent, so no newer first-parent upstream revision stays on API 13. The three pull-request commits listed under Lineage can be cherry-picked cleanly if their features are wanted. Review and cherry-pick any other later upstream fix individually, only once its API 13 compatibility is shown. Keep the base above when rebuilding or distributing this branch.
