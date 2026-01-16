using Godot;

namespace Fractals.Scripts;

public partial class LabelWithIcon : RichTextLabel {
    [Export] public string IconPath { get; set; } = "";
    [Export] public int IconWidth { get; set; } = 64;
    [Export] public int IconHeight { get; set; } = 64;
    [Export] public string LabelText { get; set; } = "";

    public override void _Ready() {
        BbcodeEnabled = true;

        if (string.IsNullOrEmpty(IconPath)) {
            Text = LabelText;
            return;
        }

        Text = $"[img={IconWidth}x{IconHeight}]{IconPath}[/img]   {LabelText}";
    }
}