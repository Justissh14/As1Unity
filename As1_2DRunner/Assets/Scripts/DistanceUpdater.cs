using UnityEngine;
using TMPro;

public class DistanceUpdater : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform _player;
    [SerializeField] private Transform _shardParent; 
    [SerializeField] private TMP_Text _distanceText; 

    private Transform[] shards;
    private int _currentIndex = 0;

    private void Start()
    {
        int childCount = _shardParent.childCount;
        shards = new Transform[childCount];

        for (int i = 0; i < childCount; i++)
        {
            shards[i] = _shardParent.GetChild(i);
        }

        System.Array.Sort(shards, (a, b) => a.name.CompareTo(b.name));
    }

    void Update()
    {
        UpdateDistanceDisplay();
    }

    private void UpdateDistanceDisplay()
    {
        if (_currentIndex >= shards.Length)
        {
            _distanceText.text = "0";
            return;
        }

        Transform targetShard = shards[_currentIndex];

        if (targetShard == null || !targetShard.gameObject.activeSelf)
        {
            _currentIndex++;
            return;
        }

       
        int distance = Mathf.RoundToInt(Vector3.Distance(_player.position, targetShard.position));

        
        _distanceText.text = distance.ToString();
    }

    
    public void CollectCurrentShard()
    {
        if (_currentIndex >= shards.Length) return;

        Transform shard = shards[_currentIndex];

        
        Destroy(shard.gameObject);

        
        FindAnyObjectByType<CounterUIManager>().AddShard(1);


        _currentIndex++;
    }
}
