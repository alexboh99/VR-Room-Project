using UnityEngine;

public class LiftController : MonoBehaviour
{
    public Animator animator;
    public float liftTime = 12f;

    float progress;
    int direction;

    void Start()
    {
        animator.speed = 0;
    }

    public void PressGreen()
    {
        direction = 1;
    }

    public void PressRed()
    {
        if (direction == 0)
        {
            direction = -1;
        }
        else
        {
            direction = 0;
        }
    }

    void Update()
    {
        progress = progress + direction * Time.deltaTime / liftTime;
        progress = Mathf.Clamp01(progress);

        if (progress == 0 || progress == 1)
        {
            direction = 0;
        }

        animator.Play("LiftUp", 0, progress);

    }
}
