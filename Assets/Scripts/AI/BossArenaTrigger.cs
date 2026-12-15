using UnityEngine;

namespace Nyangrak
{
    /// <summary>
    /// 보스 구역 진입 트리거. 플레이어가 들어오면 1회만 보스 인트로를 시작한다.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class BossArenaTrigger : MonoBehaviour
    {
        public BossAI targetBoss;

        [Tooltip("체크하면 중간 보스 전용 트리거로 동작한다. 씬의 다른 보스를 자동 탐색하지 않고, 중간 보스 인트로를 연출한다.")]
        public bool isMiniBossTrigger = false;

        [Tooltip("체크하면 보스 인트로 시작 시 보스 구역 입구를 막아 되돌아가지 못하게 한다.")]
        public bool closeEntranceBehind = false;
        public Collider entranceBlocker;

        private bool _triggered;

        private void Reset()
        {
            var col = GetComponent<Collider>();
            if (col != null) col.isTrigger = true;
        }

        private void Awake()
        {
            var col = GetComponent<Collider>();
            if (col != null) col.isTrigger = true;

            ResolveBoss();
        }

        private void Start()
        {
            ResolveBoss();
        }

        private void ResolveBoss()
        {
            if (targetBoss != null) return;

            // 트리거 역할(중간/최종)에 맞는 보스를 먼저 찾는다.
            BossAI[] candidates = FindObjectsByType<BossAI>();
            for (int i = 0; i < candidates.Length; i++)
            {
                BossAI candidate = candidates[i];
                if (candidate == null) continue;
                bool matchesRole = isMiniBossTrigger ? !candidate.isFinalBoss : candidate.isFinalBoss;
                if (matchesRole)
                {
                    targetBoss = candidate;
                    return;
                }
            }

            // 중간 보스 트리거는 씬의 최종 보스(GameManager.boss)를 잘못 잡지 않도록 폴백 탐색을 하지 않는다.
            if (isMiniBossTrigger) return;

            GameManager gm = GameManager.Instance;
            if (gm != null && gm.boss != null) targetBoss = gm.boss;
            if (targetBoss == null) targetBoss = FindAnyObjectByType<BossAI>();
        }

        private void OnTriggerEnter(Collider other)
        {
            TryTrigger(other);
        }

        private void OnTriggerStay(Collider other)
        {
            TryTrigger(other);
        }

        private void TryTrigger(Collider other)
        {
            if (_triggered || other == null) return;

            PlayerController player = other.GetComponent<PlayerController>();
            if (player == null) player = other.GetComponentInParent<PlayerController>();
            if (player == null || !player.IsAlive) return;

            if (targetBoss == null) ResolveBoss();
            if (targetBoss == null) return;

            GameManager gm = GameManager.Instance;
            if (gm == null) return;
            if (gm.CurrentState != GameState.Playing || gm.IsOutcomeLocked) return;

            // 이미 쓰러졌거나 이미 전투 중인 보스라면 인트로를 소비하지 않는다.
            if (!targetBoss.IsAlive || targetBoss.IsActive) return;

            if (isMiniBossTrigger || !targetBoss.isFinalBoss)
            {
                gm.TriggerMiniBossIntro(targetBoss);
            }
            else
            {
                gm.TriggerBossIntro(targetBoss);
            }

            // 인트로가 실제로 시작된 경우에만 트리거 소비 및 입구 차단을 수행한다.
            _triggered = true;

            if (closeEntranceBehind && entranceBlocker != null)
            {
                entranceBlocker.enabled = true;
            }
        }

        private void OnDrawGizmos()
        {
            var col = GetComponent<Collider>();
            if (col == null) return;

            Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.35f);
            Gizmos.matrix = transform.localToWorldMatrix;
            if (col is BoxCollider box)
            {
                Gizmos.DrawCube(box.center, box.size);
            }
            else if (col is SphereCollider sphere)
            {
                Gizmos.DrawSphere(sphere.center, sphere.radius);
            }
        }
    }
}
