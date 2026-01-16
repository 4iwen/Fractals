// csharp

using Godot;
using System;

namespace Fractals.Scripts;

public partial class FractalController : ColorRect {
    private Vector2 _center = new(-0.5f, 0.0f);
    private float _scale = 1.5f;
    public int MaxIterations = 128;
    public FractalType FractalType = FractalType.Mandelbrot;

    public Vector2 JuliaC { get; set; } = new(-0.4f, 0.6f);
    public float ColorOffset { get; set; } = 0.0f;
    public float Power { get; set; } = 3.0f;
    public int ColorScheme { get; set; } = 0;
    public bool SmoothColoring { get; set; } = true;

    private bool _dragging = false;
    private Vector2 _lastMousePosition = Vector2.Zero;
    private float PanSpeed { get; set; } = 300f;
    private float ZoomSpeed { get; set; } = 5.0f;

    public override void _Ready() {
        SetOptimalView();
        UpdateShaderParameters();
    }

    public override void _Process(double delta) {
        Vector2 screenDelta = Vector2.Zero;
        float deltaF = (float)delta;

        if (Input.IsKeyPressed(Key.Shift)) {
            PanSpeed = 600f;
            ZoomSpeed = 10.0f;
        } else {
            PanSpeed = 300f;
            ZoomSpeed = 5.0f;
        }

        if (Input.IsKeyPressed(Key.W)) screenDelta.Y += PanSpeed * deltaF;
        if (Input.IsKeyPressed(Key.S)) screenDelta.Y -= PanSpeed * deltaF;
        if (Input.IsKeyPressed(Key.A)) screenDelta.X += PanSpeed * deltaF;
        if (Input.IsKeyPressed(Key.D)) screenDelta.X -= PanSpeed * deltaF;

        if (screenDelta != Vector2.Zero) {
            PanByScreenDelta(screenDelta);
        }

        float zoomDelta = 0f;
        if (
            Input.IsKeyPressed(Key.Plus) ||
            Input.IsKeyPressed(Key.KpAdd) ||
            Input.IsKeyPressed(Key.E)
        ) {
            zoomDelta -= ZoomSpeed * deltaF;
        }

        if (
            Input.IsKeyPressed(Key.Minus) ||
            Input.IsKeyPressed(Key.KpSubtract) ||
            Input.IsKeyPressed(Key.Q)
        ) {
            zoomDelta += ZoomSpeed * deltaF;
        }

        if (!Mathf.IsZeroApprox(zoomDelta)) {
            float zoomFactor = MathF.Pow(1.1f, zoomDelta);
            ZoomAtScreenPosition(GetViewport().GetMousePosition(), zoomFactor);
        }
    }

    private void SetOptimalView() {
        switch (FractalType) {
            case FractalType.Mandelbrot:
                _center = new Vector2(-0.5f, 0.0f);
                _scale = 1.5f;
                break;
            case FractalType.Julia:
                _center = new Vector2(0.0f, 0.0f);
                _scale = 1.8f;
                break;
            case FractalType.BurningShip:
                _center = new Vector2(-0.45f, -0.65f);
                _scale = 1.2f;
                break;
            case FractalType.Tricorn:
                _center = new Vector2(0.0f, 0.0f);
                _scale = 1.5f;
                break;
            case FractalType.Multibrot:
                _center = new Vector2(0.0f, 0.0f);
                _scale = 2.0f;
                break;
            case FractalType.Celtic:
                _center = new Vector2(-0.5f, 0.0f);
                _scale = 1.5f;
                break;
            case FractalType.Newton:
                _center = new Vector2(0.0f, 0.0f);
                _scale = 1.5f;
                break;
        }
    }

    public override void _Input(InputEvent @event) {
        if (IsMouseOverUI(@event)) {
            return;
        }

        if (@event is InputEventMouseButton mouseButton) {
            if (mouseButton.ButtonIndex == MouseButton.Right ||
                mouseButton.ButtonIndex == MouseButton.Middle ||
                mouseButton.ButtonIndex == MouseButton.Left) {
                _dragging = mouseButton.Pressed;
                _lastMousePosition = mouseButton.Position - GlobalPosition;
            } else if (mouseButton.ButtonIndex == MouseButton.WheelUp ||
                       mouseButton.ButtonIndex == MouseButton.WheelDown) {
                float zoomDirection = mouseButton.ButtonIndex == MouseButton.WheelUp ? -1f : 1f;
                float zoomFactor = MathF.Pow(1.1f, zoomDirection);
                ZoomAtScreenPosition(mouseButton.Position, zoomFactor);
            }
        } else if (@event is InputEventMouseMotion mouseMotion) {
            if (_dragging) {
                Vector2 localPos = mouseMotion.Position - GlobalPosition;
                Vector2 delta = localPos - _lastMousePosition;
                PanByScreenDelta(delta);
                _lastMousePosition = localPos;
            }
        } else if (@event is InputEventPanGesture panGesture) {
            Vector2 delta = panGesture.Delta * 2.0f;
            PanByScreenDelta(-delta);
        }
    }

    private void ZoomAtScreenPosition(Vector2 globalPosition, float zoomFactor) {
        Vector2 view = Size;
        if (view.Y <= 0.0f || view.X <= 0.0f) return;

        Vector2 localPos = globalPosition - GlobalPosition;
        float aspectRatio = view.X / view.Y;

        Vector2 uv = localPos / view * 2.0f - new Vector2(1.0f, 1.0f);
        uv.X *= aspectRatio;
        Vector2 cBefore = _center + uv * _scale;

        _scale *= zoomFactor;
        _scale = Math.Clamp(_scale, 1e-9f, 10.0f);

        Vector2 cAfter = _center + uv * _scale;
        _center += cBefore - cAfter;

        UpdateShaderParameters();
    }

    private void PanByScreenDelta(Vector2 localDelta) {
        Vector2 view = Size;
        if (view.Y <= 0.0f || view.X <= 0.0f) return;

        float aspectRatio = view.X / view.Y;

        Vector2 uvDelta = new(localDelta.X / view.X * 2.0f, localDelta.Y / view.Y * 2.0f);
        uvDelta.X *= aspectRatio;
        Vector2 cDelta = uvDelta * _scale;
        _center -= cDelta;

        UpdateShaderParameters();
    }

    public void UpdateShaderParameters() {
        ShaderMaterial mat = (ShaderMaterial)Material;

        Vector2 view = Size;
        float aspect = view.Y > 0.0f && view.X > 0.0f ? view.X / view.Y : 1.0f;

        mat.SetShaderParameter("u_center", _center);
        mat.SetShaderParameter("u_scale", _scale);
        mat.SetShaderParameter("u_aspect", aspect);
        mat.SetShaderParameter("u_max_iterations", MaxIterations);
        mat.SetShaderParameter("u_fractal_type", (int)FractalType);
        mat.SetShaderParameter("u_julia_c", JuliaC);
        mat.SetShaderParameter("u_color_offset", ColorOffset);
        mat.SetShaderParameter("u_power", Power);
        mat.SetShaderParameter("u_color_scheme", ColorScheme);
        mat.SetShaderParameter("u_smooth_coloring", SmoothColoring);
    }

    public void Reset() {
        SetOptimalView();
        Power = 3.0f;
        JuliaC = new Vector2(-0.4f, 0.6f);
        UpdateShaderParameters();
    }

    private bool IsMouseOverUI(InputEvent @event) {
        Vector2 mousePos;

        if (@event is InputEventMouse mouseEvent) {
            mousePos = mouseEvent.Position;
        } else {
            return false;
        }

        var settingsPanel = GetNode<Control>("../Panel");

        if (settingsPanel != null && settingsPanel.Visible) {
            Rect2 panelRect = settingsPanel.GetGlobalRect();
            return panelRect.HasPoint(mousePos);
        }

        return false;
    }
}