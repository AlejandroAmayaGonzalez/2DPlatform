using System;
using UnityEngine;

public class CoinPickUp : MonoBehaviour{

    [SerializeField] private int value = 100;

    [SerializeField] private AudioClip coinSound;

    bool isCollected = false;

    void OnTriggerEnter2D(Collider2D collision){
        if (!isCollected && collision.CompareTag("Player")){
            isCollected = true;
            GameManager.Instance.Score += value;
            GameManager.Instance.RefreshUI();

            AudioSource.PlayClipAtPoint(coinSound, transform.position);

            gameObject.SetActive(false);

            Invoke(nameof(DestroyCoin), 0.1f);
        }
    }

    private void DestroyCoin(){ Destroy(gameObject); }
}
