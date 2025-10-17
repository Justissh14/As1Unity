using UnityEngine;
using TMPro;

public class DistanceUpdater : MonoBehaviour
{
    [SerializeField] private Transform _player;       
    [SerializeField] private Transform _targetObject; 
    [SerializeField] private TMP_Text _numberText;    

    private int _distance; 

    void Update()
    {
        if (_player != null && _targetObject != null && _numberText != null)
        {
            
            _distance = Mathf.RoundToInt(Vector3.Distance(_player.position, _targetObject.position));

            
            _numberText.text = _distance.ToString();
        }
    }
}
