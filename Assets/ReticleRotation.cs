using UnityEngine;

public class ReticleRotation : MonoBehaviour
{
   
    void Update()
    {
        transform.Rotate(0f, 3f, 0f, Space.World);
    }

}
