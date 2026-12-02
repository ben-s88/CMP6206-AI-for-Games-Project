using Unity.Behavior;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class SoundManager : MonoBehaviour
{
    //public BlackboardReference bb;
    public SoundEvent soundEventChannel;
    public GameObject enemy;
    BlackboardVariable vrbl;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    { 
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time > 2.0f)
        {
            triggerSound(enemy.transform.position);
        }
    }

    void triggerSound(Vector3 location)
    {
        soundEventChannel.SendEventMessage(location);
    }
}
