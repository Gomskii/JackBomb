using UnityEngine;

public class ScrollSideways : MonoBehaviour
{
    public float speed = 0.2f;

    void Update()
    {
        transform.position -= Camera.main.transform.right * speed * Time.deltaTime;
    }
}