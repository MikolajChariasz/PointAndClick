using System.Text;
using UnityEngine;

[DefaultExecutionOrder(-90)]
public class SecretCode : MonoBehaviour
{
    public static SecretCode I { get; private set; }

    public const int Count = 4;

    public int[] Digits { get; private set; }   // Digits[s] = cyfra ukryta pod symbolem s
    public int[] Order { get; private set; }    // numery symboli w kolejnoœci przy domofonie
    public string Code { get; private set; }

    void Awake()
    {
        I = this;

        var pool = Shuffled(10);                // 0-9 w losowej kolejnoœci
        Digits = new int[Count];
        for (int i = 0; i < Count; i++) Digits[i] = pool[i];   // ró¿ne cyfry

        Order = Shuffled(Count);

        var sb = new StringBuilder();
        foreach (int s in Order) sb.Append(Digits[s]);
        Code = sb.ToString();
    }

    static int[] Shuffled(int n)
    {
        var a = new int[n];
        for (int i = 0; i < n; i++) a[i] = i;
        for (int i = n - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (a[i], a[j]) = (a[j], a[i]);
        }
        return a;
    }
}