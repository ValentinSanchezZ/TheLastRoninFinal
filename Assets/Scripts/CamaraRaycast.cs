using UnityEngine;

public class CamaraRaycast : MonoBehaviour
{
    [SerializeField] public Vector3 hitPoint;
    public LayerMask layerMask;
    public float debugRayDistance = 100f; 
    [SerializeField] private Transform RayCheck;

    void Update()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, layerMask))
        {
            hitPoint = hit.point;
            
            
            Debug.DrawLine(ray.origin, hitPoint, Color.red);
            
            Debug.DrawRay(hitPoint, Vector3.up * 0.5f, Color.green); 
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
            Gizmos.DrawRay(RayCheck.position, Vector3.down * debugRayDistance);
        }
    }
}
