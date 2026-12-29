using Unity.Behavior;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class SoundManager : MonoBehaviour
{
    //public BlackboardReference bb;
    public SoundEvent soundEventChannel;
    public GameObject enemy;
    BlackboardVariable vrbl;
    bool trigEvent = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    { 
    }

    // Update is called once per frame
    void Update()
    {
        /*if (trigEvent && Time.time > 2.0f)
        {
            Debug.Log("trigger sound event");
            triggerSound(transform.position);
            trigEvent = false;
        }*/
    }

    public void triggerSound(Vector3 location)
    {
        soundEventChannel.SendEventMessage(location);
    }
}
