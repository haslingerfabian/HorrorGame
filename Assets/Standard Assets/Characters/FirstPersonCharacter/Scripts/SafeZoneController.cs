using UnityEngine;

public class SafeZoneController : MonoBehaviour
{
    public bool playerInSafeZone = false;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Prüft, ob es der Spieler ist
        {
            playerInSafeZone = true;
            Debug.Log("Spieler ist in der Safe Zone!");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInSafeZone = false;
            Debug.Log("Spieler hat die Safe Zone verlassen!");
        }
    }
}
