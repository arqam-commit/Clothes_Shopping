using UnityEngine;

public class Door : MonoBehaviour
{
    public bool isOpen = false;

    public float openAngle = 90f;
    public float speed = 2f;

    public float interactDistance = 3f;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    private Transform player;

    void Start()
    {
        closedRotation = transform.rotation;

        openRotation = Quaternion.Euler(
            transform.eulerAngles + new Vector3(0, openAngle, 0)
        );

        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        float distance =
            Vector3.Distance(player.position, transform.position);

        if (distance <= interactDistance)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                ToggleDoor();
            }
        }

        Quaternion targetRotation =
            isOpen ? openRotation : closedRotation;

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * speed
        );
    }

    public void ToggleDoor()
    {
        isOpen = !isOpen;
    }
}