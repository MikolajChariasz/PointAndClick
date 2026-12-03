using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class Keypad : MonoBehaviour
{
    [Header("Flaga po poprawnym kodzie")]
    [SerializeField] string flagOnSuccess = "drzwi_otwarte";

    [Header("Wyœwietlacz")]
    [SerializeField] TMP_Text display;      // dzia³a dla TextMeshPro i TextMeshPro - Text (UI)
    [SerializeField] char emptyChar = '_';

    [Header("Efekty")]
    public UnityEvent onDigit;
    public UnityEvent onSuccess;
    public UnityEvent onFail;

    string input = "";

    string CorrectCode => SecretCode.I.Code;

    void OnEnable() { input = ""; Refresh(); }   // czyœci kod po wejœciu w widok

    public void Press(string digit)
    {
        if (input.Length >= CorrectCode.Length) return;
        input += digit;
        Refresh();
        onDigit.Invoke();
    }

    public void Clear() { input = ""; Refresh(); }

    public void Submit()
    {
        if (input == CorrectCode)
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
        if (display) display.text = input.PadRight(CorrectCode.Length, emptyChar);
    }
}