using UnityEngine;
using System.IO;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    private NeuralNetwork brain;
    private EnemyController controller;
    private EnemyHealth health;

    [Header("AI Settings")]
    public float decisionInterval = 1.5f; 
    [Range(0f, 1f)]
    public float explorationRate = 0.15f; // 15% chance to try a random action

    private float nextDecisionTime;
    private int lastAction = -1;

    void Start()
    {
        controller = GetComponent<EnemyController>();
        health = GetComponent<EnemyHealth>();
        
        brain = new NeuralNetwork();
        brain.Initialize(); 

        if (PlayerPrefs.GetInt("UsePreTrainedAI", 0) == 1)
        {
            LoadBrain(); 
        }
        else
        {
            Debug.Log("<color=yellow>AI Starting Untrained (Random)</color>");
        }

        nextDecisionTime = Time.time + decisionInterval;
    }

    void Update()
    {
        if (player == null) return;

        if (Input.GetKeyDown(KeyCode.K)) SaveBrain();

        if (Time.time >= nextDecisionTime)
        {
            MakeDecision();
            nextDecisionTime = Time.time + decisionInterval;
        }
    }

    void MakeDecision()
    {
        float distance = Vector3.Distance(transform.position, player.position) / 50f; 
        float myHealth = health.currentHealth / 100f;
        float gadgetsLeft = (float)health.currentHealingGadgets / (float)health.maxHealingGadgets; // Normalized 0 to 1
        
        // 4 INPUTS NOW
        float[] inputs = new float[] { distance, myHealth, 1f, gadgetsLeft }; 

        float[] outputs = brain.ForwardPass(inputs);
        int bestAction = 0;

        // EXPLORATION MECHANISM
        if (Random.value < explorationRate)
        {
            bestAction = Random.Range(0, 4);
            Debug.Log("<color=orange>AI Exploring: Random Action " + bestAction + "</color>");
        }
        else
        {
            float highestScore = outputs[0];
            for (int i = 1; i < outputs.Length; i++)
            {
                if (outputs[i] > highestScore)
                {
                    highestScore = outputs[i];
                    bestAction = i;
                }
            }
        }

        lastAction = bestAction;

        switch (bestAction)
        {
            case 0: controller.Shoot(); break;
            case 1: controller.MoveToPlayer(); break;
            case 2: controller.Dodge(); break;
            case 3: controller.Heal(); break;
        }

        brain.Learn(inputs, lastAction, -0.1f); 
    }

    public void ReceiveReward(float reward)
    {
        if (lastAction != -1)
        {
            float distance = Vector3.Distance(transform.position, player.position) / 50f;
            float myHealth = health.currentHealth / 100f;
            float gadgetsLeft = (float)health.currentHealingGadgets / (float)health.maxHealingGadgets;
            
            float[] inputs = new float[] { distance, myHealth, 1f, gadgetsLeft };
            brain.Learn(inputs, lastAction, reward);
        }
    }

    void SaveBrain()
    {
        float[] flatWeights = brain.FlattenWeights();
        string json = JsonUtility.ToJson(new FloatArrayWrapper(flatWeights));
        
        // Saves to a safe, writable folder on the player's PC (not inside the game files)
        string path = Application.persistentDataPath + "/AIBrain_Local.json";
        File.WriteAllText(path, json);
        Debug.Log("<color=green>AI Brain Saved to " + path + "</color>");
    }
    
    void LoadBrain()
    {
        // LOAD FROM RESOURCES FOLDER (Read-only, bundled with the game)
        TextAsset jsonFile = Resources.Load<TextAsset>("AIBrain");
        
        if (jsonFile != null)
        {
            FloatArrayWrapper wrapper = JsonUtility.FromJson<FloatArrayWrapper>(jsonFile.text);
            brain.LoadWeights(wrapper.values);
            Debug.Log("<color=green>AI Starting Pre-Trained from Resources</color>");
        }
        else
        {
            Debug.Log("<color=yellow>No AIBrain found in Resources. Starting Untrained.</color>");
        }
    }

    [System.Serializable]
    private class FloatArrayWrapper { public float[] values; public FloatArrayWrapper(float[] v) { values = v; } }
}