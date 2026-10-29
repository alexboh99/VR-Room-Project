using UnityEngine;

// This script spins the record player round and round.
public class SpinRecord : MonoBehaviour
{
    // How fast it spins (degrees every second). A real record is about 200.
    public float speed = 200f;

    void Update()
    {
        // Turn a tiny bit every frame.
        // Time.deltaTime keeps the speed the same on fast and slow computers.
        transform.Rotate(0f, speed * Time.deltaTime, 0f);
    }
}
