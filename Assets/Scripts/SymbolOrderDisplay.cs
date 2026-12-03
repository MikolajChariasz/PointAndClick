using UnityEngine;

public class SymbolOrderDisplay : MonoBehaviour
{
    [SerializeField] Sprite[] symbols;            // 4 sprite'y; indeks = numer symbolu
    [SerializeField] SpriteRenderer[] slots;      // 4 miejsca obok domofonu, od lewej

    void OnEnable()
    {
        for (int i = 0; i < slots.Length; i++)
            slots[i].sprite = symbols[SecretCode.I.Order[i]];
    }
}