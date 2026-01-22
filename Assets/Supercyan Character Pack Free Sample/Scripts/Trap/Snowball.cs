using System;
using System.Collections;
using System.Collections.Generic;
using Supercyan.FreeSample;
using UnityEngine;
using UnityEngine.UIElements;

public class Snowball : MonoBehaviour
{
    public GameObject tilePrefab;
    public GameObject snowParticle;
    private bool hasCollided = false;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter(Collision collision)
    {
        GameObject collidingObject = collision.gameObject;
        if (collidingObject.layer == 3)
        {
            SimpleSampleCharacterControl script = collidingObject.GetComponent<SimpleSampleCharacterControl>();
            script.StartCoroutine(script.player.SlowEffect(0.5f, 3f));
            Vector3 position = transform.position;
            position += new Vector3(0, -0.21f, 0);
            SpawnParticles(position);
            Destroy(transform.gameObject);
        }
        else if (collidingObject.layer == 0 && !hasCollided)
        {
            Vector3 position = transform.position;
            position += new Vector3(0, -0.21f, 0);
            SpawnParticles(position);
            position.y = 0.01f;
            Instantiate(tilePrefab, position, Quaternion.identity);
            Destroy(transform.gameObject);
        }
        else
        {
            Vector3 position = transform.position;
            position += new Vector3(0, -0.21f, 0);
            SpawnParticles(position);
            Destroy(transform.gameObject);
        }
        hasCollided = true;
    }

    private void SpawnParticles(Vector3 position)
    {
        GameObject particles = Instantiate(snowParticle, position, Quaternion.identity);
        particles.transform.rotation = Quaternion.Euler(-90, 0, 0);
    }
}
