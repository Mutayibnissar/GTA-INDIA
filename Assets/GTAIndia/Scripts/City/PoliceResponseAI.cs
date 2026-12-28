using UnityEngine;
using GTAIndia.Gameplay;

namespace GTAIndia.City
{
    public class PoliceResponseAI : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private float patrolSpeed = 4f;
        [SerializeField] private float pursuitSpeed = 8f;
        [SerializeField] private float turnSpeed = 3f;
        private WantedSystem wanted;

        public void Configure(Transform target)
        {
            player = target;
            if (target != null) wanted = target.GetComponent<WantedSystem>();
        }

        private void Update()
        {
            if (player == null || wanted == null) return;
            float speed = wanted.WantedLevel > 0 ? pursuitSpeed : patrolSpeed;
            if (wanted.WantedLevel <= 0) return; // parked patrol placeholder until a route is assigned
            Vector3 direction = player.position - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.01f) return;
            Quaternion look = Quaternion.LookRotation(direction.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
            transform.position += transform.forward * speed * Time.deltaTime;
        }
    }
}
