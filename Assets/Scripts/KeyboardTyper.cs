using TMPro;
using UnityEngine;

public class KeyboardTyper : MonoBehaviour
{
    [SerializeField] private TMP_InputField _inputField;

    public void TypeCharacter(char character)
    {
        if (character == '\b')
        {
            Backspace();
            return;
        }
        
        _inputField.text += character;
    }
    
    private void Backspace()
    {
        if (_inputField.text.Length > 0)
        {
            _inputField.text = _inputField.text.Substring(
                0, _inputField.text.Length - 1
            );
        }
    }
}