using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScrollOto : MonoBehaviour
{
    public float speed = 0.5f;
    public Renderer rend;

    void Update()
    {
        float offsetX = Mathf.Repeat(Time.time * speed, 1f);
        Vector2 offset = new Vector2(offsetX, 0);
        rend.material.mainTextureOffset = offset;
    }
}
