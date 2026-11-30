using NotificationMaster.Notificators;

namespace NotificationMaster;

internal partial class ConfigGui
{
    internal void DrawPartyFinderConfig()
    {
        if(ImGui.Checkbox(Loc.T("Enable"), ref p.cfg.partyFinder_Enable))
        {
            PartyFinder.Setup(p.cfg.partyFinder_Enable, p);
        }
        if(p.cfg.partyFinder_Enable)
        {
            ImGui.Checkbox(Loc.T("Only when the party fills up"), ref p.cfg.partyFinder_OnlyWhenFilled);
            ImGui.Checkbox(Loc.T("Notify if the party is delisted"), ref p.cfg.partyFinder_Delisted);

            if(p.cfg.partyFinder_OnlyWhenFilled)
            {
                if(p.cfg.partyFinder_Delisted)
                {
                    ImGui.Text(Loc.T("When the party fills or is delisted"));
                }
                else
                {
                    ImGui.Text(Loc.T("When the party fills"));
                }
            }
            else
            {
                if(p.cfg.partyFinder_Delisted)
                {
                    ImGui.Text(Loc.T("When someone joins or leaves the party, or the party is delisted"));
                }
                else
                {
                    ImGui.Text(Loc.T("When someone joins or leaves the party"));
                }
            }

            ImGui.Text(Loc.T("do the following if FFXIV is running in background: "));

            ImGui.Checkbox(Loc.T("Show tray notification"), ref p.cfg.partyFinder_ShowToastNotification);
            ImGui.Checkbox(Loc.T("Flash taskbar icon"), ref p.cfg.partyFinder_FlashTrayIcon);
            ImGui.Checkbox(Loc.T("Bring FFXIV to foreground"), ref p.cfg.partyFinder_AutoActivateWindow);
            ForegroundWarning(p.cfg.partyFinder_AutoActivateWindow);
            DrawSoundSettings(ref p.cfg.partyFinder_SoundSettings);
        }
    }
}
