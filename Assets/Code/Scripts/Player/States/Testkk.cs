using UnityEngine;

public class Testkk : MonoBehaviour
{
    Global g;
    void Start()
    {
        g = Global.Instance;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            g.player_stateManager.SwitchState(g.player_stateManager.tutorialState);
        }
    }
}
