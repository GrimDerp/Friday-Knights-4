using Godot;
using System;

public partial class DialogueBox : Control
{
    [Export] public Label _textLabel;
    [Export] public float _textSpeed = 30f;
    private string _currentText = "";
    private string _fullText = "";
    private float _charIndex = 0;

    public override void _Ready()
    {
        EventBus.Instance.DialogueStarted += (speaker, text) => {
            _fullText = text;
            _currentText = "";
            _charIndex = 0;
            _ShowText();
        };

        EventBus.Instance.DialogueEnded += () => {
            GD.Print("Friday: Dialogue complete.");
        };
    }

    private void _ShowText()
    {
        _charIndex += _textSpeed * (float)GetProcessDeltaTime();
        _currentText = _fullText.Substring(0, (int)_charIndex);
        _textLabel.Text = _currentText;

        if (_charIndex < _fullText.Length)
        {
            CallDeferred(nameof(_ShowText));
        }
    }
}
