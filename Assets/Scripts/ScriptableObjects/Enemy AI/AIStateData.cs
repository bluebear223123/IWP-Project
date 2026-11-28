using UnityEngine;

[CreateAssetMenu(fileName = "AIStateData", menuName = "Enemy AI/AIStateData")]
public abstract class AIStateData : ScriptableObject
{
    public abstract void EnterState(Enemy enemy);

    public abstract void UpdateState(Enemy enemy);

    public abstract void ExitState(Enemy enemy);
}
