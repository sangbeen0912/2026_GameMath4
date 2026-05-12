using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AttackManager : MonoBehaviour
{
    public GameObject spherePrefab;
    public PredictionLineRender predictionLine;
    public Transform p0;

    [Header("Bezier Settings")]
    public float p1Radius = 3f;
    public float p2Radius = 3f;
    public float p1Height = 4f;
    public float p2Height = 4f;

    [Header("Targeting Settings")]
    public float searchRadius = 20f; // 적을 감지할 반경
    public float bodySpread = 0.7f;  // 피격 위치 분산 정도

    public void OnAttack()
    {
        // 1. 우클릭 조준된 적이 있다면 그 적에게 10발 집중 포화
        if (predictionLine != null && predictionLine.endPos != null)
        {
            StartCoroutine(FireBurst(10, new List<Transform> { predictionLine.endPos }));
        }
        else
        {
            // 2. 조준된 적이 없다면 주변의 모든 적을 찾음
            List<Transform> nearbyEnemies = GetNearbyEnemies();

            if (nearbyEnemies.Count > 0)
            {
                StartCoroutine(FireBurst(10, nearbyEnemies));
            }
            else
            {
                Debug.Log("주변에 공격할 적이 없습니다.");
            }
        }
    }

    // 주변의 적들을 리스트로 반환하는 함수
    List<Transform> GetNearbyEnemies()
    {
        GameObject[] allEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        List<Transform> targets = new List<Transform>();

        foreach (GameObject enemy in allEnemies)
        {
            // 설정한 searchRadius 내에 있는 적만 리스트에 추가
            if (Vector3.Distance(transform.position, enemy.transform.position) <= searchRadius)
            {
                targets.Add(enemy.transform);
            }
        }
        return targets;
    }

    IEnumerator FireBurst(int count, List<Transform> targetList)
    {
        for (int i = 0; i < count; i++)
        {
            // 타겟 리스트에서 순차적으로 혹은 랜덤하게 대상을 정함
            // 여기서는 i % targetList.Count를 사용하여 적들에게 골고루 배분합니다.
            Transform currentTarget = targetList[i % targetList.Count];

            if (currentTarget != null)
            {
                SpawnProjectile(currentTarget);
            }

            yield return new WaitForSeconds(0.08f);
        }
    }

    void SpawnProjectile(Transform targetEnemy)
    {
        GameObject obj = Instantiate(spherePrefab, p0.position, Quaternion.identity);
        Bezier script = obj.GetComponent<Bezier>();

        // 몸 전체에 맞도록 랜덤 오차 적용
        Vector3 randomOffset = new Vector3(
            Random.Range(-bodySpread, bodySpread),
            Random.Range(-bodySpread, bodySpread),
            Random.Range(-bodySpread, bodySpread)
        );

        Vector3 targetPos = targetEnemy.position + (Vector3.up * 1.0f) + randomOffset;

        Vector2 rand1 = Random.insideUnitCircle * p1Radius;
        Vector3 p1 = p0.position + new Vector3(rand1.x, p1Height, rand1.y);

        Vector2 rand2 = Random.insideUnitCircle * p2Radius;
        Vector3 p2 = targetPos + new Vector3(rand2.x, p2Height, rand2.y);

        List<Vector3> path = new List<Vector3> { p0.position, p1, p2, targetPos };
        script.Init(path, 1.2f);
    }
}