using JetBrains.Annotations;
using UnityEngine;

[CreateAssetMenu(fileName = "CollectibleSO", menuName = "Scriptable Objects/CollectibleSO")]
public class CollectibleSO : ScriptableObject
{
    [SerializeField] private int scoreValue;

    public int getScoreValue()
    {
        return scoreValue;
    }

    [SerializeField] private Collectible prefab;
}
