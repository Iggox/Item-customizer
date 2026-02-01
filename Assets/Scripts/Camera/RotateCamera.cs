using UnityEngine;

public class RotateCamera : MonoBehaviour
{
    public Transform cameraTransform;
    public Camera cameraView;

    private Vector3 originalX;
    private Vector3 originalY;

    private bool camRotation = false;
    private float mouseSensitive = 3.0f;
    private float rotationY;
    private float rotationX;
    private float originalZoom;

    public Transform target;

    private float distanceFromTarget = 1.0f;

    private Vector3 currentRotation;
    private Vector3 smoothVelocity = Vector3.zero;

    private float smoothTime = 0.2f;

    private void Awake()
    {
        originalX = cameraTransform.position; //guarda la posicion original
        originalY = cameraTransform.localEulerAngles; //guarda la rotacion original
        originalZoom = cameraView.fieldOfView;
    }

    void Update()
    {
        CameraRotation();
    }

    public void CameraRotation()
    {
        if (camRotation == true)
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitive;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitive;



            rotationY += mouseX;
            rotationX += mouseY;

            rotationX = Mathf.Clamp(rotationX, 0, 55);

            Vector3 nextRotation = new Vector3(rotationX, rotationY);

            //el atributo ref permite modificar el valor originial pasado por parametro tras finalizar la función en vez de copiar el valor originial para operar con él
            currentRotation = Vector3.SmoothDamp(currentRotation, nextRotation, ref smoothVelocity, smoothTime);

            cameraTransform.localEulerAngles = currentRotation;
            cameraTransform.position = target.position - cameraTransform.forward * distanceFromTarget;

            cameraZoom();
        }
        else if (camRotation == false)
        {
            cameraTransform.position = originalX;
            cameraTransform.localEulerAngles = new Vector3(originalY.x, originalY.y, originalY.z);
            cameraView.fieldOfView = originalZoom;
        }
    }

    public void cameraZoom()
    {
        float scrollZ = Input.GetAxis("Mouse ScrollWheel") * mouseSensitive;

        cameraTransform.position = new Vector3(cameraTransform.position.x, cameraTransform.position.y+0.15f, cameraTransform.position.z);
        cameraView.fieldOfView = Mathf.Clamp(cameraView.fieldOfView, 15, 80);
        if (scrollZ > 0)
        {
            cameraView.fieldOfView--;
        }
        else if (scrollZ < 0)
        {
            cameraView.fieldOfView++;
        }        
    }

    public void activateFreeCamera(){
        camRotation = (camRotation == true) ? false : true;
    }
}
