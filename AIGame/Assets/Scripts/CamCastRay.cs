using UnityEngine;

public class CamCastRay : MonoBehaviour
{
    public Camera camera;
    public GameObject soundManager;
    SoundManager smg;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (soundManager == null) { Debug.Log("assign sound manager in inspector"); }
        smg = soundManager.GetComponent<SoundManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit hit;

            Ray ray = camera.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.transform.gameObject.CompareTag("Ground"))
                {
                    Debug.Log("hit at: " + hit.point.ToString());
                    smg.triggerSound(hit.point);
                }
            }
        }
    }
}
