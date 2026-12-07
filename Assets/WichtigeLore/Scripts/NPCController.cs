using System.Collections;
using TMPro;
using UnityEngine;

public class NPCController : MonoBehaviour
{
    Rigidbody rb;
    GameObject player;

    public TextMeshProUGUI interactionText;
    public AudioSource audioSource;

    bool playerDetection = false;
    bool resetText = false;
    bool HeardSound = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if(resetText)
        {
            interactionText.text = "Press E to talk";
            interactionText.color = Color.white;
        }

        if (playerDetection && Input.GetKeyDown(KeyCode.E))
        {
            interactionText.color = Color.red;
            if(!HeardSound)
            {
                audioSource.Play();
            }
            interactionText.text = "It swallowed my satellite phone";
            resetText = false;
            HeardSound = true;

        }
    }

    private void FixedUpdate()
    {
        rb.MoveRotation(LookAtY(player.transform)); 
    }

    private Quaternion LookAtY(Transform other)
    {
        Vector3 rotation = Quaternion.LookRotation(player.transform.position - transform.position).eulerAngles;
        rotation.x = 0;
        rotation.z = 0;
        return Quaternion.Lerp(transform.rotation, Quaternion.Euler(rotation), 14 * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) 
        {
            playerDetection = true;
            interactionText.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerDetection = false;
            resetText = true;
            interactionText.gameObject.SetActive(false);
            HeardSound = false;
        }
    }

}
