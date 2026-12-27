using UnityEngine;
using System.Collections;

public class PlayerAutoAttack : MonoBehaviour
{
    [SerializeField] private GameObject _playerAttackRange;

    private CapsuleCollider _playerAutoAttack;

    private bool _attackHappened;
    private bool _cannotAttack = false;

    private float _attackTime = 3.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _playerAutoAttack = _playerAttackRange.GetComponent<CapsuleCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        GameObject.FindGameObjectsWithTag("Zombie");

        if (_attackHappened == false)
        {
            AutoAttack();
        }
    }

    public void AutoAttack()
    {
        if (_cannotAttack == true)
        {
            StartCoroutine(PreparingNextAttack());
            _attackHappened = true;

            Invoke(nameof(EnableAttack), 0.2f);
        }
    }

    void EnableAttack()
    {
        _playerAttackRange.SetActive(true);
        _playerAutoAttack.enabled = true;

    }

    void DisableAttack()
    {
        _playerAttackRange.SetActive(false);
        _playerAutoAttack.enabled = false;
        _attackHappened = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        
    }

    IEnumerator PreparingNextAttack()
    {
        _cannotAttack = true;

        // what will cause the code to wait for specified time
        yield return new WaitForSeconds(_attackTime);

        _cannotAttack = false;
    }
}
