


using System.Collections.Generic;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;
public class AgentController : Agent
{

    //Pellet Variables
    [SerializeField] private Transform target;
    public int pelletCount;
    public GameObject food;
    [SerializeField] private List<GameObject> spawnedPelletsList = new List<GameObject>();

    // Agent Variables
    [SerializeField] private float moveSpeed = 4f;

    private Rigidbody rb;

    // Environment variables
    [SerializeField] private Transform environmentLocation;  //mert nem akarunk több pédány esetén kettõ közt spwawnolni
    Material envMaterial;
    public GameObject env;

    public override void Initialize()
    {
        rb = GetComponent<Rigidbody>();
        envMaterial = env.GetComponent<Renderer>().material; // elkapja a kedetnél a Material értékét
    }
    public override void OnEpisodeBegin()
    {
        // Agent
        transform.localPosition = new Vector3(Random.Range(-4f, 4f), 0.3f, Random.Range(-4f, 4f));

        //Pellet
        CreatePellet();
        // target.localPosition = new Vector3(Random.Range(-4f, 4f), 0.3f, Random.Range(-4f, 4f));

    }

    private void CreatePellet()
    {
        if (spawnedPelletsList.Count != 0)
        {
            RemovePellet(spawnedPelletsList);
        }
        for (int i = 0; i<pelletCount; i++)
        {
            GameObject newPellet = Instantiate(food); //Spawning pellet
            newPellet.transform.parent = environmentLocation;  // Make Pellet child of the environment
            Vector3 pelletLocation = new Vector3(Random.Range(-4f, 4f), 0.3f, Random.Range(-4f, 4f)); //Give random Spawn Loacation
            newPellet.transform.localPosition = pelletLocation;  // Új helyre spawnolás
            spawnedPelletsList.Add(newPellet);  // Listához adás
        }
    }

    private void RemovePellet(List<GameObject> toBeDeltedGameObectList)
    {
        foreach (GameObject i in toBeDeltedGameObectList)
        {
            Destroy(i.gameObject);
        }
        toBeDeltedGameObectList.Clear();
    }
    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(transform.localPosition);
        //sensor.AddObservation(target.localPosition);

    }
    public override void OnActionReceived(ActionBuffers actions)

    {
        /*
        float moveX = actions.ContinuousActions[0];
        float moveZ = actions.ContinuousActions[1];

        Vector3 velocity = new Vector3(moveX, 0f, moveZ);
        velocity = velocity.normalized * Time.deltaTime * moveSpeed;
        transform.localPosition += velocity;
        */

        float moveRotate = actions.ContinuousActions[0];
        float moveForward = actions.ContinuousActions[1];

        rb.MovePosition(transform.position + transform.forward * moveForward * moveSpeed * Time.deltaTime);
        transform.Rotate(0f, moveRotate * moveSpeed, 0f, Space.Self);

    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        ActionSegment<float> continousActions = actionsOut.ContinuousActions;
        continousActions[0] = Input.GetAxisRaw("Horizontal");
        continousActions[1] = Input.GetAxisRaw("Vertical");
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Pellet")
        {

            // Remove from List
            spawnedPelletsList.Remove(other.gameObject);
            Destroy(other.gameObject);
            AddReward(10f);
            if (spawnedPelletsList.Count ==0)
            {
                RemovePellet(spawnedPelletsList);
                AddReward(5f);
                EndEpisode();
            }
 
        }
        if (other.gameObject.tag == "Wall")
        {
            envMaterial.color = Color.red;
            RemovePellet(spawnedPelletsList);
            AddReward(-15f);
            EndEpisode();
        }
    }
}
