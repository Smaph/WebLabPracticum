using UnityEngine;

namespace Assets.LaboratoryBase.Base.Laboratory.Core.Actions.Extensions
{
    public static class ParticleExtensions
    {
        public static void StartParticle(this ParticleSystem particleSystem)
        {
            if (!particleSystem.isPlaying)
            {
                particleSystem.Play();
            }
        } 
    }
}
