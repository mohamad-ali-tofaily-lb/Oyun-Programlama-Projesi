using UnityEngine;

public class NeuralNetwork
{
    // 4 Inputs: Distance, Health, Bias, Gadgets Left
    public int inputNodes = 4; 
    public int hiddenNodes = 6; // Increased hidden nodes slightly to handle the complexity
    public int outputNodes = 4; // 0: Shoot, 1: Move, 2: Dodge, 3: Heal

    public float[,] weightsInputHidden;
    public float[,] weightsHiddenOutput;
    public float learningRate = 0.1f;

    public void Initialize()
    {
        weightsInputHidden = new float[inputNodes, hiddenNodes];
        weightsHiddenOutput = new float[hiddenNodes, outputNodes];
        InitializeWeights();
    }

    public void InitializeWeights()
    {
        for (int i = 0; i < inputNodes; i++)
            for (int j = 0; j < hiddenNodes; j++)
                weightsInputHidden[i, j] = Random.Range(-1f, 1f);

        for (int i = 0; i < hiddenNodes; i++)
            for (int j = 0; j < outputNodes; j++)
                weightsHiddenOutput[i, j] = Random.Range(-1f, 1f);
    }

    public float[] ForwardPass(float[] inputs)
    {
        float[] hidden = new float[hiddenNodes];
        for (int j = 0; j < hiddenNodes; j++)
        {
            float sum = 0;
            for (int i = 0; i < inputNodes; i++)
                sum += inputs[i] * weightsInputHidden[i, j];
            hidden[j] = (float)System.Math.Tanh(sum);
        }

        float[] outputs = new float[outputNodes];
        for (int k = 0; k < outputNodes; k++)
        {
            float sum = 0;
            for (int j = 0; j < hiddenNodes; j++)
                sum += hidden[j] * weightsHiddenOutput[j, k];
            outputs[k] = (float)System.Math.Tanh(sum);
        }
        return outputs;
    }

        public void Learn(float[] inputs, int chosenAction, float reward)
    {
        float[] hidden = new float[hiddenNodes];
        for (int j = 0; j < hiddenNodes; j++)
        {
            float sum = 0;
            for (int i = 0; i < inputNodes; i++)
                sum += inputs[i] * weightsInputHidden[i, j];
            hidden[j] = (float)System.Math.Tanh(sum);
        }

        for (int j = 0; j < hiddenNodes; j++)
        {
            // FIXED: Removed inputs[0] so distance doesn't explode the weights
            float update = learningRate * reward * hidden[j]; 
            weightsHiddenOutput[j, chosenAction] += update;
            weightsHiddenOutput[j, chosenAction] = Mathf.Clamp(weightsHiddenOutput[j, chosenAction], -5f, 5f);
        }
    }
    
    public float[] FlattenWeights() 
    { 
        float[] flat = new float[(inputNodes * hiddenNodes) + (hiddenNodes * outputNodes)];
        int index = 0;
        for (int i = 0; i < inputNodes; i++)
            for (int j = 0; j < hiddenNodes; j++)
                flat[index++] = weightsInputHidden[i, j];

        for (int i = 0; i < hiddenNodes; i++)
            for (int j = 0; j < outputNodes; j++)
                flat[index++] = weightsHiddenOutput[i, j];

        return flat;
    }
    
    public void LoadWeights(float[] flat) 
    { 
        int index = 0;
        for (int i = 0; i < inputNodes; i++)
            for (int j = 0; j < hiddenNodes; j++)
                weightsInputHidden[i, j] = flat[index++];

        for (int i = 0; i < hiddenNodes; i++)
            for (int j = 0; j < outputNodes; j++)
                weightsHiddenOutput[i, j] = flat[index++];
    }
}