using UnityEngine;
using UnityEngine.AI;


public class SpinoController : MonoBehaviour
{
    GameObject player;
    Rigidbody rb;
    AudioSource ambientAudioSource;
    public AudioSource spinoAudioSource;
    public NavMeshAgent agent;
    public GameObject SpinoAmbientAudioSource;
    public LayerMask whatIsGround, whatIsPlayer;
    public GameObject spinoSpawnPoint;
    public GameController gameController;


    bool soundPlayed;

    //Patrolling
    public Vector3 walkPoint;
    bool walkPointSet;
    public float walkPointRange;
    public float maxTimePerWalkPoint = 30f;
    float walkPointSetTime;

    //Attacking
    public float timeBetweenAttacks;
    bool alreadyAttacked;

    public float maxChaseTime = 12f;
    public float giveUpCooldown = 4f;
    float chaseStartTime = -1f;
    float ignorePlayerUntil = 0f;

    public float sightRange, attackRange;
    public bool playerInSightRange, playerInAttackRange;
    private bool playerSafe;

    SafeZoneController safeZoneNPC;
    SafeZoneController safeZoneSpawn;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void OnEnable()
    {
        CancelInvoke();
        alreadyAttacked = false;
        soundPlayed = false;
        chaseStartTime = -1f;
        ignorePlayerUntil = 0f;
        walkPointSet = false;

        if (spinoSpawnPoint != null)
        {
            if (agent != null && agent.isActiveAndEnabled)
            {
                agent.Warp(spinoSpawnPoint.transform.position);
                if (agent.isOnNavMesh) agent.isStopped = false;
            }
            else
            {
                transform.position = spinoSpawnPoint.transform.position;
            }
        }
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        ambientAudioSource = SpinoAmbientAudioSource.GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();

        if (agent != null && spinoSpawnPoint != null)
        {
            agent.enabled = false;
            agent.enabled = true;
            agent.Warp(spinoSpawnPoint.transform.position);
        }

        GameObject npcZone = GameObject.FindGameObjectWithTag("SafeZone");
        if (npcZone != null) safeZoneNPC = npcZone.GetComponent<SafeZoneController>();
        GameObject spawnZone = GameObject.FindGameObjectWithTag("SafeZoneSpawn");
        if (spawnZone != null) safeZoneSpawn = spawnZone.GetComponent<SafeZoneController>();
    }

    private void Update()
    {
        if (player == null) return;

        //Check for sight and attack range
        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);

        if (Time.time < ignorePlayerUntil && !alreadyAttacked)
        {
            playerInSightRange = false;
            playerInAttackRange = false;
        }

        //Check for SafeZone
        bool playerInNPCZone = safeZoneNPC != null && safeZoneNPC.playerInSafeZone;
        bool playerInSpawnZone = safeZoneSpawn != null && safeZoneSpawn.playerInSafeZone;
        playerSafe = playerInNPCZone || playerInSpawnZone;


        if (playerSafe)
        {
            agent.SetDestination(spinoSpawnPoint.transform.position);
            spinoAudioSource.volume = 0;
        }
        else
        {
            if (!playerInSightRange && !playerInAttackRange)
            {
                Patrolling();
            }

            if (playerInSightRange && !playerInAttackRange)
            {
                Chase();
            }

            if (playerInAttackRange && playerInSightRange)
            {
                Attack();
            }
        }
    }


    private void Patrolling()
    {
        agent.speed = 6f;
        chaseStartTime = -1f;

        ambientAudioSource.volume = 1;
        ambientAudioSource.mute = false;
        spinoAudioSource.volume = 0;

        if (soundPlayed)
        {
            spinoAudioSource.Stop();
            soundPlayed = false;
        }

        if (!walkPointSet)
        {
            SearchWalkPoint();
        }

        if (!walkPointSet) return;

        agent.SetDestination(walkPoint);

        if (agent.pathPending) return;

        bool reached = agent.remainingDistance < 3f;
        bool unreachable = agent.pathStatus != NavMeshPathStatus.PathComplete;
        bool tookTooLong = Time.time - walkPointSetTime > maxTimePerWalkPoint;

        if (reached || unreachable || tookTooLong)
        {
            walkPointSet = false;
        }
    }

    private void SearchWalkPoint()
    {
        for (int i = 0; i < 10; i++)
        {
            Vector2 random = Random.insideUnitCircle * walkPointRange;
            Vector3 candidate = transform.position + new Vector3(random.x, 0f, random.y);

            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 50f, NavMesh.AllAreas))
            {
                walkPoint = hit.position;
                walkPointSet = true;
                walkPointSetTime = Time.time;
                return;
            }
        }
    }

    private void Chase()
    {
        walkPointSet = false;

        if (chaseStartTime < 0f) chaseStartTime = Time.time;
        if (Time.time - chaseStartTime > maxChaseTime)
        {
            chaseStartTime = -1f;
            ignorePlayerUntil = Time.time + giveUpCooldown;
            Patrolling();
            return;
        }
        agent.SetDestination(player.transform.position);
        agent.speed = 22f;

        spinoAudioSource.volume = 1;

        if (!soundPlayed)
        {
            spinoAudioSource.Play();

            ambientAudioSource.Stop();
            ambientAudioSource.mute = true;
            ambientAudioSource.volume = 0;

            soundPlayed = true;
        }
    }

    private void Attack()
    {
        if (alreadyAttacked) return;

        agent.SetDestination(player.transform.position);
        rb.MoveRotation(LookAtY(player.transform));

        spinoAudioSource.volume = 1;

        if (!soundPlayed)
        {
            spinoAudioSource.Play();

            ambientAudioSource.Stop();
            ambientAudioSource.volume = 0;
            ambientAudioSource.mute = true;

            soundPlayed = true;
        }

        alreadyAttacked = true;
        if (agent.isOnNavMesh) agent.isStopped = true;

        JumpscareController.Play(this, () => gameController.ResetGame());
    }

    private Quaternion LookAtY(Transform other)
    {
        Vector3 rotation = Quaternion.LookRotation(player.transform.position - transform.position).eulerAngles;
        rotation.x = 0;
        rotation.z = 0;
        return Quaternion.Lerp(transform.rotation, Quaternion.Euler(rotation), 4 * Time.deltaTime);
    }

    public void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, walkPointRange);
    }
}
