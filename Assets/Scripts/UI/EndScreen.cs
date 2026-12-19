using TMPro;
using UnityEngine;

public class EndScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text resultText;

    private void Start()
    {
        // TODO: scegli ShowScore() o ShowGameOver() usando HouseGame.exitedThroughChimney.

        if (HouseGame.exitedThroughChimney)
        {
            ShowScore();
        }
        else
        {
            ShowGameOver();
        }
    }

    private void ShowScore()
    {
        resultText.text = "SCORE: " + HouseGame.score;
    }

    private void ShowGameOver()
    {
        resultText.text = "Game Over";
    }
}
