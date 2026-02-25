using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Player/PlayerStats")]
public class PlayerStats : ScriptableObject
{
    public float speed = 5f;
    public float jumpForce = 5f;
    public float rotationSpeed = 10f;   
}
