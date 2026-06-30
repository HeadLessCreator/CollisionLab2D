using UnityEngine;

public enum Team { Player, Enemy, Neutral }
public enum ActorState { Idle, Move, Attack, Hit, Down, Dead }
public enum ShapeType { Rect, Circle }

public struct AttackData
{
    public int Id;
    public float Damage;
    public float LineRange;    // Z축(GroundY) 공격 허용 오차
    public float MinHitHeight;
    public float MaxHitHeight;
    public Rect HitBox;
}