using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using TMPro;

public class Keyboard : MonoBehaviour
{
    [SerializeField] private Button _buttonPrefab;
    [SerializeField] private RectTransform _placeholder;
    public UnityEvent<char> onKeyPresed = new UnityEvent<char>();

    private string _chars = "QWERTYUIOPASDFGHJKL#ZXCVBNM<";

    private void Start()
    {
        foreach (var keyChar in _chars)
        {
            if (keyChar == '#')
            {
                Instantiate(_placeholder, transform);
            }
            else
            {
                AddButton(keyChar);
            }
        }
    }

    private void AddButton(char keyChar)
    {
        Button key = Instantiate(_buttonPrefab, transform);
        key.gameObject.name = keyChar.ToString();
        key.GetComponentInChildren<TMP_Text>().text = keyChar.ToString();

        var entry = new EventTrigger.Entry()
        {
            eventID = EventTriggerType.PointerDown,
            callback = new EventTrigger.TriggerEvent()
        };

        entry.callback.AddListener(_ => OnKeyClicked(keyChar));
        key.GetComponent<EventTrigger>().triggers.Add(entry);
    }

    private void OnKeyClicked(char keyChar)
    {
        if (keyChar == '<')
        {
            // Backspace
            onKeyPresed?.Invoke('\b');
            return;
        }
        
        Debug.Log($"{keyChar} Clicked!");
        onKeyPresed?.Invoke(keyChar);
    }
}