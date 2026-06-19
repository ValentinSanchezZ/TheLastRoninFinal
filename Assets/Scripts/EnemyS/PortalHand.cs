using UnityEngine;

public class PortalHand : MonoBehaviour
{
    [SerializeField] private Animator handAnimator;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            handAnimator.SetTrigger("enter");
        }
    }
}
