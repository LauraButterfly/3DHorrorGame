using UnityEngine;
//melissa code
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
        RoomZone? found = GetRoomAt(transform.position);
        if (found != CurrentRoom)   {
            CurrentRoom = found;
            //Debug.Log("Player room: " + (found.HasValue ? found.Value.ToString() : "none"));
        }
    }

    public RoomZone? GetRoomAt(Vector3 pos)
    {
        RoomZone? best = null;
        float bestDist = float.MaxValue;

        foreach (Zone z in zones){
            Vector3 c = z.area.position;
            Vector3 s = z.area.lossyScale;

            if (Mathf.Abs(pos.x - c.x) <= s.x / 2f && Mathf.Abs(pos.z - c.z) <= s.z / 2f)
                return z.room;
        }
        return null;
    }

    public float DistanceToRoom(RoomZone room, Vector3 pos){
        float best = float.MaxValue;

        foreach (Zone z in zones){
            if (z.room != room || z.area == null) continue;

            Vector3 c = z.area.position;
            Vector3 s = z.area.lossyScale;

            float dx = Mathf.Max(Mathf.Abs(pos.x - c.x) - s.x / 2f, 0f);
            float dz = Mathf.Max(Mathf.Abs(pos.z - c.z) - s.z / 2f, 0f);
            float d = Mathf.Sqrt(dx * dx + dz * dz);

            if (d < best) best = d;
        }  
        return best;
    }
}
