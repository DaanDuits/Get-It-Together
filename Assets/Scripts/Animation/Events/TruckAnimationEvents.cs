using UnityEngine;

namespace Ignite.Animation.Events
{
    public class TruckAnimationEvents : MonoBehaviour
    {
        [SerializeField] private AudioSource _ambienceSource;

        public void OnAmbienceEnd()
        {
            _ambienceSource.Pause();
        }
    }
}
