using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
public static class MapGenerator
{
    //returns a value of rigdedMultifractalNoise
    public static float RidgedMultifractalNoise(float noise, int octaves, float lacunarity, float gain, float offset, float frequency)
    {
        float total = 0f;
        float amplitude = 1f;
        float maxValue = 0f;  // Normalizes result to a range of [0, 1]
        float frequencyScale = frequency;

        // Loop through the octaves
        for (int i = 0; i < octaves; i++)
        {
            // Generate the simplex noise at
            noise = Math.Abs(noise);          // Take absolute value
            noise = offset - noise;           // Invert the noise (higher values become ridges)
            noise *= noise;                   // Square to sharpen the ridges

            // Add the ridged noise to the total
            total += noise * amplitude;

            // Update maximum possible value (for normalization later)
            maxValue += amplitude;

            // Update amplitude and frequency for the next octave
            amplitude *= gain;          // Reduce amplitude for higher octaves
            frequencyScale *= lacunarity; // Increase frequency for higher octaves
        }

        // Normalize to range [0, 1]
        return total / maxValue;
    }


    //
    // Summary:
    //     CalculateRadialGradient.
    //
    public static float CalculateRadialGradient(Vector2 point, Vector2 center, float radius, float thresholdMin, float thresholdMax)
    {
        // Calculate the distance between the point and the center
        float distance = point.DistanceTo(center);

        // Normalize the distance by dividing by the radius
        float gradient = 1 - (distance / radius);
        // Clamp the value to be between 0 and 1
        gradient = Mathf.Clamp(gradient, thresholdMin, thresholdMax);

        // Make cubic gradient which is smoother than linear
        float cubic = Mathf.Pow(gradient, 2);




        return cubic;
    }



    //Returns a value between 0 and 1 representing corelation between the prefab and the known map 
    public static float PrefabFit(TileType[,] prefab, int prefabBiome, TileTypeClass[,] mapSegment)
    {
        float percentOfCorrelation = 0.0f;
        float correlationFraction = 1f / prefab.Length;
        for (int x = 0; x < prefab.GetLength(0); x++)
        {
            for (int y = 0; y < prefab.GetLength(1); y++)
            {

                if ((prefab[x, y] == mapSegment[x, y].type || prefab[x, y] == TileType.Unknown) &&
                    (prefabBiome == -1 || prefabBiome == mapSegment[x, y].biome))
                {
                    percentOfCorrelation += correlationFraction;
                }
            }
        }

        return percentOfCorrelation;
    }

    public static TileType[,] CreateRoom(Vector2I startPos, int height,int width, TileType[,] _map)
    {
        for (int x = startPos.X; x < startPos.X + width; x++)
            for (int y = startPos.Y; y < startPos.Y + height; y++)
            { 
                _map[x, y] = 0;           
            }


        return _map;
    }

    
}