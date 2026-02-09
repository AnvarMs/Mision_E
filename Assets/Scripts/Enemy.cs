using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    public enum AISTATE { PETROL, CHASE, ATTACK }

    public Transform player;
    public NavMeshAgent agent;
    public Animator animator;
    public AISTATE enemySTATE;
    public float distanceOffset = 3f;
    public float checkPlayerRadius;
    public float checkSphearDestunce;
    public LayerMask layerMask;

    public float shootCalmTime = 3f;
    private float currentShootTime = 0;
    public float bulletSpeed;
    public GameObject bullet;
    public Transform bulletSpawn;

    public List<Transform> walkPoints = new List<Transform>();
    public Transform currentWalkPoint;

    private void Start()
    {
        currentWalkPoint = walkPoints[Random.Range(0, walkPoints.Count)];
        enemySTATE = AISTATE.PETROL;
        StartCoroutine(PetrolState());
    }

    private void Update()
    {
        CheckEnemy();
        float speed = agent.velocity.magnitude / agent.speed;
        if (enemySTATE == AISTATE.PETROL)
        {
            animator.SetFloat("speedOfEnemy", Mathf.Clamp(speed, 0f, 0.5f)); // Adjust this range as needed for walking
        }
        else if (enemySTATE == AISTATE.CHASE)
        {
            animator.SetFloat("speedOfEnemy", Mathf.Clamp(speed, 0.5f, 1f)); // Adjust this range as needed for running
        }else if(enemySTATE == AISTATE.ATTACK)
        {
            animator.SetFloat("speedOfEnemy", Mathf.Clamp(speed, 0f, 0.5f));
        }
    }

    public void ChangeState(AISTATE newSTATE)
    {
        if (enemySTATE == newSTATE) return;

        enemySTATE = newSTATE;
        StopAllCoroutines();

        switch (newSTATE)
        {
            case AISTATE.PETROL:
                StartCoroutine(PetrolState());
                break;
            case AISTATE.CHASE:
                StartCoroutine(ChaseState());
                break;
            case AISTATE.ATTACK:
                StartCoroutine(AttackState());
                break;
        }
    }

    IEnumerator PetrolState()
    {
        animator.SetBool("attack", false);
        while (enemySTATE == AISTATE.PETROL)
        {
            if (Vector3.Distance(transform.position, currentWalkPoint.position) < distanceOffset)
            {
                currentWalkPoint = walkPoints[Random.Range(0, walkPoints.Count)];
            }

            agent.SetDestination(currentWalkPoint.position);
            yield return new WaitForSeconds(5);
        }
    }

    IEnumerator ChaseState()
    {
        animator.SetBool("attack", false);
        while (enemySTATE == AISTATE.CHASE)
        {
            if (!GameManager.isEnemyAlive) yield break;

            if (Vector3.Distance(transform.position, player.position) < distanceOffset)
            {
                ChangeState(AISTATE.ATTACK);
                yield break;
            }
            else
            {
                agent.SetDestination(player.position);
            }

            yield return null;
        }
    }

    IEnumerator AttackState()
    {
        animator.SetBool("attack", true);
        while (enemySTATE == AISTATE.ATTACK)
        {
            if (!GameManager.isEnemyAlive) yield break;

            if (Vector3.Distance(transform.position, player.position) > distanceOffset)
            {
                ChangeState(AISTATE.CHASE);
                yield break;
            }
            else
            {
                Vector3 direction = player.position - transform.position;
                Quaternion rotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Euler(0, rotation.eulerAngles.y, 0);
                agent.stoppingDistance = 5f;
                distanceOffset = 6f;
                agent.SetDestination(player.position);

                if (currentShootTime <= 0)
                {
                    StartCoroutine(Shoot());
                    currentShootTime = shootCalmTime;
                }
                else
                {
                    currentShootTime -= Time.deltaTime;
                }
            }

            yield return null;
        }
    }

    void CheckEnemy()
    {
        if (Physics.CheckSphere(transform.position, checkPlayerRadius, layerMask) && GameManager.isPlayerAlive)
        {
            ChangeState(AISTATE.ATTACK);
        }
        else if (Physics.CheckSphere(transform.position, checkSphearDestunce, layerMask) && GameManager.isPlayerAlive)
        {
            ChangeState(AISTATE.CHASE);
        }
        else
        {
            ChangeState(AISTATE.PETROL);
        }
    }

    IEnumerator Shoot()
    {
        yield return new WaitForSeconds(1);
        RaycastHit hit;
        if (GameManager.isEnemyAlive && agent.velocity.magnitude / agent.speed < 0.01)
        {
            if (Physics.Raycast(transform.position, transform.forward, out hit, Mathf.Infinity, layerMask))
            {
                GameObject bull = Instantiate(bullet, bulletSpawn.position, bulletSpawn.rotation);
                bull.GetComponent<Rigidbody>().AddForce(bull.transform.forward * bulletSpeed, ForceMode.Impulse);
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, checkPlayerRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, checkSphearDestunce);
    }
}
