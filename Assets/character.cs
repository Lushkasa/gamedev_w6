using UnityEngine;

public class character : MonoBehaviour
{
    float comboAtk = 0f;
    float lastAtk = 0;
    Animator anim;
    float speed = 5f;

    void Start()
    {
        anim = this.GetComponent<Animator>();
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        if (h != 0 || v != 0)
        {
            Vector3 arahPutar = new Vector3(h, 0, v);
            arahPutar = Camera.main.transform.TransformDirection(arahPutar);

            arahPutar.y = 0;
            this.transform.rotation = Quaternion.LookRotation(arahPutar);

        }
        this.transform.position += Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up) * v * Time.deltaTime * speed;
        this.transform.position += Vector3.ProjectOnPlane(Camera.main.transform.right, Vector3.up) * h * Time.deltaTime * speed;

        if (v != 0f || h != 0f)
        {
            anim.SetBool("isWalk", true);
        }
        else
        {
            anim.SetBool("isWalk", false);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            anim.SetBool("isJump", true);
        }

        //serang
        if (Input.GetButtonDown("Fire1"))
        {
            lastAtk = Time.time;
            comboAtk++;
            comboAtk = Mathf.Clamp(comboAtk, 0, 3);
            this.GetComponent<Animator>().SetFloat("serang", comboAtk);
        }
        //reset serang
        if (Time.time - lastAtk >= 1f)
        {
            comboAtk = 0;
            Debug.Log("masuk " + comboAtk);
            this.GetComponent<Animator>().SetFloat("serang", comboAtk);
        }

    }
    public void false_isJump()
    {
        anim.SetBool("isJump", false);
    }    
}
