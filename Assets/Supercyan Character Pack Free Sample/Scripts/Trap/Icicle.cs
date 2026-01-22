using System.Collections;
using System.Collections.Generic;
using Supercyan.FreeSample;
using UnityEngine;
using UnityEngine.UIElements;

public class Icicle : MonoBehaviour
{
    public GameObject tilePrefab;
    public GameObject iceParticle;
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
        if (hasCollided) return;
        GameObject collidingObject = collision.gameObject;
        if (collidingObject.layer == 3 )
        {
            SimpleSampleCharacterControl script = collidingObject.GetComponent<SimpleSampleCharacterControl>();
            script.StartCoroutine(script.player.Freeze(5f));
            Vector3 position = transform.position;
            position += new Vector3(0,-0.21f,0);
            spawnParticles(position);
            Destroy(transform.gameObject);
        }
        else if(collidingObject.layer == 0)
        {
            Vector3 position = transform.position;
            position += new Vector3(0, -0.21f, 0);
            spawnParticles(position);
            position.y = 0.01f;
            Instantiate(tilePrefab, position, Quaternion.identity);

            Destroy(transform.gameObject);
        }
        else
        {
            Vector3 position = transform.position;
            position += new Vector3(0, -0.21f, 0);
            spawnParticles(position);
            Destroy(transform.gameObject);
        }
        hasCollided = true;
    }

    private void spawnParticles(Vector3 position)
    {
        GameObject particles = Instantiate(iceParticle, position, Quaternion.identity);
        particles.transform.rotation = Quaternion.Euler(-90, 0, 0);
    }
}
