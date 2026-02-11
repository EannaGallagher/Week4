using UnityEngine;

public class FollowTransform : MonoBehaviour
{
    public Transform Target;

    public void Update()
    {
        if(Target != null)
        {
            transform.position = new Vector3(
                Target.position.x,
                Target.position.y,
                transform.position.z
            );
        }
    }
}
