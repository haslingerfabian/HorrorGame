using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public class SkeletonController : MonoBehaviour
{
    public TextMeshProUGUI interactionText;
    public TextMeshProUGUI loreText;
    public TextMeshProUGUI countdownText;
    public TextMeshProUGUI countdownTitle;
    public GameObject countdown;
    public FirstPersonController player;
    public GameObject playerObject;
    public GameObject spino;
    public AudioSource ambientAudioSource;
    public AudioSource EndingAudioSource;

    bool playerInReach = false;
    public bool isFirstInteraction = true;
    private bool timerRunning = false;
    private float timer = 60f;

    public GameObject bird_1;
    public GameObject bird_2;
    public GameObject bird_3;
    public GameObject bird_4;
    public GameObject bird_5;

    public GameObject objectToScarePlayer;
    private bool isFrozen = false;

    public float distanceBehindPlayer = 2f;

    public int birdCount = 0;

    string text = string.Empty;

    private void Start()
    {
        spino.SetActive(false);
        objectToScarePlayer.SetActive(false);
        LightBeamController.Add(gameObject, new Color(1f, 0.85f, 0.1f), 3f);
    }

    private void OnEnable()
    {
        FirstPersonController.WinReached += ShowWinScreen;
    }

    private void OnDisable()
    {
        FirstPersonController.WinReached -= ShowWinScreen;
    }

    private void ShowWinScreen()
    {
        StartFinalScare();
    }

    private bool finalScareStarted = false;

    private void StartFinalScare()
    {
        if (finalScareStarted) return;
        finalScareStarted = true;
        StartCoroutine(FinalScare());
    }

    private bool IsLookingAtScareObject()
    {
        Camera cam = Camera.main;
        if (cam == null) return false;
        Vector3 bodyCenter;
        float height;
        JumpscareController.EstimateFace(objectToScarePlayer.transform, out bodyCenter, out height);
        return Vector3.Angle(cam.transform.forward, bodyCenter - cam.transform.position) < 35f;
    }

    private IEnumerator FinalScare()
    {
        player.enabled = false;

        EndingAudioSource.Stop();

        Camera cam = Camera.main;
        Vector3 bodyCenter;
        float height;
        Vector3 face = JumpscareController.EstimateFace(objectToScarePlayer.transform, out bodyCenter, out height);
        Vector3 lookPoint = Vector3.Lerp(face, bodyCenter, 0.3f);

        if (cam != null)
        {
            Quaternion from = cam.transform.rotation;
            Quaternion to = Quaternion.LookRotation(lookPoint - cam.transform.position);
            float t = 0f;
            while (t < 0.6f)
            {
                t += Time.deltaTime;
                cam.transform.rotation = Quaternion.Slerp(from, to, Mathf.SmoothStep(0f, 1f, t / 0.6f));
                yield return null;
            }
        }

        yield return new WaitForSeconds(0.6f);

        AudioClip roar = JumpscareController.GetRoar(spino.GetComponent<SpinoController>());
        JumpscareController.Play(objectToScarePlayer.transform, roar, () => WinScreenController.Show(), false);
    }

    private readonly List<AudioSource> mutedSources = new List<AudioSource>();

    private void MuteOtherSounds()
    {
        foreach (AudioSource src in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
        {
            if (src == EndingAudioSource) continue;
            if (src.gameObject == player.gameObject) continue;
            if (src.mute) continue;
            src.mute = true;
            mutedSources.Add(src);
        }
    }

    private void UnmuteOtherSounds()
    {
        foreach (AudioSource src in mutedSources)
        {
            if (src != null) src.mute = false;
        }
        mutedSources.Clear();
    }

    public void ResetFinale()
    {
        UnmuteOtherSounds();
        StopAllCoroutines();
        timer = 60f;
        timerRunning = false;
        countdown.SetActive(false);
        countdownTitle.gameObject.SetActive(true);
        countdownText.alpha = 1f;
        countdownText.text = "1:00";
        finalScareStarted = false;
        EndingAudioSource.Stop();
        loreText.gameObject.SetActive(false);
    }

    void Update()
    {

        if (playerInReach && Input.GetKeyDown(KeyCode.E) && !player.isHoldingBird)
        {
            if (isFirstInteraction)
            {
                StartCoroutine(ReadLore());
            }
            else
            {
                interactionText.gameObject.SetActive(false);
                loreText.gameObject.SetActive(true);

                if(birdCount == 0)
                {
                    StartCoroutine(MakeLoreTextDisappear("I need birds."));
                }
                else if(birdCount > 0 && birdCount < 5)
                {
                    StartCoroutine(MakeLoreTextDisappear("I need more birds."));
                }
                else
                {
                    StartCoroutine(MakeLoreTextDisappear("Now you are beautiful again."));           
                }
            }
        }
        else if(playerInReach && Input.GetKeyDown(KeyCode.E) && player.isHoldingBird)
        {
            DeliverBird();
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (Input.GetKeyDown(KeyCode.Alpha1) && birdCount < 5)
        {
            DeliverBird();
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            while (birdCount < 5) DeliverBird();
        }
#endif

        if (isFrozen)
        {
            objectToScarePlayer.transform.position = objectToScarePlayer.transform.position;
            objectToScarePlayer.transform.rotation = Quaternion.identity;
        }
    }

    private void DeliverBird()
    {
        isFirstInteraction = false;
        player.isHoldingBird = false;
        birdCount++;

        if (birdCount == 1)
        {
            bird_1.SetActive(true);
            spino.SetActive(true);
        }
        else if (birdCount == 2)
        {
            bird_2.SetActive(true); 
        }
        else if (birdCount == 3)
        {
            bird_3.SetActive(true);
        }
        else if (birdCount == 4)
        {
            bird_4.SetActive(true);
        }
        else if (birdCount == 5 && !timerRunning)
        {
            bird_5.SetActive(true);
            countdown.SetActive(true);
            spino.SetActive(false);
            StartCoroutine(StartTimer());
        }
    }

    IEnumerator RampEndingVolume(float duration)
    {
        const float startVolume = 0.1f;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float progress = Mathf.Clamp01(t / duration);
            EndingAudioSource.volume = Mathf.Lerp(startVolume, 1f, progress * progress);
            yield return null;
        }
        EndingAudioSource.volume = 1f;
    }

    IEnumerator StartTimer()
    {
        timerRunning = true;
        MuteOtherSounds();
        EndingAudioSource.spatialBlend = 0f;
        EndingAudioSource.volume = 0.1f;
        EndingAudioSource.Play();
        StartCoroutine(RampEndingVolume(timer));

        while (timer > 0)
        {
            yield return new WaitForSeconds(1f); // Warten auf 1 Sekunde

            timer--;

            int minutes = Mathf.FloorToInt(timer / 60); // Minuten berechnen
            int seconds = Mathf.FloorToInt(timer % 60); // Sekunden berechnen
            countdownText.text = string.Format("{0:0}:{1:00}", minutes, seconds);
        }

        // Timer ist abgelaufen
        spino.SetActive(false);
        countdownText.text = "IT IS HERE";
        ambientAudioSource.volume = 0;
        countdownTitle.gameObject.SetActive(false);
        StartCoroutine(BlinkText());
        StartCoroutine(ScarePlayer());
    }

    private IEnumerator ScarePlayer()
    {
        int r = Random.Range(10, 26);
        yield return new WaitForSeconds(r);

        player.SetRunSpeed(0);
        player.SetWalkSpeed(0);

        yield return new WaitForSeconds(2f);

        objectToScarePlayer.SetActive(true);

        Vector3 adjustHeight = new Vector3(objectToScarePlayer.transform.position.x, objectToScarePlayer.transform.position.y - 2.5f, objectToScarePlayer.transform.position.z);
            
        objectToScarePlayer.transform.SetParent(null);

        objectToScarePlayer.transform.position = adjustHeight;

        Vector3 toPlayer = player.transform.position - objectToScarePlayer.transform.position;
        toPlayer.y = 0f;
        if (toPlayer.sqrMagnitude > 0.01f)
        {
            objectToScarePlayer.transform.rotation = Quaternion.LookRotation(toPlayer);
        }

        Debug.Log("Object appeared behind the player!");

        float waited = 0f;
        while (!finalScareStarted && waited < 20f)
        {
            if (IsLookingAtScareObject()) break;
            waited += Time.deltaTime;
            yield return null;
        }
        StartFinalScare();
    }

    private IEnumerator BlinkText()
    {
        while (true) 
        {
            countdownText.alpha = 1f;
            yield return new WaitForSeconds(0.6f);

            countdownText.alpha = 0f;
            yield return new WaitForSeconds(0.6f);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInReach = true;

            loreText.gameObject.SetActive(false);
            interactionText.gameObject.SetActive(true);
            interactionText.text = "Press E to interact";
        }
    }

 
    private void OnTriggerExit(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            playerInReach = false;
            interactionText.text = "Press E to talk";
            interactionText.gameObject.SetActive(false);
        }
    }

    IEnumerator MakeLoreTextDisappear(string text)
    {
        loreText.text = text;
        yield return new WaitForSeconds(4f);
        loreText.gameObject.SetActive(false);
    }

    IEnumerator ReadLore()
    {
        interactionText.gameObject.SetActive(false);
        loreText.gameObject.SetActive(true);
        loreText.text = "My darling has been made ugly by the bugs.";

        yield return new WaitForSeconds(4f);

        loreText.text = "I should make her pretty again - like the birds in the woods.";
        isFirstInteraction = false;

        yield return new WaitForSeconds(4f);
        loreText.gameObject.SetActive(false);
    }
}
