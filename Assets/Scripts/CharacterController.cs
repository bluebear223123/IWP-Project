using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float YLock = 1f;
    private Vector3 targetPosition;
    private bool isMoving = false;
    private bool canMove = false;
    private bool confirmMove = false;

    void Update()
    {
        if (canMove){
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
        }
        if (isMoving && confirmMove)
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
                canMove = false;
                confirmMove = false;
            }
        }
    }

    public void EnableMovement()
    {
        canMove = true;
        Debug.Log("can move");
        confirmMove = false;
    }

    public void ConfirmMovement()
    {
        confirmMove = true;
        Debug.Log("confirm move");
    }

    public void Attack()
    {
        Debug.Log("Attack");
    }

    public void AttackConfirm()
    {
        Debug.Log("Attack Confirm");
    }
}
