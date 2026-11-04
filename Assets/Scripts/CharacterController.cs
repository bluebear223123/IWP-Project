using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float YLock = 1f;
    private Vector3 targetPosition;
    private bool isMoving = false;


    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(
                Mouse.current.position.ReadValue()
            );

            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                //get the object at the mouse pos and check if its a tile, then set the player to move to that tile
                hit.collider.TryGetComponent<GridTile>(out GridTile tile);
                if (tile != null && tile.IsWalkable)
                {
                    tile.gameObject.GetComponent<Renderer>().material.color = Color.red;
                    targetPosition = tile.gameObject.transform.position;
                    isMoving = true;
                }
                else
                {
                    Debug.Log("Failed");
                }
                
            }

            

            // if (Physics.Raycast(ray, out hit))
            // {
                
            //     targetPosition = hit.point;
            //     isMoving = true;
            // }
        }

        if (isMoving)
        {
            Vector3 LockedY = new Vector3(targetPosition.x, YLock, targetPosition.z);

            transform.position = Vector3.MoveTowards(
                transform.position,
                LockedY,
                moveSpeed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, LockedY) < 0.05f)
            {
                isMoving = false;
            }
        }
    }
}
