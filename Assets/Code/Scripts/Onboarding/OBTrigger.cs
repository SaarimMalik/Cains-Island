using UnityEngine;

public class OBTrigger : MonoBehaviour
{
    [SerializeField] private OnboardingManager onboarding_manager;

    [SerializeField] private OnboardingType type;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            onboarding_manager.SendSignal(type);

            gameObject.SetActive(false);

            Debug.Log("ran");
        }
    }
}
