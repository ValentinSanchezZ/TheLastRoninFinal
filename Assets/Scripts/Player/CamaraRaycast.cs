using UnityEngine;
//Hecho por Valentin Sanchez

namespace TheLastRonin.CameraRaycast
{
    

public class CamaraRaycast : MonoBehaviour
{
    public Vector3 hitPoint;

    [SerializeField] private LayerMask layerMask;
    [SerializeField] private float debugRayDistance = 100f;

    void Update()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.65f, 0));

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
}
}