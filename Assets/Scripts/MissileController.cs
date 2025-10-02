using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissileController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private GameObject collider;

    void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.tag == "Player" || other.gameObject.tag == "Suelo")
        {
            collider.SetActive(true);
            Destroy(rb);
            animator.Play("Impact");
        }
    }

    void DestroyMissile()
    {
        Destroy(this.gameObject);
    }
}
