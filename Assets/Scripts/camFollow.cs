using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class camFollow : MonoBehaviour
{
    public Transform target;          // The player or object to follow
    [SerializeField] private Vector3 offset = new Vector3(1, 2, -10);  // Camera offset
    public float smoothSpeed = 5f;    // Follow speed (higher = snappier)
    public bool notY;

    void LateUpdate()
    {
        if (target == null) return;

        // Target position with offset
        Vector3 desiredPosition = target.position + offset;
        if (notY)
        {
            desiredPosition.y = 1.07f;
        }

        // Smooth movement
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        
        // Apply to camera
        transform.position = smoothedPosition;
   }




}
