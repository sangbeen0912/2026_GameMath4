using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AttackManager : MonoBehaviour
{
    public GameObject spherePrefab;
    public PredictionLineRender predictionLine; // 조준선 스크립트 연결
    public Transform p0; // 발사 시작 지점

    [Header("Bezier Settings")]
    public float p1Radius = 3f;
    public float p2Radius = 3f;
    public float p1Height = 4f;
    public float p2Height = 4f;

    // 좌클릭 공격 시 호출
    public void OnAttack()
    {
        Transform target = null;

        // 1. 먼저 우클릭으로 조준된 적이 있는지 확인
        if (predictionLine != null && predictionLine.endPos != null)
        {
            target = predictionLine.endPos;
            Debug.Log($"조준된 타겟 공격: {target.name}");
        }
        else
        {
            // 2. 조준된 적이 없다면 가장 가까운 적을 찾음
            target = GetClosestEnemy();
            if (target != null)
            {
                Debug.Log($"가까운 타겟 자동 검색 공격: {target.name}");
            }
        }

        // 3. 타겟이 결정되었다면 발사
        if (target != null)
        {
            StartCoroutine(FireBurst(15, target));
        }
        else
        {
            Debug.Log("주변에 공격할 적이 없습니다.");
        }
    }

    // 가장 가까운 적을 찾는 헬퍼 함수
    Transform GetClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject closest = null;
        float minDistance = Mathf.Infinity;
        Vector3 currentPos = transform.position;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(currentPos, enemy.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closest = enemy;
            }
        }

        return closest != null ? closest.transform : null;
    }

    IEnumerator FireBurst(int count, Transform targetEnemy)
    {
        for (int i = 0; i < count; i++)
        {
            // 발사 도중 타겟이 파괴될 수 있으므로 체크
            if (targetEnemy == null) yield break;

            SpawnProjectile(targetEnemy);
            yield return new WaitForSeconds(0.08f);
        }
    }

    void SpawnProjectile(Transform targetEnemy)
    {
        GameObject obj = Instantiate(spherePrefab, p0.position, Quaternion.identity);
        Bezier script = obj.GetComponent<Bezier>();

        // 적의 위치 (약간 위쪽 가슴 높이 보정)
        Vector3 targetPos = targetEnemy.position + Vector3.up * 0.5f;

        // 제어점 생성
        Vector2 rand1 = Random.insideUnitCircle * p1Radius;
        Vector3 p1 = p0.position + new Vector3(rand1.x, p1Height, rand1.y);

        Vector2 rand2 = Random.insideUnitCircle * p2Radius;
        Vector3 p2 = targetPos + new Vector3(rand2.x, p2Height, rand2.y);

        List<Vector3> path = new List<Vector3> { p0.position, p1, p2, targetPos };

        script.Init(path, 1.2f);
    }
}