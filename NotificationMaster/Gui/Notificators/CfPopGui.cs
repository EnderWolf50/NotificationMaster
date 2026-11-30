namespace NotificationMaster;

internal partial class ConfigGui
{
    internal void DrawCfPopConfig()
    {
        if(ImGui.Checkbox(Loc.T("Enable"), ref p.cfg.cfPop_Enable))
        {
            CfPop.Setup(p.cfg.cfPop_Enable, p);
        }
        if(p.cfg.cfPop_Enable)
        {
            ImGui.Text(Loc.T("When duty pops, do the following if FFXIV is running in background:"));
            ImGui.Checkbox(Loc.T("Show tray notification"), ref p.cfg.cfPop_ShowToastNotification);
            ImGui.Checkbox(Loc.T("Flash taskbar icon"), ref p.cfg.cfPop_FlashTrayIcon);
            ImGui.Checkbox(Loc.T("Bring FFXIV to foreground"), ref p.cfg.cfPop_AutoActivateWindow);
            ImGui.Checkbox(Loc.T("Execute actions even if game is active"), ref p.cfg.cfPop_AlwaysExecute);
            ForegroundWarning(p.cfg.cfPop_AutoActivateWindow);
            DrawSoundSettings(ref p.cfg.cfPop_SoundSettings);
            ImGui.Checkbox(Loc.T("Repeat in 30 seconds if invitation still not accepted"), ref p.cfg.cfPop_NotifyIn30);
            if(p.cfg.cfPop_NotifyIn30)
            {
                ImGui.Indent();
                ImGui.Checkbox(Loc.T("Only notify when 15 seconds are left"), ref p.cfg.cfPop_NotifyOnlyIn30);
                ImGui.Unindent();
            }
            DrawHttpMaster(p.cfg.cfPop_HttpRequests, ref p.cfg.cfPop_HttpRequestsEnable,
                Loc.T("$N - name of the duty\n$T - time left to accept the duty"));
        }
    }
}
