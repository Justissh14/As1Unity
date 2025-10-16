using UnityEngine;
using UnityEngine.InputSystem;

public class Lever : MonoBehaviour
{
    [SerializeField] private Transform blocksParent;
    [SerializeField] private Transform _lever;
    [SerializeField] private GameObject _pressEText;
    [SerializeField] private AudioClip _LeverFlip;


    private GameObject[] blocksToDestroy1;
    private bool isPlayerInRange = false;
    private bool isActivated = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        int count = blocksParent.childCount;
        blocksToDestroy1 = new GameObject[count];

        for (int i = 0; i < count; i++)
        {
            blocksToDestroy1[i] = blocksParent.GetChild(i).gameObject;
        }


        if (_pressEText != null)
            _pressEText.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
        if (isPlayerInRange && !isActivated && Keyboard.current.eKey.wasPressedThisFrame)
        {
            ActivateLever();
            AudioManager.Instance.PlaySFX(_LeverFlip, 1);
        }
    }

    private void ActivateLever()
    {
        isActivated = true;

        
        if (_lever != null)
            _lever.Rotate(0, 180f, 0);

        
        foreach (GameObject block in blocksToDestroy1)
        {
            if (block != null)
                Destroy(block);
        }


        if (_pressEText != null)
            _pressEText.SetActive(false);

        //Debug.Log("lever activated");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isActivated)
        {
            isPlayerInRange = true;

            if (_pressEText != null)
                _pressEText.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = false;

            if (_pressEText != null)
                _pressEText.SetActive(false);
        }
    }
}

