using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public Transform pointA, pointB;
    public float speed = 2f;
    private Transform target;

    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();

        if (pointA != null) pointA.parent = null;
        if (pointB != null) pointB.parent = null;
        target = pointB;
    }

    void Update()
    {
     
        if (anim != null)
        {
         
            AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);

           
            if (stateInfo.IsName("attack_patrol") || stateInfo.IsName("die_patrol"))
            {
                return; 
            }
        }
     
        transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, target.position) < 0.1f)
 
        {
            if (target == pointA) target = pointB;
            else target = pointA;

            Flip();
        }
    }

    void Flip()
    {
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }

    private void OnDrawGizmos()
    {
        if (pointA != null && pointB != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(pointA.position, pointB.position);
        }
    }
}