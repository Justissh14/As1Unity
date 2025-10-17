using UnityEngine;
using TMPro;

public class CounterUIManager : MonoBehaviour
{
    [Header("UiTexts")]
    [SerializeField] private TextMeshProUGUI _NPCKllCnt;
    [SerializeField] private TextMeshProUGUI _SpiritShardCnt;

    private int _npcKillCount = 0;
    private int _spiritShardCount = 0;

    
    public void AddKill(int amount)
    {
        //Debug.Log("Adding Kill Count: " + amount);
        _npcKillCount += amount;
        _NPCKllCnt.text = _npcKillCount.ToString();
    }

    
    public void AddShard(int amount)
    {
        //Debug.Log("Adding Spirit Shard Count: " + amount);
        _spiritShardCount += amount;
        _SpiritShardCnt.text = _spiritShardCount.ToString();
    }

    
    public void ResetCounts()
    {
        _npcKillCount = 0;
        _spiritShardCount = 0;
        _NPCKllCnt.text = "0";
        _SpiritShardCnt.text = "0";
    }
}
