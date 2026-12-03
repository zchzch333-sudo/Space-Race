using UnityEngine;

public class Hazard : MonoBehaviour
{
    public int hazardType = 1;
    public Transform player;
    public Vector3 targetPosition;
    private Vector3 startPosition;
    private bool following = false;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        if (hazardType == 3)
        {
            FollowPlayer();
        }
        else
        {
            Move();
        }
    }

    void Move()
    {
        transform.position = Vector3.MoveTowards(
            transform.position, targetPosition, 2 * Time.deltaTime);

        if (transform.position == targetPosition)
        {
            if (hazardType == 1)
            {
                transform.position = startPosition;
            }
            else
            {
                targetPosition = startPosition;
                startPosition = transform.position;
            }
        }
    }

    void FollowPlayer()
    {
        if (Vector3.Distance(transform.position, player.position) < 10)
        {
            following = true;
        }

        if (following == true)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, player.position, 2 * Time.deltaTime);

            if (Vector3.Distance(transform.position, player.position) > 15)
            {
                Respawn();
            }
        }
    }

    void Respawn()
    {
        following = false;

        Vector3 randomPosition = new Vector3(
            Random.Range(0f, 1f),
            Random.Range(0f, 1f),
            Camera.main.WorldToScreenPoint(transform.position).z);

        transform.position = Camera.main.ViewportToWorldPoint(randomPosition);
    }
    public void ResetFollowing()
    {
        if (following == true)
        {
            Respawn();
        }
    }
}