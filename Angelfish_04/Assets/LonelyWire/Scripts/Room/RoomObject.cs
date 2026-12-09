using UnityEngine;

// Marks something in the webcam room you can click: "door", "poster", or "mirror".
// It needs a 2D collider (BoxCollider2D) to be clickable.
namespace LonelyWire
{
    public class RoomObject : MonoBehaviour
    {
        public string id;
    }
}
