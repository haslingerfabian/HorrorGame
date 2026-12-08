using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityStandardAssets.Characters.FirstPerson;

public class BirdController : MonoBehaviour
{
    public bool hasBeenCollected = false;
    bool playerInReach = false;

    Vector3 startingPosition;

    public TextMeshProUGUI interactionText;
    public FirstPersonController player;

    private void Start()
    {
        startingPosition = new Vector3(transform.position.x, transform.position.y, transform.position.z);
        LightBeamController.Add(gameObject, Color.red, 1.5f);
        Debug.Log(startingPosition);    
    }

    void Update()
    {
        if (playerInReach && Input.GetKeyDown(KeyCode.E) && !player.isHoldingBird)
        {
            player.isHoldingBird = true;
            interactionText.text = "Press E to pick up";
            interactionText.gameObject.SetActive(false);

            //Destroy(gameObject);
            transform.position = new Vector3(transform.position.x, transform.position.y - 100, transform.position.z);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        string text = string.Empty;

        if (other.CompareTag("Player"))
        {
            if(player.isHoldingBird)
            {
                interactionText.color = Color.red;
                text = "No space for this";
            }
            else
            {
                interactionText.color = Color.white;
                text = "Press E to pick up";
            }
            playerInReach = true;
            interactionText.gameObject.SetActive(true);
            interactionText.text = text;
        }
    }

    public Vector3 GetStartPosition()
    {
        return startingPosition;
    }

    private void OnTriggerExit(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            playerInReach = false;
            interactionText.text = "Press E to talk";
            interactionText.color = Color.white;
            interactionText.gameObject.SetActive(false);   
        }
    }
}
