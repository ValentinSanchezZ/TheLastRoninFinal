using UnityEngine;

public class CamaraRaycast : MonoBehaviour
{
    [SerializeField] public Vector3 hitPoint;
    public LayerMask layerMask;
    public float debugRayDistance = 100f; 
    [SerializeField] private Transform RayCheck;

    void Update()
    {
        Ray ray = new Ray(RayCheck.position, RayCheck.forward); 
    RaycastHit hit;

    if (Physics.Raycast(ray, out hit, Mathf.Infinity, layerMask))
    {
        hitPoint = hit.point;
        Debug.DrawLine(ray.origin, hitPoint, Color.red);
    }
    else
    {
        hitPoint = ray.GetPoint(debugRayDistance);
        Debug.DrawRay(ray.origin, ray.direction * debugRayDistance, Color.yellow);
    }
        
    }
    private void OnDrawGizmos()
    {
        if (RayCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(RayCheck.position, RayCheck.forward * debugRayDistance);
        }
    }
}
