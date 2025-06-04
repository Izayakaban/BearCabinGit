using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnimation : MonoBehaviour
{

    //[SerializeField] private PlayerDetect playerDetect;

    private Animator eAnimator;
    // Start is called before the first frame update
    void Start()
    {
        //playerDetect = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerDetect>();

        eAnimator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ChangeAnimation(bool isChasing)
    {
        if (eAnimator != null)
        {
            if (isChasing)
            {
                eAnimator.SetTrigger("RunTrigger");
            }
            else if (!isChasing)
            {
                eAnimator.SetTrigger("WalkTrigger");
            }
        } 
    }
}
