using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public int moveSpeed = 5;
    public int rotationSpeed = 10;

    Rigidbody rb;
    Animator animator;

    Vector3 moveDirection;
    bool isWKey;
    bool isAKey;
    bool isSKey;
    bool isDKey;

    private void Awake()
    {
        EventEnterMgr.Instance().AddListener<E_InputName>("¼üÅÌÄ³¼ü³¤°´", ContinueInput);
        EventEnterMgr.Instance().AddListener<E_InputName>("¼üÅÌÄ³¼üËÉ¿ª", InputUp);
        
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {

    }

    public void ContinueInput(E_InputName inputName)
    {
        switch (inputName)
        {
            case E_InputName.W:
                isWKey = true;
                Move();
                break;
            case E_InputName.A:
                isAKey = true;
                Move();
                break;
            case E_InputName.S:
                isSKey = true;
                Move();
                break;
            case E_InputName.D:
                isDKey = true;
                Move();
                break;
        }  
    }
    public void InputUp(E_InputName inputName)
    {
        switch (inputName)
        {
            case E_InputName.W:
                isWKey = false;
                animator.SetBool("Move", false);
                break;
            case E_InputName.S:
                isSKey = false;
                animator.SetBool("Move", false);
                break;
            case E_InputName.A:
                isAKey = false;
                animator.SetBool("Move", false);
                break;
            case E_InputName.D:
                isDKey = false;
                animator.SetBool("Move", false);
                break;
        }
    }

    /// <summary>
    /// ÒÆ¶¯
    /// </summary>
    /// <param name="direction">·½Ïò</param>
    public void Move()
    {
        if (isWKey && isAKey)
            moveDirection = new Vector3(-0.5f, 0, 0.5f);
        else if (isWKey && isDKey)
            moveDirection = new Vector3(0.5f, 0, 0.5f);
        else if (isSKey && isAKey)
            moveDirection = new Vector3(-0.5f, 0, -0.5f);
        else if (isSKey && isDKey)
            moveDirection = new Vector3(0.5f, 0, -0.5f);
        else if (isWKey)
            moveDirection = Vector3.forward;
        else if (isAKey)
            moveDirection = Vector3.left;
        else if (isSKey)
            moveDirection = Vector3.back;
        else if(isDKey)
            moveDirection = Vector3.right;

        rb.MovePosition(this.transform.position + moveDirection * moveSpeed * Time.deltaTime);
        this.transform.rotation = Quaternion.Slerp(this.transform.rotation, Quaternion.LookRotation(moveDirection), rotationSpeed * Time.deltaTime);
        //this.transform.Translate(moveDirection * moveSpeed * Time.deltaTime,Space.World);
        animator.SetBool("Move", true);
    }


    private void OnDestroy()
    {
        EventEnterMgr.Instance().RemoveListener<E_InputName>("¼üÅÌÄ³¼ü³¤°´", ContinueInput);
        EventEnterMgr.Instance().RemoveListener<E_InputName>("¼üÅÌÄ³¼üËÉ¿ª", InputUp);
    }
}
