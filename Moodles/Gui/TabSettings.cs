namespace Moodles.Gui;
public static class TabSettings
{
    public static void Draw()
    {
        ImGui.Checkbox(Loc.T("Enable Moodles"), ref C.Enabled);
        ImGuiEx.Spacing();
        //ImGui.Checkbox("Enable VFX", ref C.EnableVFX);
        ImGui.Checkbox(Loc.T("Enable Moodle VFX"), ref C.EnableSHE);
        ImGuiEx.Spacing();
        ImGui.Checkbox(Loc.T("Restrict VFX application to party, friends and nearby players"), ref C.RestrictSHE);
        ImGuiEx.HelpMarker(Loc.T("If enabled, VFX only will be played on your friends, party or nearby players (<15 yalms)"));
        ImGuiEx.Spacing();
        ImGui.Checkbox(Loc.T("Enable Fly/Popup Text"), ref C.EnableFlyPopupText);
        ImGuiEx.Spacing();
        ImGui.SetNextItemWidth(150f);
        ImGuiEx.SliderInt(Loc.T("Simultaneous Fly/Popup Text Limit"), ref C.FlyPopupTextLimit.ValidateRange(5, 20), 5, 20);
        ImGuiEx.CheckboxInverted(Loc.T("Disable Moodles whilst Bound to Duty"), ref C.EnabledDuty);
        ImGuiEx.HelpMarker(Loc.T("Hides all active Moodles from players while you are currently undertaking a Duty, or engaged in battle, such as a levequest or treasure hunt."));
        ImGuiEx.CheckboxInverted(Loc.T("Disable Moodles whilst in combat"), ref C.EnabledCombat);
        ImGuiEx.HelpMarker(Loc.T("Hides all active Moodles from players while you are in combat, regardless of Duty state."));
        ImGui.Checkbox(Loc.T("Allow application of Automation Profiles on other player characters"), ref C.AutoOther);
        ImGuiEx.HelpMarker(Loc.T("Automation Profiles are computationally expensive and therefore only apply to the local player (you) by default."));
        ImGui.SetNextItemWidth(150f);
        ImGuiEx.SliderInt(Loc.T("Icon Selector Scale"), ref C.SelectorHeight.ValidateRange(10, 100), 20, 80);
        ImGui.Checkbox(Loc.T("Display Command Feedback"), ref C.DisplayCommandFeedback);
        ImGui.Checkbox(Loc.T("Debug Mode"), ref C.Debug);
        ImGui.Checkbox(Loc.T("Debug AutoSave"), ref C.DebugSaves);

        ImGui.Checkbox(Loc.T("Enable Moodle Cleanup Tab"), ref C.FuckupTab);

        ImGui.Checkbox(Loc.T("Moodles can be Esunad"), ref C.MoodlesCanBeEsunad);
        ImGui.Checkbox(Loc.T("Others can Esuna Moodles"), ref C.OthersCanEsunaMoodles);
    }
}
