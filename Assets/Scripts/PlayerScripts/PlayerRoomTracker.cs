using UnityEngine;

public class PlayerRoomTracker : MonoBehaviour
{
    [System.Serializable]
    public struct Zone{
        public RoomZone room;
        public Transform area;
    }

    [SerializeField] private Zone[] zones;

    public RoomZone? CurrentRoom { get; private set; }

    private void Update(){
        CurrentRoom = FindRoom(transform.position);
    }

    private RoomZone? FindRoom(Vector3 pos)
    {
        foreach (Zone z in zones){
            Vector3 c = z.area.position;
            Vector3 s = z.area.localScale;

            if (Mathf.Abs(pos.x - c.x) <= s.x / 2f && Mathf.Abs(pos.z - c.z) <= s.z / 2f)
                return z.room;
        }
        return null;
    }
}
