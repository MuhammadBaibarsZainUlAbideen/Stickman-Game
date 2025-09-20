using UnityEngine;

public class Test : MonoBehaviour
{
    public ParticleSystem smoke;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            smoke.Emit(50); // emits 50 particles for testing
        }
    }
}
