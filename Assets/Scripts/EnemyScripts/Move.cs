using UnityEngine;

public class Move : MonoBehaviour
{
    protected Rigidbody2D rb;
    [SerializeField] protected GameObject target;
    protected Vector3 targetPosition;
    [SerializeField] protected float moveSpeed;
    [SerializeField] protected float currentSpeed;
    protected bool pause;

    Animator bodyAnimator;
    Animator childAnimator;

    public bool Pause
    {
        get
        {
            return pause;
        }
        set
        {
            pause = value;
        }
    }
    public GameObject Target
    {
        get
        {
            return target;
        }
    }
    public float Speed
    {
        get
        {
            return moveSpeed;
        }
    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyAnimator = GetComponent<Animator>();
        if (transform.childCount > 0)
        {
            childAnimator = transform.GetChild(0).GetComponent<Animator>();
        }
    }

    private void Update()
    {
        Moving();
    }

    protected virtual void Moving()
    {
        if (!pause)
        {
            if (rb != null)
            {
                rb.linearVelocity = transform.right * moveSpeed;
            }
            if (bodyAnimator != null)
            {
                bodyAnimator.SetFloat("Speed", 1);
            }
            else if (childAnimator != null)
            {
                childAnimator.SetFloat("Speed", 1);
            }
        }
        else
        {
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
            if (bodyAnimator != null)
            {
                bodyAnimator.SetFloat("Speed", 0);
            }
            else if (childAnimator != null)
            {
                childAnimator.SetFloat("Speed", 1);
            }
        }
    }
    public virtual void SpeedReset()
    {
        currentSpeed = moveSpeed;
    }
}
