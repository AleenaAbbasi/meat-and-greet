using System.Collections.Generic;
using UnityEngine;

//the row of order cards at the top of the screen. Put this on the OrderBoard object inside the HUD.
//a card appears when a customer orders and disappears when they are served or leave.
public class OrderBoard : MonoBehaviour
{
    public OrderCard cardPrefab;
    public Transform cardParent;    //the object with the Horizontal Layout Group (can be this object)

    [Header("Bar colours")]
    public Color fullColour = new Color(0.35f, 0.85f, 0.4f);   //green: lots of time left
    public Color midColour = new Color(0.95f, 0.8f, 0.2f);     //yellow: half
    public Color lowColour = new Color(0.9f, 0.25f, 0.2f);     //red: about to leave

    readonly Dictionary<Order, OrderCard> cards = new Dictionary<Order, OrderCard>();
    readonly List<Order> gone = new List<Order>();

    void Update()
    {
        if (cardPrefab == null) return;
        if (cardParent == null) cardParent = transform;

        //game over: clear the board
        if (GameManager.Instance != null && GameManager.Instance.IsOver)
        {
            foreach (OrderCard c in cards.Values)
                if (c != null) Destroy(c.gameObject);
            cards.Clear();
            return;
        }

        //new or still waiting orders: make sure they have a card, and update the bar
        foreach (Order order in OrderManager.Active)
        {
            if (order.served) continue;

            if (!cards.TryGetValue(order, out OrderCard card))
            {
                card = Instantiate(cardPrefab, cardParent);
                card.Setup(order);
                cards.Add(order, card);
            }
            card.SetBar(order.patience, BarColour(order.patience));
        }

        //served or gone orders: remove their card
        gone.Clear();
        foreach (var pair in cards)
        {
            bool stillWaiting = false;
            foreach (Order order in OrderManager.Active)
                if (order == pair.Key && !order.served) { stillWaiting = true; break; }
            if (!stillWaiting) gone.Add(pair.Key);
        }
        foreach (Order order in gone)
        {
            if (cards[order] != null) Destroy(cards[order].gameObject);
            cards.Remove(order);
        }
    }

    Color BarColour(float amount)
    {
        return amount > 0.5f
            ? Color.Lerp(midColour, fullColour, (amount - 0.5f) * 2f)
            : Color.Lerp(lowColour, midColour, amount * 2f);
    }
}
