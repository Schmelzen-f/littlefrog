
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public int damage = 20;

    private CircleCollider2D attackCollider;

    // Lưu những Enemy đã nhận sát thương trong nhát chém hiện tại
    private HashSet<EnemyHP> hitEnemies = new HashSet<EnemyHP>();

    private bool isHitboxActive = false;

    private void Awake()
    {
        attackCollider = GetComponent<CircleCollider2D>();

        if (attackCollider == null)
        {
            Debug.LogError("Không tìm thấy CircleCollider2D!");
            return;
        }

        // Tắt hitbox khi bắt đầu game
        attackCollider.enabled = false;
    }

    // Chuẩn bị một nhát chém mới
    public void PrepareAttack()
    {
        DisableAttackHitbox();

        // Reset danh sách Enemy đã bị đánh
        hitEnemies.Clear();
    }

    // Animation Event: bắt đầu gây sát thương
    public void EnableAttackHitbox()
    {
        if (attackCollider == null) return;

        isHitboxActive = true;
        attackCollider.enabled = true;
    }

    // Animation Event: kết thúc gây sát thương
    public void DisableAttackHitbox()
    {
        isHitboxActive = false;

        if (attackCollider != null)
            attackCollider.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isHitboxActive) return;

        EnemyHP enemy = collision.GetComponentInParent<EnemyHP>();

        if (enemy == null) return;

        // Enemy đã bị đánh trong nhát chém này
        if (!hitEnemies.Add(enemy)) return;

        enemy.TakeDamage(damage);

        Debug.Log("Player da tan cong");
    }

    // Tạm giữ để PlayerMovement hiện tại không bị lỗi compile.
    // Sẽ bỏ sau khi kết nối lại Attack State.
    public void StartAttack()
    {
        PrepareAttack();
    }
}
