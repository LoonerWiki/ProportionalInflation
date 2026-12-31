// Compile-only game API. Never install this assembly.
using UnityEngine;
[assembly: System.Runtime.CompilerServices.ReferenceAssembly]

public class BalloonBodyPhysics : MonoBehaviour
{
    public bool IsEnchanted { get; }
    public BalloonDefinition Definition { get; }
    public void Pump(float strokeFraction, bool helium) => throw new System.NotSupportedException();
}
public class BalloonDefinition : ScriptableObject
{
    public float maximumVolume;
}
