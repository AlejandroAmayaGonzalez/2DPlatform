using UnityEngine;

public class ParallaxEffect : MonoBehaviour{
    [Range(0f, 1f)]
    [SerializeField] private float parallaxEffectMultiplier = 0.5f;

    private Transform cameraTransform;
    private Vector3 lastCameraPosition;

    private void Start(){
        cameraTransform = Camera.main.transform;
        lastCameraPosition = cameraTransform.position;
    }

    /// <summary>
    /// Updates the position of the background based on the camera's movement to create a parallax effect.
    /// </summary>
    private void LateUpdate(){
        Vector3 backgroundMovement = cameraTransform.position - lastCameraPosition;
        transform.position += new Vector3(backgroundMovement.x * parallaxEffectMultiplier, backgroundMovement.y * parallaxEffectMultiplier, 0);
        lastCameraPosition = cameraTransform.position;
    }
}
