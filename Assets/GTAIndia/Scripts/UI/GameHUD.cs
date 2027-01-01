using UnityEngine;
using GTAIndia.Gameplay;
using GTAIndia.World;
using GTAIndia.Core;
using GTAIndia.Vehicles;

namespace GTAIndia.UI
{
    /// <summary>
    /// Lightweight prototype HUD and schematic district map. Coordinates are for the generated greybox only.
    /// </summary>
    public class GameHUD : MonoBehaviour
    {
        [SerializeField] private bool showMap = true;
        [SerializeField] private bool expandedMap;
        private Wallet wallet;
        private MissionManager missions;
        private PlayerHealth health;
        private WantedSystem wanted;
        private Inventory inventory;
        private JobManager jobs;
        private TimeOfDayController timeOfDay;
        private WeatherController weather;

        private void Awake()
        {
            wallet = GetComponent<Wallet>();
            missions = GetComponent<MissionManager>();
            health = GetComponent<PlayerHealth>();
            wanted = GetComponent<WantedSystem>();
            inventory = GetComponent<Inventory>();
            jobs = GetComponent<JobManager>();
            timeOfDay = FindFirstObjectByType<TimeOfDayController>();
            weather = FindFirstObjectByType<WeatherController>();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.M)) showMap = !showMap;
            if (Input.GetKeyDown(KeyCode.N) && showMap) expandedMap = !expandedMap;
        }

        private void OnGUI()
        {
            DrawStatus();
            if (showMap) DrawMap();
        }

        private void DrawStatus()
        {
            float width = Mathf.Min(340f, Screen.width - 32f);
            GUI.Box(new Rect(16f, 16f, width, 190f), "GTA-INDIA  |  SRINAGAR");
            int cash = wallet != null ? wallet.Cash : 0;
            int hp = health != null ? Mathf.CeilToInt(health.Health) : 100;
            int stars = wanted != null ? wanted.WantedLevel : 0;
            string time = timeOfDay != null ? timeOfDay.ClockText : "Day";
            string climate = weather != null && weather.IsRaining ? "Rain" : "Clear";
            GUI.Label(new Rect(30f, 42f, width - 28f, 22f), "CASH  ₹" + cash + "     HEALTH  " + hp + "%");
            GUI.Label(new Rect(30f, 64f, width - 28f, 22f), "TIME  " + time + "     WEATHER  " + climate);
            GUI.Label(new Rect(30f, 86f, width - 28f, 22f), "WANTED  " + (stars > 0 ? new string('★', stars) : "None") + "     MAP  M");
            bool driving = GameSession.Instance != null && GameSession.Instance.IsInVehicle;
            float speed = driving && GameSession.Instance.CurrentVehicleController != null ? GameSession.Instance.CurrentVehicleController.SpeedKph : 0f;
            GUI.Label(new Rect(30f, 108f, width - 28f, 22f), driving ? "DRIVING  " + Mathf.RoundToInt(speed) + " km/h" : "ON FOOT");
            if (driving && GameSession.Instance.CurrentVehicleController != null)
            {
                VehicleDamage damage = GameSession.Instance.CurrentVehicleController.GetComponent<VehicleDamage>();
                if (damage != null)
                    GUI.Label(new Rect(30f, 130f, width - 28f, 20f), "VEHICLE CONDITION  " + Mathf.RoundToInt(damage.Condition * 100f) + "%");
            }
            if (jobs != null)
            {
                GUI.Label(new Rect(30f, 152f, width - 28f, 20f), "REPUTATION  " + jobs.PlayerReputation);
                JobDefinition activeJob = jobs.GetJob(jobs.ActiveJobId);
                GUI.Label(new Rect(30f, 174f, width - 28f, 20f),
                    activeJob != null ? "CONTRACT  " + activeJob.title + "  |  " +
                    Mathf.CeilToInt(jobs.GetRemainingSeconds(activeJob.id) / 60f) + "m left" : "CONTRACT  None");
            }
            if (missions != null && missions.ActiveMission != null)
            {
                GUI.Box(new Rect(16f, 212f, width, 84f), "CURRENT OBJECTIVE");
                GUI.Label(new Rect(30f, 237f, width - 28f, 22f), missions.ActiveMission.title);
                GUI.Label(new Rect(30f, 259f, width - 28f, 30f), missions.ActiveMission.objective);
            }
            if (inventory != null && inventory.Entries.Count > 0)
            {
                string item = inventory.Entries[0].itemId + " x" + inventory.Entries[0].quantity;
                GUI.Label(new Rect(18f, Screen.height - 34f, 300f, 24f), "INVENTORY  " + item);
            }
        }

        private void DrawMap()
        {
            float size = expandedMap ? Mathf.Min(Screen.height - 40f, Screen.width - 40f) : 190f;
            float x = expandedMap ? (Screen.width - size) * 0.5f : Screen.width - size - 18f;
            float y = expandedMap ? (Screen.height - size) * 0.5f : 18f;
            Rect panel = new Rect(x, y, size, size);
            GUI.Box(panel, expandedMap ? "SRINAGAR DISTRICT MAP  |  N" : "DISTRICT MAP  |  N");
            Rect map = new Rect(panel.x + 10f, panel.y + 24f, panel.width - 20f, panel.height - 36f);
            GUI.Box(map, "");

            GUI.color = new Color(0.25f, 0.55f, 0.65f, 0.8f);
            GUI.Box(ToMapRect(map, -180f, 44f, 360f, 76f), "");
            GUI.color = new Color(0.72f, 0.68f, 0.56f, 0.9f);
            GUI.Box(ToMapRect(map, -180f, 35f, 360f, 7f), "");
            GUI.color = new Color(0.25f, 0.25f, 0.27f, 0.95f);
            GUI.Box(ToMapRect(map, -180f, 20f, 360f, 13f), "");
            GUI.Box(ToMapRect(map, -180f, -13f, 360f, 10f), "");
            GUI.Box(ToMapRect(map, -180f, -75f, 360f, 10f), "");
            GUI.Box(ToMapRect(map, -180f, -116f, 360f, 9f), "");
            GUI.color = new Color(0.24f, 0.24f, 0.26f, 0.9f);
            GUI.Box(ToMapRect(map, -149.5f, -148f, 9f, 36f), "");
            GUI.Box(ToMapRect(map, 140.5f, -148f, 9f, 176f), "");
            GUI.Box(ToMapRect(map, 75.5f, -148f, 9f, 36f), "");
            GUI.Box(ToMapRect(map, -99.5f, -115f, 9f, 50f), "");
            GUI.Box(ToMapRect(map, 30.5f, -115f, 9f, 50f), "");

            DrawMarker(map, new Vector3(-48f, 0f, -18f), "M", Color.yellow);
            DrawMarker(map, new Vector3(-125f, 0f, -94f), "B", new Color(1f, 0.65f, 0.2f));
            DrawMarker(map, new Vector3(110f, 0f, -137f), "G", new Color(0.35f, 1f, 0.55f));
            DrawMarker(map, new Vector3(145f, 0f, -34f), "R", Color.cyan);
            DrawMarker(map, new Vector3(153f, 0f, -92f), "V", new Color(0.7f, 0.85f, 1f));
            DrawMarker(map, new Vector3(-160f, 0f, -130f), "X", Color.red);
            bool deliveryActive = missions != null && missions.ActiveMission != null && missions.ActiveMission.id == "market_delivery";
            bool hasParcel = inventory != null && inventory.Count("MarketParcel") > 0;
            if (deliveryActive && !hasParcel)
                DrawMarker(map, new Vector3(-39f, 0f, -17f), "C", Color.cyan);
            if (deliveryActive && hasParcel)
                DrawMarker(map, new Vector3(70f, 0f, -90f), "D", Color.green);
            bool phoneMissionActive = missions != null && missions.ActiveMission != null && missions.ActiveMission.id == "lost_phone_return";
            bool hasPhone = inventory != null && inventory.Count("LostPhone") > 0;
            if (phoneMissionActive && !hasPhone) DrawMarker(map, new Vector3(-136f, 0f, -94f), "P", Color.cyan);
            if (phoneMissionActive && hasPhone) DrawMarker(map, new Vector3(132f, 0f, -104f), "R", Color.green);
            DrawMarker(map, transform.position, "P", Color.white);
            GUI.color = Color.white;
            if (expandedMap)
                GUI.Label(new Rect(panel.x + 14f, panel.yMax - 22f, panel.width - 20f, 18f), "P You   M Market   B Bazaar   G Garden   R Riverfront   V Workshop   X Restricted   C Collect   D Delivery   |   N close");
            else
                GUI.Label(new Rect(panel.x + 12f, panel.yMax - 20f, panel.width - 16f, 18f), "N expand");
            GUI.color = Color.white;
        }

        private static Rect ToMapRect(Rect map, float worldX, float worldZ, float worldWidth, float worldDepth)
        {
            const float minX = -180f, maxX = 180f, minZ = -150f, maxZ = 120f;
            float px = map.x + (worldX - minX) / (maxX - minX) * map.width;
            float py = map.y + (maxZ - worldZ - worldDepth) / (maxZ - minZ) * map.height;
            return new Rect(px, py, worldWidth / (maxX - minX) * map.width, worldDepth / (maxZ - minZ) * map.height);
        }

        private static void DrawMarker(Rect map, Vector3 worldPosition, string label, Color color)
        {
            const float minX = -180f, maxX = 180f, minZ = -150f, maxZ = 120f;
            float px = map.x + (worldPosition.x - minX) / (maxX - minX) * map.width;
            float py = map.y + (maxZ - worldPosition.z) / (maxZ - minZ) * map.height;
            GUI.color = color;
            GUI.Box(new Rect(px - 5f, py - 5f, 10f, 10f), label);
        }
    }
}