using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityStandardAssets.Characters.FirstPerson;

public class GameController : MonoBehaviour
{
    public GameObject game;
    public GameObject gameCamera;
    public GameObject mainMenu;
    private GameObject player;
    public GameObject playerSpawnPoint;
    public Camera menuCamera;
    public AudioSource ambientAudioSource;

    public GameObject skeleton;

    public GameObject Bird_1;
    public GameObject Bird_2;
    public GameObject Bird_3;
    public GameObject Bird_4;
    public GameObject Bird_5;

    public GameObject spino;

    public static bool playAgainRequested = false;

    public void StartGame()
    {
        Debug.Log("Pressed");
        menuCamera.gameObject.SetActive(false);
        mainMenu.gameObject.SetActive(false);
        game.gameObject.SetActive(true);
        player.SetActive(true);
        gameCamera.gameObject.SetActive(true);
    }

    public void ResetGame()
    {
        //Geräusche zurücksetzen
        ambientAudioSource.volume = 1.0f;

        //Spieler zurücksetzen
        FirstPersonController controller = player.GetComponent<FirstPersonController>();
        controller.gameObject.SetActive(false);
        player.transform.position = playerSpawnPoint.transform.position;
        controller.gameObject.SetActive(true);
        controller.isHoldingBird = false;

        //Skelett zurücksetzen
        SkeletonController skeletonController = skeleton.GetComponent<SkeletonController>();
        skeletonController.birdCount = 0;
        skeletonController.isFirstInteraction = true;
        skeletonController.bird_1.SetActive(false);
        skeletonController.bird_2.SetActive(false);
        skeletonController.bird_3.SetActive(false);
        skeletonController.bird_4.SetActive(false);
        skeletonController.bird_5.SetActive(false);


        //Vögel zurücksetzen
        BirdController birdController1 = Bird_1.GetComponent<BirdController>();
        BirdController birdController2 = Bird_2.GetComponent<BirdController>();
        BirdController birdController3 = Bird_3.GetComponent<BirdController>();
        BirdController birdController4 = Bird_4.GetComponent<BirdController>();
        BirdController birdController5 = Bird_5.GetComponent<BirdController>();

        Bird_1.transform.position = birdController1.GetStartPosition();
        Bird_2.transform.position = birdController2.GetStartPosition();
        Bird_3.transform.position = birdController3.GetStartPosition();
        Bird_4.transform.position = birdController4.GetStartPosition();
        Bird_5.transform.position = birdController5.GetStartPosition();

        //Spino zurücksetzen
        spino.gameObject.SetActive(false);

        //Finale (Countdown, Musik) zurücksetzen
        skeletonController.ResetFinale();
       
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        game.SetActive(false);
        player.SetActive(false);

        if (playAgainRequested)
        {
            playAgainRequested = false;
            StartGame();
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
