using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class Keypad : MonoBehaviour
{
    [Header("Kod")]
    [SerializeField] string correctCode = "1234";
    [SerializeField] string flagOnSuccess = "drzwi_otwarte";

    [Header("Wyœwietlacz")]
    [SerializeField] TMP_Text display;      // dzia³a dla TextMeshPro i TextMeshPro - Text (UI)
    [SerializeField] char emptyChar = '_';

    [Header("Efekty")]
    public UnityEvent onDigit;
    public UnityEvent onSuccess;
    public UnityEvent onFail;

    string input = "";

    void OnEnable() { input = ""; Refresh(); }   // czyœci kod po wejœciu w widok

    public void Press(string digit)
    {
        if (input.Length >= correctCode.Length) return;
        input += digit;
        Refresh();
        onDigit.Invoke();
    }

    public void Clear() { input = ""; Refresh(); }

    public void Submit()
    {
        if (input == correctCode)
        {
            GameState.I.Set(flagOnSuccess);
            onSuccess.Invoke();
        }
        else
        {
            onFail.Invoke();
        }
        input = "";
        Refresh();
    }

    void Refresh()
    {
        if (display) display.text = input.PadRight(correctCode.Length, emptyChar);
    }
}