using System;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class ShowRadiusGizmo : MonoBehaviour
{
    private void Start()
    {
        OnDrawGizmos();
    }

    private void OnDrawGizmos()
    {
        var collider = GetComponent<CircleCollider2D>();
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position + (Vector3)collider.offset, collider.radius);
    }
}