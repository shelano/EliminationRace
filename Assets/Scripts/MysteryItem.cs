using System.Collections.Generic;
using UnityEngine;

public class MysteryItem : MonoBehaviour
{
    public GameObject pickupVFX;
    private List<PlayerController> collectedPlayers = new List<PlayerController>();

    private void OnTriggerStay2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player == null || collectedPlayers.Contains(player))
        {
            return;
        }

        if (!player.CanCollectMysteryItem())
        {
            return;
        }

        player.CollectMysteryItem();
        if (pickupVFX != null)
{
    Instantiate(pickupVFX, transform.position, Quaternion.identity);
}
        collectedPlayers.Add(player);

        if (collectedPlayers.Count == 2)
        {
            Destroy(gameObject);
        }
    }
}
