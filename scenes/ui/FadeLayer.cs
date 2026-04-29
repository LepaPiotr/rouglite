using Godot;
using System;

public partial class FadeLayer : CanvasLayer
{
    private ColorRect _overlay;

    public override void _Ready()
    {
        AddToGroup("fade_layer");
        _overlay = GetNode<ColorRect>("Overlay");
    }

    public void FadeIn()
    {
        _overlay.Color = new Color(0, 0, 0, 1);
        var tween = CreateTween();
        tween.TweenProperty(_overlay, "color:a", 0f, 0.4f);
    }

    public void FadeOut(Action onComplete = null)
    {
        _overlay.Color = new Color(0, 0, 0, 0);
        var tween = CreateTween();
        tween.TweenProperty(_overlay, "color:a", 1f, 0.4f);
        if (onComplete != null)
            tween.TweenCallback(Callable.From(onComplete));
    }
}
