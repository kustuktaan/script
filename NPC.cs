using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPC : MonoBehaviour
{
    int health = 5; // Здоровье
    int level = 1; // Уровень
    float speed = 1.2f; // Скорость


    // Start is called before the first frame update
    void Start()
    {
        print(health);
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 newPosition;
        newPosition = transform.position;
        newPosition.z += speed * Time.deltaTime;
        transform.position = newPosition;
    }
}
