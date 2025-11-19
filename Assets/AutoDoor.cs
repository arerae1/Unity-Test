using UnityEngine;

public class AutoDoor : MonoBehaviour
{
    public enum DoorState
    {
        Closed,
        Closing,
        Open,
        Opening
    }

    DoorState State;
    public float Duration = 1.0f;
    public GameObject Hinge;
    float TimeLine;

    // Update is called once per frame
    void Update()
    {
        switch (State)
        {
            case DoorState.Opening:
                Hinge.transform.Rotate(0,(90f / Duration) * Time.deltaTime,0);
                TimeLine -= Time.deltaTime;
                if (TimeLine <= 0.0f)
                {
                    State = DoorState.Open;
                }
                break;
            case DoorState.Closing:
                Hinge.transform.Rotate(0,(-90f / Duration) * Time.deltaTime,0);
                TimeLine -= Time.deltaTime;
                if (TimeLine <= 0.0f)
                {
                    State = DoorState.Closed;
                }
                break;
            default:
                // Do nothing
                break;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        switch (State)
        {
            case DoorState.Closed:
                Debug.Log("Opening!");
                TimeLine = Duration;
                State = DoorState.Opening;
                break;
            default:
                // Ignore
                break;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        switch (State)
        {
            case DoorState.Open:
                Debug.Log("Closing!");
                TimeLine = Duration;
                State = DoorState.Closing;
                break;
            default:
                // Ignore
                break;
        }
    }
}
