using System.Collections.Generic;
using ProjectOaza.Systems;
using UnityEngine;
using UnityEngine.AI;

namespace ProjectOaza.AI
{
    /// <summary>Finds places out of the player's view where a new enemy can appear.</summary>
    public static class OffscreenSpawn
    {
        private const int PlaceAttempts = 12;
        private const float SampleDistance = 3f;

        /// <summary>
        /// A point on the NavMesh at a random distance within <paramref name="distance"/> from the player,
        /// from which an enemy can walk to the player: never behind a wall or in the sea.
        /// </summary>
        public static bool TryFindPoint(Vector3 player, Vector2 distance, NavMeshPath path, out Vector3 point)
        {
            for (int i = 0; i < PlaceAttempts; i++)
            {
                Vector2 direction = Random.insideUnitCircle.normalized;
                float range = Random.Range(distance.x, distance.y);
                Vector3 candidate = player + new Vector3(direction.x, 0f, direction.y) * range;

                if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, SampleDistance, NavMesh.AllAreas)
                    && NavMesh.CalculatePath(hit.position, player, NavMesh.AllAreas, path)
                    && path.status == NavMeshPathStatus.PathComplete)
                {
                    point = hit.position;
                    return true;
                }
            }

            point = default;
            return false;
        }

        /// <summary>Every safehouse of the scene, found by its shop terminal.</summary>
        public static List<Transform> FindSafehouses()
        {
            List<Transform> safehouses = new List<Transform>();
            foreach (ShopTerminal shop in Object.FindObjectsByType<ShopTerminal>(FindObjectsSortMode.None))
            {
                safehouses.Add(shop.transform);
            }

            return safehouses;
        }

        public static bool IsNearAny(List<Transform> places, Vector3 position, float radius)
        {
            foreach (Transform place in places)
            {
                if ((place.position - position).sqrMagnitude < radius * radius)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>A boss fight is its own encounter: nobody wanders in to join it.</summary>
        public static bool IsBossFighting()
        {
            foreach (Enemy enemy in Enemy.Active)
            {
                if (enemy.Data.IsBoss && enemy.IsFighting)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Yaw-only rotation from <paramref name="from"/> towards <paramref name="to"/>.</summary>
        public static Quaternion Facing(Vector3 from, Vector3 to)
        {
            Vector3 direction = to - from;
            direction.y = 0f;
            return direction.sqrMagnitude > 0.001f ? Quaternion.LookRotation(direction) : Quaternion.identity;
        }
    }
}
