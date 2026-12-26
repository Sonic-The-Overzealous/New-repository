using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ArenaActor : MonoBehaviour
{
    [Header("Arena Clamping")]
    [SerializeField] protected float arenaPadding = 0.35f;
    [SerializeField] protected Vector2 fallbackArenaCenter = Vector2.zero;
    [SerializeField] protected float fallbackArenaWidth = 8f;
    [SerializeField] protected float fallbackArenaHeight = 6f;

    protected void MoveAndClamp(Vector2 displacement)
    {
        transform.position += (Vector3)displacement;
        ClampToArena();
    }

    protected void ClampToArena()
    {
        GetArenaBounds(out Vector2 center, out float halfW, out float halfH);

        float minX = center.x - Mathf.Max(0f, halfW - arenaPadding);
        float maxX = center.x + Mathf.Max(0f, halfW - arenaPadding);
        float minY = center.y - Mathf.Max(0f, halfH - arenaPadding);
        float maxY = center.y + Mathf.Max(0f, halfH - arenaPadding);

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        transform.position = pos;
    }

    protected void GetArenaBounds(out Vector2 center, out float halfW, out float halfH)
    {
        if (BattleManager.Instance != null)
        {
            center = BattleManager.Instance.transform.position;
            halfW = BattleManager.Instance.arenaWidth * 0.5f;
            halfH = BattleManager.Instance.arenaHeight * 0.5f;
        }
        else
        {
            center = fallbackArenaCenter;
            halfW = fallbackArenaWidth * 0.5f;
            halfH = fallbackArenaHeight * 0.5f;
        }
    }
}