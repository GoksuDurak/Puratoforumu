using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public int coinCount;
    public int coinValue = 30;
    public TMP_Text coinText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        coinCount = 200;
    }

    // Update is called once per frame
    void Update()
    {
        coinText.text = coinCount.ToString();
    }
}
