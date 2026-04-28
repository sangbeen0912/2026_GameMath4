using UnityEngine;

public class LerpMover : MonoBehaviour
{
    public Transform startPos;
    public Transform endPos;

    [SerializeField] private float duration = 2f;
    [SerializeField] private float t = 0f;

    void Update()
    {
        // Time.time / duration 값이 0~1 사이를 무한히 왕복합니다.
        t = Mathf.PingPong(Time.time / duration, 1f);

        Vector3 a = startPos.position;
        Vector3 b = endPos.position;

        // 계산된 t를 사용하여 위치 보간
        Vector3 p = (1f - t) * a + t * b;
        transform.position = p;
    }
}
