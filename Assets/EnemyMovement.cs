using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    //Target Positions and AI
    [SerializeField] private Transform playerPos;
    [SerializeField] private Transform[] walkPoints;
    private NavMeshAgent agent;

    //Outside References
    public PlayerDetect detect;
    public GameObject playerObject;




    // Start is called before the first frame update
    void Start()
    {
        //Enemy Setup
        agent = GetComponent<NavMeshAgent>();
        NewWalkPoint(Random.Range(0, walkPoints.Length));
        StartCoroutine(NewWalkPosTimer(Random.Range(9, 13)));

        //Initialize Script
        detect = playerObject.GetComponent<PlayerDetect>();
    }

    void Awake()
    {
        StartCoroutine(GrowlTimer());
    }

    private IEnumerator GrowlTimer()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(7, 16));
            FindObjectOfType<AudioManagement>().Play("Growl"); 
        }
        
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "WalkPointTag")
        {
            NewWalkPoint(Random.Range(0, walkPoints.Length));
        }

        if (other.gameObject.tag == "SafeTag")
        {
            NewWalkPoint(Random.Range(0, walkPoints.Length));
        }
    }

    void NewWalkPoint(int pointNumber)
    {
        //Check if player was in range
        if (!detect.playerDetected)
        {
            //If No, then PICK A WALKPOINT
            agent.SetDestination(walkPoints[pointNumber].position);
        }

    }

    private IEnumerator NewWalkPosTimer(int interval)
    {
        while (true)
        {
            yield return new WaitForSeconds(interval);
            NewWalkPoint(Random.Range(0, walkPoints.Length));
        }
    }

    private void Update()
    {
        if (detect.playerDetected)
        {
            agent.SetDestination(playerPos.position);
        }
    }

    
}
