using TMPro;
using UnityEngine;
using UnityEngine.UI;

//one order card at the top of the screen: dish picture, table number and a patience bar.
//put this on the OrderCard prefab. The OrderBoard creates and removes the cards.
public class OrderCard : MonoBehaviour
{
    public Image dishImage;      //shows the dish png
    public TMP_Text tableText;   //"Table 3"
    public Image barFill;        //child of the bar background. Shrinks from right to left.

    public void Setup(Order order)
    {
        if (dishImage) dishImage.sprite = DishData.Get(order.dish).sprite;
        if (tableText) tableText.text = "Table " + (order.table + 1);
    }

    //amount: 1 = full bar, 0 = empty
    public void SetBar(float amount, Color colour)
    {
        if (!barFill) return;
        RectTransform r = barFill.rectTransform;
        r.anchorMin = new Vector2(0f, 0f);
        r.anchorMax = new Vector2(Mathf.Clamp01(amount), 1f);
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
        barFill.color = colour;
    }
}
