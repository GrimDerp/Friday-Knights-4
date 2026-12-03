using Godot;
using System;
using System.Collections.Generic;

public partial class StartScreen : Node2D
{
    [Export] private Button _playButton;

    public override async void _Ready()
    {
        if (_playButton == null)
        {
            _playButton = GetNode<Button>("PlayButton");
        }
        
        _playButton.Pressed += OnPlayButtonPressed;
    }

    private async void OnPlayButtonPressed()
    {
        // Adding the 'await' to let the scene transition breathe
        await Task.Delay(100);
        SceneTransition.Instance.ChangeStage("res://scenes/ShipDeck.tscn");
    }
}
