using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
 {
 public GameObject target;
    public Vector3 offset;

    void Update()
    {
        if (target != null)
        {
            transform.position = target.transform.position + offset;
        }
    }
}
