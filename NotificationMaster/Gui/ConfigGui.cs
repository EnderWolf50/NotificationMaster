using Dalamud.Interface.Utility;
using ECommons.Funding;

namespace NotificationMaster;

internal partial class ConfigGui : IDisposable
{
    internal bool open = false;
    internal NotificationMaster p;
    internal ConfigGui(NotificationMaster p)
    {
        this.p = p;
        Svc.PluginInterface.UiBuilder.Draw += Draw;
        PatreonBanner.IsOfficialPlugin = () => true;
    }

    public void Dispose()
    {
        Svc.PluginInterface.UiBuilder.Draw -= Draw;
    }

    internal void Draw()
    {
        if(p.PauseUntil > Environment.TickCount64)
        {
            ImGuiHelpers.ForceNextWindowMainViewport();
            var sb = new StringBuilder(Loc.T("NotificationMaster is paused"));
            if(p.PauseUntil != long.MaxValue)
            {
                var ts = TimeSpan.FromMilliseconds(p.PauseUntil - Environment.TickCount64);
                sb.Append(Loc.F(" for {0:D2}:{1:D2}:{2:D2}", (ts.Days * 60 + ts.Hours), ts.Minutes, ts.Seconds));
            }
            var text = sb.ToString();
            var dims = ImGui.CalcTextSize(text);
            ImGuiHelpers.SetNextWindowPosRelativeMainViewport(new Vector2(ImGuiHelpers.MainViewport.Size.X / 2 - dims.X / 2, 10f));
            ImGui.Begin("NotificationMasterPauseWarning", ImGuiWindowFlags.NoNav
            | ImGuiWindowFlags.NoFocusOnAppearing
            | ImGuiWindowFlags.NoTitleBar
            | ImGuiWindowFlags.NoBackground
            | ImGuiWindowFlags.AlwaysAutoResize
            | ImGuiWindowFlags.NoInputs);
            ImGui.TextColored(ImGuiColors.DalamudOrange, text);
            ImGui.End();
        }
        if(open)
        {

            ImGui.PushStyleVar(ImGuiStyleVar.WindowMinSize, new Vector2(650f, 200f));
            if(ImGui.Begin(Loc.T("NotificationMaster configuration"), ref open))
            {
                if(p.fileSelector.IsSelecting())
                {
                    ImGui.Text(Loc.T("Awaiting file selection..."));
                }
                else
                {
                    PatreonBanner.DrawRight();
                    ImGui.BeginTabBar("##NMtabs");
                    DrawTab(Loc.T("GP replenish"), DrawGpNotify, p.cfg.gp_Enable);
                    DrawTab(Loc.T("Cutscene ending"), DrawCutsceneConfig, p.cfg.cutscene_Enable);
                    DrawTab(Loc.T("Chat message"), DrawChatMessageGui, p.cfg.chatMessage_Enable);
                    DrawTab(Loc.T("Duty pop"), DrawCfPopConfig, p.cfg.cfPop_Enable);
                    DrawTab(Loc.T("Connection error"), DrawLoginErrorConfig, p.cfg.loginError_Enable);
                    DrawTab(Loc.T("Approaching map flag"), DrawMapFlagConfig, p.cfg.mapFlag_Enable);
                    DrawTab(Loc.T("Mob pulled"), DrawMobPulledConfig, p.cfg.mobPulled_Enable);
                    DrawTab(Loc.T("PartyFinder"), DrawPartyFinderConfig, p.cfg.partyFinder_Enable);
                    PatreonBanner.RightTransparentTab();
                    ImGui.EndTabBar();
                }
            }
            ImGui.End();
            if(!open)
            {
                p.cfg.Save();
                Notify.Success(Loc.T("Configuration saved"));
            }
            ImGui.PopStyleVar();
        }
    }

    private void DrawTab(string name, Action function, bool enabled)
    {
        var colored = false;
        if(enabled)
        {
            colored = true;
            ImGui.PushStyleColor(ImGuiCol.Text, 0xff00ff00);
        }
        if(ImGui.BeginTabItem($"{name}"))
        {
            if(colored) ImGui.PopStyleColor();
            ImGui.BeginChild($"##{name}-child");
            function();
            ImGui.EndChild();
            ImGui.EndTabItem();
        }
        else
        {
            if(colored) ImGui.PopStyleColor();
        }
    }

    private void ForegroundWarning(bool display)
    {
        if(display)
        {
            ImGui.TextColored(ImGuiColors.DalamudRed, Loc.T("Unfortunately bringing FFXIV to foreground isn't very reliable function.\nIf it fails to work for you - not much can be done."));
        }
    }
}
