using UnityEngine;
using UnityEngine.InputSystem; 

[RequireComponent(typeof(LineRenderer))]
public class PredictionLineRender : MonoBehaviour
{
    public Transform startPos;    // 조준선 시작점 
    public Transform endPos;      // 타겟팅 된 적의 Transform
    [Range(1f, 5f)] public float extend = 1.5f;

    private LineRenderer lr;

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.widthMultiplier = 0.05f;
        lr.material = new Material(Shader.Find("Unlit/Color"))
        {
            color = Color.red
        };

     
    }

    
    public void OnRightClick(InputValue value)
    {
        // 클릭되지 않았을 때는 무시
        if (!value.isPressed) return;

        // 마우스 위치로부터 레이(Ray) 발사
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            // [타게팅] 클릭한 물체의 태그가 "Enemy"인 경우
            if (hit.collider.CompareTag("Enemy"))
            {
                endPos = hit.transform;
                lr.enabled = true; // 조준선 켜기
            }
        }
        else
        {
            // [초기화] 빈 공간을 클릭한 경우
            endPos = null;
            lr.enabled = false; // 조준선 끄기
        }
    }

    void Update()
    {
        // 타겟(endPos)이 없으면 아래 로직을 실행하지 않음
        if (!startPos || !endPos) return;

        Vector3 a = startPos.position;
        Vector3 b = endPos.position;

        // LerpUnclamped를 통해 타겟 너머까지 선을 연장
        Vector3 pred = Vector3.LerpUnclamped(a, b, extend);

        lr.SetPosition(0, a);
        lr.SetPosition(1, pred);
    }
}