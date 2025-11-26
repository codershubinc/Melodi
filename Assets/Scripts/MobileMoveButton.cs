using UnityEngine;
using UnityEngine.EventSystems;

// Add this script to an on-screen button (e.g., an Image with an EventTrigger)
public class MobileMoveButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private Vector2 direction; // Set this in Inspector (e.g., 0,1 for Up)

    public void OnPointerDown(PointerEventData eventData)
    {
        if (PlayerNetwork.LocalPlayerInstance != null)
        {
            // Add our direction to the player's input
            PlayerNetwork.LocalPlayerInstance.MobileInput += direction;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (PlayerNetwork.LocalPlayerInstance != null)
        {
            // Remove our direction
            PlayerNetwork.LocalPlayerInstance.MobileInput -= direction;
        }
    }
}
