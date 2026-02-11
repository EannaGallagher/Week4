using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAim : MonoBehaviour
{
    private Vector2 mousePosition;
    private Vector3 worldPosition;

    void Update()
    {
        //screen to world
        worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
        worldPosition.z = 0;

        //2d transform.up is forward direction
        transform.up = worldPosition - transform.position;
    }

    void OnLook(InputValue inputValue)
    {
        //screen position (x,y)
        mousePosition = inputValue.Get<Vector2>();
    }
}
