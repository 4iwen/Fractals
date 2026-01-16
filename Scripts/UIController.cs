using Godot;

namespace Fractals.Scripts;

public partial class UIController : Control {
    private Scripts.FractalController _fractalController; 
    
    private HSlider _iterationsSlider;
    private RichTextLabel _iterationsLabel;
    
    private OptionButton _fractalTypeOptionButton;
    
    private HSlider _colorOffsetSlider;
    private RichTextLabel _colorOffsetLabel;
    
    private HSlider _powerSlider;
    private RichTextLabel _powerLabel;
    
    private HSlider _juliaCRealSlider;
    private HSlider _juliaCImagSlider;
    private RichTextLabel _juliaCLabel;
    
    private OptionButton _colorSchemeOption;
    private CheckButton _smoothColoringCheck;
    
    private Button _resetButton;
    private Button _randomJuliaButton;
    
    public override void _Ready() {
        _fractalController = GetNode<Scripts.FractalController>("FractalRect");
        
        GetViewport().SizeChanged += OnViewportSizeChanged;
        OnViewportSizeChanged();
        
        // Iterations slider
        _iterationsSlider = GetNode<HSlider>("Panel/SettingsContainer/IterationsSlider");
        _iterationsSlider.MinValue = 1.0;
        _iterationsSlider.MaxValue = 1024.0;
        _iterationsSlider.Step = 1;
        _iterationsSlider.Value = 128;
        _iterationsSlider.ValueChanged += OnIterationsSliderValueChanged;
        _iterationsLabel = GetNode<RichTextLabel>("Panel/SettingsContainer/IterationsLabel");
        
        // Fractal type selector
        _fractalTypeOptionButton = GetNode<OptionButton>("Panel/SettingsContainer/FractalTypeOptionButton");
        _fractalTypeOptionButton.AddItem("Mandelbrot", (int)FractalType.Mandelbrot);
        _fractalTypeOptionButton.AddItem("Julia", (int)FractalType.Julia);
        _fractalTypeOptionButton.AddItem("Burning Ship", (int)FractalType.BurningShip);
        _fractalTypeOptionButton.AddItem("Tricorn", (int)FractalType.Tricorn);
        _fractalTypeOptionButton.AddItem("Multibrot", (int)FractalType.Multibrot);
        _fractalTypeOptionButton.AddItem("Celtic", (int)FractalType.Celtic);
        _fractalTypeOptionButton.AddItem("Newton", (int)FractalType.Newton);
        _fractalTypeOptionButton.Selected = (int)_fractalController.FractalType;
        _fractalTypeOptionButton.ItemSelected += OnFractalTypeOptionButtonItemSelected;
        
        // Color offset slider
        _colorOffsetSlider = GetNode<HSlider>("Panel/SettingsContainer/ColorOffsetSlider");
        _colorOffsetSlider.MinValue = 0.0;
        _colorOffsetSlider.MaxValue = 100.0;
        _colorOffsetSlider.Step = 0.1;
        _colorOffsetSlider.Value = 0.0;
        _colorOffsetSlider.ValueChanged += OnColorOffsetChanged;
        _colorOffsetLabel = GetNode<RichTextLabel>("Panel/SettingsContainer/ColorOffsetLabel");
        
        // Power slider for Multibrot
        _powerSlider = GetNode<HSlider>("Panel/SettingsContainer/PowerSlider");
        _powerSlider.MinValue = 2.0;
        _powerSlider.MaxValue = 10.0;
        _powerSlider.Step = 0.1;
        _powerSlider.Value = 3.0;
        _powerSlider.ValueChanged += OnPowerChanged;
        _powerLabel = GetNode<RichTextLabel>("Panel/SettingsContainer/PowerLabel");
        
        // Julia C parameter sliders
        _juliaCRealSlider = GetNode<HSlider>("Panel/SettingsContainer/JuliaCRealSlider");
        _juliaCRealSlider.MinValue = -2.0;
        _juliaCRealSlider.MaxValue = 2.0;
        _juliaCRealSlider.Step = 0.01;
        _juliaCRealSlider.Value = -0.4;
        _juliaCRealSlider.ValueChanged += OnJuliaCChanged;
        
        _juliaCImagSlider = GetNode<HSlider>("Panel/SettingsContainer/JuliaCImagSlider");
        _juliaCImagSlider.MinValue = -2.0;
        _juliaCImagSlider.MaxValue = 2.0;
        _juliaCImagSlider.Step = 0.01;
        _juliaCImagSlider.Value = 0.6;
        _juliaCImagSlider.ValueChanged += OnJuliaCChanged;
        
        _juliaCLabel = GetNode<RichTextLabel>("Panel/SettingsContainer/JuliaCLabel");
        UpdateJuliaCLabel();
        
        // Color scheme selector
        _colorSchemeOption = GetNode<OptionButton>("Panel/SettingsContainer/ColorSchemeOption");
        _colorSchemeOption.AddItem("Rainbow", 0);
        _colorSchemeOption.AddItem("Fire", 1);
        _colorSchemeOption.AddItem("Ice", 2);
        _colorSchemeOption.AddItem("Grayscale", 3);
        _colorSchemeOption.AddItem("Sunset", 4);
        _colorSchemeOption.ItemSelected += OnColorSchemeChanged;
        
        // Smooth coloring toggle
        _smoothColoringCheck = GetNode<CheckButton>("Panel/SettingsContainer/SmoothColoringCheck");
        _smoothColoringCheck.ButtonPressed = true;
        _smoothColoringCheck.Toggled += OnSmoothColoringToggled;
        
        // Reset button
        _resetButton = GetNode<Button>("Panel/ResetButton");
        _resetButton.Pressed += OnResetPressed;
        
        // Random Julia button
        _randomJuliaButton = GetNode<Button>("Panel/SettingsContainer/RandomJuliaButton");
        _randomJuliaButton.Pressed += OnRandomJuliaPressed;
        
        UpdateControlsForFractalType(_fractalController.FractalType);
    }
    
    private void UpdateControlsForFractalType(FractalType type) {
        var isMultibrot = type == FractalType.Multibrot;
        var isJulia = type == FractalType.Julia;
        var isNewton = type == FractalType.Newton;

        _powerSlider.Visible = isMultibrot;
        _powerLabel.Visible = isMultibrot;

        _juliaCRealSlider.Visible = isJulia;
        _juliaCImagSlider.Visible = isJulia;
        _juliaCLabel.Visible = isJulia;
        _randomJuliaButton.Visible = isJulia;

        if (isNewton) {
            _powerSlider.Visible = false;
            _powerLabel.Visible = false;
        }
    }

    private void OnIterationsSliderValueChanged(double value) {
        _fractalController.MaxIterations = (int)value;
        _iterationsLabel.Text = $"Iterations: {_fractalController.MaxIterations}";
        _fractalController.UpdateShaderParameters();
    }
    
    private void OnFractalTypeOptionButtonItemSelected(long index) {
        _fractalController.FractalType = (FractalType)index;
        _fractalController.Reset();
        UpdateControlsForFractalType((FractalType)index);
    }
    
    private void OnColorOffsetChanged(double value) {
        _fractalController.ColorOffset = (float)value;
        _colorOffsetLabel.Text = $"Color shift: {value:F1}";
        _fractalController.UpdateShaderParameters();
    }
    
    private void OnPowerChanged(double value) {
        _fractalController.Power = (float)value;
        _powerLabel.Text = $"Multibrot power: {value:F1}";
        _fractalController.UpdateShaderParameters();
    }
    
    private void OnJuliaCChanged(double value) {
        _fractalController.JuliaC = new Vector2(
            (float)_juliaCRealSlider.Value,
            (float)_juliaCImagSlider.Value
        );
        UpdateJuliaCLabel();
        _fractalController.UpdateShaderParameters();
    }
    
    private void UpdateJuliaCLabel() {
        _juliaCLabel.Text = $"Julia C: ({_juliaCRealSlider.Value:F2}, {_juliaCImagSlider.Value:F2}i)";
    }
    
    private void OnColorSchemeChanged(long index) {
        _fractalController.ColorScheme = (int)index;
        _fractalController.UpdateShaderParameters();
    }
    
    private void OnSmoothColoringToggled(bool pressed) {
        _fractalController.SmoothColoring = pressed;
        _fractalController.UpdateShaderParameters();
    }
    
    private void OnResetPressed() {
        _fractalController.Reset();
        _powerSlider.Value = 3.0;
        _juliaCRealSlider.Value = -0.4;
        _juliaCImagSlider.Value = 0.6;
        UpdateJuliaCLabel();
        UpdateControlsForFractalType(_fractalController.FractalType);
    }
    
    private void OnRandomJuliaPressed() {
        var random = new System.Random();
        _juliaCRealSlider.Value = random.NextDouble() * 2.0 - 1.0;
        _juliaCImagSlider.Value = random.NextDouble() * 2.0 - 1.0;
        OnJuliaCChanged(0);
    }
    
    void OnViewportSizeChanged() {
        _fractalController?.UpdateShaderParameters();
    }
}