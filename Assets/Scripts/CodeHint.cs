using TMPro;
using UnityEngine;

public class DigitHint : MonoBehaviour
{
    [SerializeField] TMP_Text text;
    [Tooltip("Numer symbolu stoj¹cego obok tej cyfry (0-3)")]
    [SerializeField] int symbolIndex;

    void OnEnable() => text.text = SecretCode.I.Digits[symbolIndex].ToString();
}