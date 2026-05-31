using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Jamp : MonoBehaviour
{
    Rigidbody rb;               //Rigidbody型の変数
    public float jumpPower;     //ジャンプ力　アクセス修飾子をpublicに指定
    int jumpCount = 0;
    // Start is called before the first frame update
    void Start()
    {
        rb= GetComponent<Rigidbody>();  //Rigidbodyを取得、変数に代入
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && jumpCount <= 1) 
        {
            rb.AddForce(Vector3.up * jumpPower);
            jumpCount++;
        }
    }
    void OnCollisionEnter(Collision collision)
    {
    //当たった相手の名前が「Plane」なら
        if (collision.gameObject.name == "Ground")
        {
            jumpCount = 0;
        }
    }
}
