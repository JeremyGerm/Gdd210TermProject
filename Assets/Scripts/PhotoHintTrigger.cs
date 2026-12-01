using UnityEngine;
using UnityEngine.InputSystem;

public class PhotoHintTrigger : MonoBehaviour
{
    private PhotoSpot activePhotoSpot;
    [SerializeField] private float dotThreshold = 0.1f-1;
    [SerializeField] private Transform cam;
    [SerializeField] private CameraToggle cameraToggle;
    [SerializeField] private GameObject tablePhoto;

    private void Update()
    {
        if (activePhotoSpot != null && cameraToggle.handheldCamera.isActiveAndEnabled)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                float dot = Vector3.Dot(cam.forward, (activePhotoSpot.Target - transform.position).normalized);

                if (dot >= (1f - dotThreshold))
                {
                    tablePhoto.SetActive(true);
                }
            }
        }

        Collider[] hits = Physics.OverlapSphere(transform.position, 1f);
        // find active photo spot
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].TryGetComponent<PhotoSpot>(out PhotoSpot photoSpot))
            {
                if (activePhotoSpot != photoSpot)
                {
                    if (activePhotoSpot != null)
                    {
                        activePhotoSpot.image.gameObject.SetActive(false);
                    }       
                    activePhotoSpot = photoSpot;
                    activePhotoSpot.image.sprite = activePhotoSpot.photoHintImage;
                    activePhotoSpot.image.gameObject.SetActive(true);
                    Debug.Log("Active Photo Spot: " + photoSpot.name);
                }

                return;
            }
        }

        if (activePhotoSpot != null)
        {
            activePhotoSpot.image.gameObject.SetActive(false);
            activePhotoSpot = null;
        }
    }

    private void OnDrawGizmos()
    {
        if (activePhotoSpot != null)
        {
            float dot = Vector3.Dot(cam.forward, (activePhotoSpot.Target - transform.position).normalized);

            if (dot >= (1f - dotThreshold))
            {
                Gizmos.color = Color.green;
            }
            else
            {
                Gizmos.color = Color.red;
            }

            Gizmos.DrawLine(transform.position + new Vector3(0, 1, 0), activePhotoSpot.Target);
        }
    }
}