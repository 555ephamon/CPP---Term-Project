using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public float minXPos;
    public float maxXPos;
    public float minYPos;
    public float maxYPos;
    public Transform target;
    public float cameraSpeed = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        GameManager.Instance.OnPlayerSpawned += SetTarget;
        GameManager.Instance.OnPlayerRespawned += UpdateCameraPosition;
    }

    //regular update function is specifically linked to computer's tick rate - useful for input handling/rendering
    //fixed update runs on exact fixed time (60FPS = 1/60 = 0.016666s) - useful for physics as a proper fixed update that is decoupled from rendering and allows for more consistent physics behaviour
    //late update is the last update in a fram after all fixed update and update cycles have run. Unity specifies that LateUpdate is generally useful for camera movement as it is the last thing that will happen in a frame

    // Update is called once per frame
    void LateUpdate()
    {
        if (target == null) //this is an exit condition is object that needs to be run does not exist
        {
            //TryGetPlayerInstance();
            return;
        }
        //need to capture current pos in order to modify x position for this update
        Vector3 currentPos = transform.position;
        //modify to a clamp of x min and max values... if you wanted more functionality - here is where should modify camera positions
        currentPos.x = Mathf.Clamp(target.position.x, minXPos, maxXPos);
        currentPos.y = Mathf.Clamp(target.position.y, minYPos, maxYPos);


        transform.position = Vector3.MoveTowards(transform.position, currentPos, cameraSpeed * Time.deltaTime);
    }
    void SetTarget(PlayerController pc)
    {
        target = pc.transform;
    }

    void UpdateCameraPosition(PlayerController pc)
{
    Vector3 newPosition = transform.position;

    newPosition.x = Mathf.Clamp(pc.transform.position.x, minXPos, maxXPos);
    newPosition.y = Mathf.Clamp(pc.transform.position.y, minYPos, maxYPos);

    transform.position = newPosition;
}
    void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPlayerSpawned -= SetTarget;
            GameManager.Instance.OnPlayerRespawned -= UpdateCameraPosition;
        }
    }
}

