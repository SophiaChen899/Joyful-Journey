using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Run : MonoBehaviour
{
    public float speed;
    private float xInput;
    private float yInput;

    private Rigidbody2D tuigidbody;
    private Animator anim;
    public float flySpeed;
    public float fallSpeed;

    // Start is called before the first frame update
    void Start()
    {
        tuigidbody = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        xInput = Input.GetAxisRaw("Horizontal");
        if(xInput != 0)
        transform.localScale = new Vector3(-xInput * 0.282f, 0.2978f, 1);

        yInput = Input.GetKey(KeyCode.F) ? 1 : (Input.GetKey(KeyCode.G) ? -1 : 0);
    }

    void FixedUpdate()
    {
        if (Mathf.Abs(tuigidbody.velocity.x) < speed || Mathf.Sign(tuigidbody.velocity.x) != Mathf.Sign(xInput))
        {
            tuigidbody.AddForce(Vector2.right * xInput * speed);
        }

        if (yInput > 0)
        {
            anim.SetBool("IsFlying", true);
            tuigidbody.gravityScale = 0;
            tuigidbody.AddForce(Vector2.up * flySpeed);
        }
        else if (yInput < 0) {
            anim.SetBool("IsFlying", false);
            tuigidbody.gravityScale = 1;
            StartCoroutine(StartFall());
        }
        else
        {
            tuigidbody.velocity = new Vector2(tuigidbody.velocity.x, tuigidbody.velocity.y * tuigidbody.gravityScale);
        }

    } 

    IEnumerator StartFall()
    {
        float gScale = 0;
        while(gScale < fallSpeed)
        {
            tuigidbody.AddForce(Vector3.down * gScale);
            yield return new WaitForEndOfFrame();
            gScale += fallSpeed * Time.deltaTime;
        }
    }
}


