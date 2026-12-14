using UnityEngine;
using UnityEngine.UI;

//the star rating on the game over screen. Lights up 0 to 5 stars based on the coins at the end of the round.
//it sits inside the GameOverPanel, so it updates itself every time that panel is shown.
public class StarRating : MonoBehaviour
{
    public Image[] stars;                                   //the 5 star images, left to right
    public int[] coinsNeeded = { 15, 25, 35, 45, 50 };      //coins needed for 1, 2, 3, 4 and 5 stars
    public Color earnedColour = Color.white;                //white keeps the star's own yellow
    public Color missingColour = new Color(0.2f, 0.2f, 0.2f, 0.6f);   //dark and see-through

    void OnEnable()
    {
        int coins = GameManager.Instance != null ? GameManager.Instance.Coins : 0;
        Show(coins);
    }

    public int StarsFor(int coins)
    {
        int earned = 0;
        foreach (int need in coinsNeeded)
            if (coins >= need) earned++;
        return earned;
    }

    public void Show(int coins)
    {
        int earned = StarsFor(coins);
        for (int i = 0; i < stars.Length; i++)
            if (stars[i] != null) stars[i].color = i < earned ? earnedColour : missingColour;
    }
}
