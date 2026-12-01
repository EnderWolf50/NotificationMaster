using Dalamud.Game.Text;

namespace NotificationMaster;

internal partial class ConfigGui
{
    private int CustomTypeToAdd = 0;
    internal void DrawChatMessageGui()
    {
        var id = 0;
        var toDelete = -1;
        if(ImGui.Checkbox(Loc.T("Enable"), ref p.cfg.chatMessage_Enable))
        {
            ChatMessage.Setup(p.cfg.chatMessage_Enable, p);
        }
        if(p.cfg.chatMessage_Enable)
        {
            //ImGui.TextColored(ImGui.ColorConvertU32ToFloat4(0xff0000ff), "Triggers are paused while configuration is open.");
            ImGui.TextWrapped(Loc.T("When chat message matching any rule received, if FFXIV is running in background:"));
            ImGui.Checkbox(Loc.T("Show tray notification"), ref p.cfg.chatMessage_ShowToastNotification);
            ImGui.Checkbox(Loc.T("Flash taskbar icon"), ref p.cfg.chatMessage_FlashTrayIcon);
            ImGui.Checkbox(Loc.T("Bring FFXIV to foreground"), ref p.cfg.chatMessage_AutoActivateWindow);
            ImGui.Checkbox(Loc.T("Execute actions even if game is active"), ref p.cfg.chatMessage_AlwaysExecute);
            ForegroundWarning(p.cfg.chatMessage_AutoActivateWindow);
            DrawSoundSettings(ref p.cfg.chatMessage_SoundSettings);
            DrawHttpMaster(p.cfg.chatMessage_HttpRequests, ref p.cfg.chatMessage_HttpRequestsEnable,
                Loc.T("$S - sender\n$M - message\n$T - chat type"));
            ImGui.Separator();
            if(ImGui.CollapsingHeader(Loc.T("Triggers")))
            {
                //ImGui.BeginChild("##trigs");
                if(ImGui.Button(Loc.T("Add")))
                {
                    p.cfg.chatMessage_Elements.Add(new ChatMessageElement());
                }
                ImGui.Columns(5);
                ImGui.SetColumnWidth(0, 150f);
                ImGui.SetColumnWidth(1, 150f);
                ImGui.SetColumnWidth(2, ImGuiEx.GetWindowContentRegionWidth() - 150 - 150 - 100 - 40);
                ImGui.SetColumnWidth(3, 100f);
                ImGui.SetColumnWidth(4, 40f);
                ImGui.Text(Loc.T("Type"));
                ImGui.NextColumn();
                ImGui.Text(Loc.T("Sender"));
                ImGui.NextColumn();
                ImGui.Text(Loc.T("Message"));
                ImGui.NextColumn();
                ImGui.Text(Loc.T("Search mode"));
                ImGui.NextColumn();
                ImGui.Text(Loc.T("Del"));
                ImGui.NextColumn();
                ImGui.Columns(1);
                for(var i = 0; i < p.cfg.chatMessage_Elements.Count; i++)
                {
                    var elem = p.cfg.chatMessage_Elements[i];
                    ImGui.Columns(5);
                    ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X);
                    if(ImGui.BeginCombo("##fselect" + i, elem.ChatTypes.Count == 0 ? Loc.T("Any") : elem.ChatTypes.Count == 1 ? ChatTypeName(elem.ChatTypes.First()) : Loc.F("{0} types", elem.ChatTypes.Count)))
                    {
                        var customElements = new HashSet<ushort>(elem.ChatTypes);
                        customElements.RemoveWhere(p => Enum.GetValues<XivChatType>().ToHashSet().Contains((XivChatType)p));
                        var elemenets = Enum.GetValues<XivChatType>().Select(e => (ushort)e).ToHashSet().Union(customElements);
                        foreach(var e in elemenets)
                        {
                            var selected = elem.ChatTypes.Contains(e);
                            ImGui.Checkbox(ChatTypeName(e), ref selected);
                            if(selected)
                            {
                                elem.ChatTypes.Add(e);
                            }
                            else
                            {
                                elem.ChatTypes.Remove(e);
                            }
                        }
                        ImGui.SetNextItemWidth(50f);
                        ImGui.InputInt("##typecustom" + i, ref CustomTypeToAdd, 0, 0);
                        ImGui.SameLine();
                        if(ImGui.Button(Loc.T("Add custom type")))
                        {
                            elem.ChatTypes.Add((ushort)CustomTypeToAdd);
                            CustomTypeToAdd = 0;
                        }
                        ImGui.EndCombo();
                    }
                    ImGui.NextColumn();
                    ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X);
                    ImGui.InputText("##f2" + i, ref elem.SenderStr, 1000);
                    ImGui.NextColumn();
                    ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X);
                    ImGui.InputText("##f3" + i, ref elem.MessageStr, 1000);
                    ImGui.NextColumn();
                    ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X);
                    ImGui.Combo("##f4" + i, ref elem.CompareType, ChatMessageElement.CompareTypes, ChatMessageElement.CompareTypes.Length);
                    ImGui.NextColumn();
                    if(ImGui.Button("[X]##del" + i))
                    {
                        toDelete = i;
                    }
                    ImGui.NextColumn();
                    ImGui.Columns(1);
                    ImGui.Text(Loc.T("Exceptions:"));
                    ImGui.SameLine();
                    ImGui.Checkbox(Loc.T("No flashing##") + i, ref elem.NoFlash);
                    ImGui.SameLine();
                    ImGui.Checkbox(Loc.T("No bring to foreground##") + i, ref elem.NoForeground);
                    ImGui.SameLine();
                    ImGui.Checkbox(Loc.T("No toast##") + i, ref elem.NoToast);
                    ImGui.SameLine();
                    ImGui.Checkbox(Loc.T("No HTTP##") + i, ref elem.NoHTTP);
                    ImGui.Separator();
                }
                //ImGui.EndChild();
            }
            if(toDelete != -1)
            {
                try
                {
                    p.cfg.chatMessage_Elements.RemoveAt(toDelete);
                }
                catch(Exception e)
                {
                    PluginLog.Error(e.Message + "\n" + e.StackTrace.NotNull());
                }
                toDelete = -1;
            }
            if(ImGui.CollapsingHeader(Loc.T("Message log")))
            {
                //ImGui.BeginChild("##nm_chatlog");
                ImGui.Checkbox(Loc.T("Pause log"), ref p.chatMessage.pause);
                if(p.chatMessage != null)
                {
                    ImGui.Columns(3);
                    ImGui.Text(Loc.T("Type"));
                    ImGui.NextColumn();
                    ImGui.Text(Loc.T("Sender"));
                    ImGui.NextColumn();
                    ImGui.Text(Loc.T("Message"));
                    ImGui.NextColumn();
                    ImGui.Columns(1);
                    foreach(var e in p.chatMessage.ChatLog)
                    {
                        if(e.Type != 0)
                        {
                            var cursor = ImGui.GetCursorPos();
                            ImGui.Columns(3);
                            ImGui.TextWrapped($"{e.Type}/{(XivChatType)e.Type}");
                            ImGui.NextColumn();
                            ImGui.TextWrapped(e.Sender.NotNull());
                            ImGui.NextColumn();
                            ImGui.TextWrapped(e.Message.NotNull());
                            ImGui.NextColumn();
                            ImGui.Columns(1);
                            var cursor2 = ImGui.GetCursorPos();
                            ImGui.SetCursorPos(cursor);
                            ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X);
                            if(ImGui.Selectable("##chm" + id++))
                            {
                                p.cfg.chatMessage_Elements.Add(new ChatMessageElement()
                                {
                                    ChatTypes = [e.Type],
                                    MessageStr = e.Message.Split('\n')[0],
                                    SenderStr = e.Sender.Split('\n')[0]
                                });
                            }
                            ImGui.SetCursorPos(cursor2);
                            ImGui.Separator();
                        }
                    }
                }
                else
                {
                    ImGui.Text(Loc.T("Error"));
                }
                //ImGui.EndChild();
            }
        }
    }

    // Display name of a chat type; the enum name stays the English text and the item's ID (Loc.Label).
    private static string ChatTypeName(ushort type) => (XivChatType)type switch
    {
        XivChatType.None => Loc.Label("None"),
        XivChatType.Debug => Loc.Label("Debug"),
        XivChatType.Urgent => Loc.Label("Urgent"),
        XivChatType.Notice => Loc.Label("Notice"),
        XivChatType.Say => Loc.Label("Say"),
        XivChatType.Shout => Loc.Label("Shout"),
        XivChatType.TellOutgoing => Loc.Label("TellOutgoing"),
        XivChatType.TellIncoming => Loc.Label("TellIncoming"),
        XivChatType.Party => Loc.Label("Party"),
        XivChatType.Alliance => Loc.Label("Alliance"),
        XivChatType.Ls1 => Loc.Label("Ls1"),
        XivChatType.Ls2 => Loc.Label("Ls2"),
        XivChatType.Ls3 => Loc.Label("Ls3"),
        XivChatType.Ls4 => Loc.Label("Ls4"),
        XivChatType.Ls5 => Loc.Label("Ls5"),
        XivChatType.Ls6 => Loc.Label("Ls6"),
        XivChatType.Ls7 => Loc.Label("Ls7"),
        XivChatType.Ls8 => Loc.Label("Ls8"),
        XivChatType.FreeCompany => Loc.Label("FreeCompany"),
        XivChatType.NoviceNetwork => Loc.Label("NoviceNetwork"),
        XivChatType.CustomEmote => Loc.Label("CustomEmote"),
        XivChatType.StandardEmote => Loc.Label("StandardEmote"),
        XivChatType.Yell => Loc.Label("Yell"),
        XivChatType.CrossParty => Loc.Label("CrossParty"),
        XivChatType.PvPTeam => Loc.Label("PvPTeam"),
        XivChatType.CrossLinkShell1 => Loc.Label("CrossLinkShell1"),
        XivChatType.Echo => Loc.Label("Echo"),
        XivChatType.SystemError => Loc.Label("SystemError"),
        XivChatType.SystemMessage => Loc.Label("SystemMessage"),
        XivChatType.GatheringSystemMessage => Loc.Label("GatheringSystemMessage"),
        XivChatType.ErrorMessage => Loc.Label("ErrorMessage"),
        XivChatType.NPCDialogue => Loc.Label("NPCDialogue"),
        XivChatType.NPCDialogueAnnouncements => Loc.Label("NPCDialogueAnnouncements"),
        XivChatType.RetainerSale => Loc.Label("RetainerSale"),
        XivChatType.CrossLinkShell2 => Loc.Label("CrossLinkShell2"),
        XivChatType.CrossLinkShell3 => Loc.Label("CrossLinkShell3"),
        XivChatType.CrossLinkShell4 => Loc.Label("CrossLinkShell4"),
        XivChatType.CrossLinkShell5 => Loc.Label("CrossLinkShell5"),
        XivChatType.CrossLinkShell6 => Loc.Label("CrossLinkShell6"),
        XivChatType.CrossLinkShell7 => Loc.Label("CrossLinkShell7"),
        XivChatType.CrossLinkShell8 => Loc.Label("CrossLinkShell8"),
        _ => ((XivChatType)type).ToString(),
    };
}
