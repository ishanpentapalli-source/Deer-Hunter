using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootingScript : MonoBehaviour
{
    public GameObject bulletEffectPrefab;
    public float maxDistance = 100f;
    public LayerMask WorkingLayers;
    public bool Ragdoll = false;
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            FireRayFromCamera();
        }
    }

    void FireRayFromCamera()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, maxDistance, WorkingLayers))
        {
            Debug.Log("Ray hit: " + hit.collider.gameObject.name);
            if (bulletEffectPrefab != null)
            {
                GameObject effect = Instantiate(bulletEffectPrefab, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(effect, 1f);
                if (hit.collider.gameObject.tag == "Deer")
                {              
                    hit.collider.gameObject.GetComponent<DeerAI>().TakeDamage(20);
                    
                }
            }
        }
    }
}

