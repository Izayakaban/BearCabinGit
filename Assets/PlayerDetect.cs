using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDetect : MonoBehaviour
{
    public bool playerDetected;
    // Start is called before the first frame update

    EnemyMovement enemyMove;
    [SerializeField] private EnemyAnimation eAnim;

    [SerializeField] private SceneManagement scene;

    void Start()
    {
        playerDetected = false;

        enemyMove = GameObject.FindGameObjectWithTag("Enemy").GetComponent<EnemyMovement>();
        eAnim = GameObject.FindGameObjectWithTag("BearTag").GetComponent<EnemyAnimation>();

        scene = GameObject.FindGameObjectWithTag("SceneTag").GetComponent<SceneManagement>();
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "DetectionRangeTag")
        {
            if (!playerDetected)
            {
                playerDetected = true;
                eAnim.ChangeAnimation(true);
            }

        }

        if (other.gameObject.tag == "Enemy")
        {
            scene.LoadLoseScene();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "DetectionRangeTag")
        {
            StartCoroutine(StopChaseTimer(Random.Range(3,5)));
        }
    }

    //This adds a bit more chasing time so the bear doesn't stop following the player immediately after they leave the range
    private IEnumerator StopChaseTimer(int followTime)
    {
        yield return new WaitForSeconds(followTime);
        playerDetected = false;
        eAnim.ChangeAnimation(false);
    }
}
