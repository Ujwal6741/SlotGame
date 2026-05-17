using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SlotMachine : MonoBehaviour
{
    public Image reel1;
    public Image reel2;
    public Image reel3;

    public Sprite[] symbols;
    public TMP_Text resultText;
    public Button spinButton;

    private bool spinning;

    public void Spin()
    {
        if (spinning) return;
        StartCoroutine(SpinRoutine());
    }

    private IEnumerator SpinRoutine()
    {
        spinning = true;
        spinButton.interactable = false;
        resultText.text = "SPINNING...";

        int finalIndex1 = Random.Range(0, symbols.Length);
        int finalIndex2 = Random.Range(0, symbols.Length);
        int finalIndex3 = Random.Range(0, symbols.Length);

        Sprite final1 = symbols[finalIndex1];
        Sprite final2 = symbols[finalIndex2];
        Sprite final3 = symbols[finalIndex3];

        yield return StartCoroutine(SpinReel(reel1, final1, 1.0f));
        yield return new WaitForSeconds(0.15f);
        yield return StartCoroutine(SpinReel(reel2, final2, 1.2f));
        yield return new WaitForSeconds(0.15f);
        yield return StartCoroutine(SpinReel(reel3, final3, 1.4f));

        reel1.sprite = final1;
        reel2.sprite = final2;
        reel3.sprite = final3;

        if (finalIndex1 == finalIndex2 && finalIndex2 == finalIndex3)
            resultText.text = "YOU WIN!";
        else
            resultText.text = "TRY AGAIN";

        spinButton.interactable = true;
        spinning = false;
    }

    private IEnumerator SpinReel(Image reel, Sprite finalSprite, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            reel.sprite = symbols[Random.Range(0, symbols.Length)];
            elapsed += 0.05f;
            yield return new WaitForSeconds(0.05f);
        }

        reel.sprite = finalSprite;
    }
}