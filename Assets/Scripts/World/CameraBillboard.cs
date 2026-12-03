using UnityEngine;

namespace ALaDoom.World
{
    public sealed class CameraBillboard : MonoBehaviour
    {
        [SerializeField] private Transform _target;

        private void LateUpdate()
        {
            Transform target = _target;
            if (target == null)
            {
                Camera camera = Camera.main;
                if (camera == null)
                    return;
                target = camera.transform;
            }

            Vector3 toTarget = target.position - transform.position;
            toTarget.y = 0f;
            if (toTarget.sqrMagnitude < 0.0001f)
                return;

            transform.rotation = Quaternion.LookRotation(toTarget);
        }
    }
}
