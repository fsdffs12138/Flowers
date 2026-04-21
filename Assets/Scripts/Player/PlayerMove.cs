using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        move();
        //PLayDirector();
    }

    private void move()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        Vector3 movement = new Vector3(horizontalInput, 0f, 0f) * moveSpeed * Time.deltaTime;
        transform.Translate(movement);
        if (horizontalInput != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(horizontalInput), 1f, 1f);
            animator.SetBool("Walk", true);
        }
        else
            animator.SetBool("Walk", false);
    }

    private void PLayDirector()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            LineDirector.Instance.PlayDirectorByName("Doctor_ahead");
        }
    }
}
