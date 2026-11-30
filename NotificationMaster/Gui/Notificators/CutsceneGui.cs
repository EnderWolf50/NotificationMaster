namespace NotificationMaster;

internal partial class ConfigGui
{
    internal void DrawCutsceneConfig()
    {
        if(ImGui.Checkbox(Loc.T("Enable"), ref p.cfg.cutscene_Enable))
        {
            CutsceneEnded.Setup(p.cfg.cutscene_Enable, p);
        }
        if(p.cfg.cutscene_Enable)
        {
            ImGui.Text(Loc.T("When cutscene ends do the following if FFXIV is running in background:"));
            ImGui.Checkbox(Loc.T("Show tray notification"), ref p.cfg.cutscene_ShowToastNotification);
            ImGui.Checkbox(Loc.T("Flash taskbar icon"), ref p.cfg.cutscene_FlashTrayIcon);
            ImGui.Checkbox(Loc.T("Bring FFXIV to foreground"), ref p.cfg.cutscene_AutoActivateWindow);
            ImGui.Checkbox(Loc.T("Execute actions even if game is active"), ref p.cfg.cutscene_AlwaysExecute);
            ForegroundWarning(p.cfg.cutscene_AutoActivateWindow);
            DrawSoundSettings(ref p.cfg.cutscene_SoundSettings);
            ImGui.Text(Loc.T("Zone locking:"));
            ImGui.Checkbox(Loc.T("Only trigger in MSQ roulette dungeons"), ref p.cfg.cutscene_OnlyMSQ);
            DrawHttpMaster(p.cfg.cutscene_HttpRequests, ref p.cfg.cutscene_HttpRequestsEnable,
                Loc.T("None available"));
        }
    }
}
