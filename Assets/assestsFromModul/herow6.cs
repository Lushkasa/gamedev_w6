using UnityEngine;

public class herow6 : MonoBehaviour
{

    Animator anim;
    void Start()
    {
     anim = this.GetComponent<Animator>();   
    }

    // Update is called once per frame
    void Update()
    {
        float v = Input.GetAxis("Vertical");
        if (v != 0f)
        {
            anim.SetBool("isWalk",true);
        }
        else
        {
            anim.SetBool("isWalk", false);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            anim.SetBool("isJump", true);
        }

       
    }

    public void false_isJump()
    {
        anim.SetBool("isJump", false);
    }
}
