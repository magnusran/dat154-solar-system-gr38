using System;
using System.Drawing;
using System.Numerics;

namespace SpaceSim
{
    public class SpaceObject(String name, SpaceObject orbits, uint orbitRadius, float orbitPeriod)
    {
        public String Name { get; protected set; } = name;
        public SpaceObject Orbits { get; set; } = orbits;

        /// <summary>
        /// Distance in 1000-km
        /// </summary>
        public uint OrbitRadius { get; set; } = orbitRadius;
        /// <summary>
        /// Days
        /// </summary>
        public float OrbitPeriod { get; set; } = orbitPeriod;
        public float RotationPeriod { get; set; }
        public Color Color { get; set; }
        public Vector2 CalculatePosition(float time)
        {
            // 360deg = 2*PI radians
            float angle = (MathF.PI * 2f) * time;

            float orbit = OrbitRadius;

            return new Vector2(
                orbit * MathF.Cos(angle),
                orbit * MathF.Sin(angle)
            );
        }
    }
}
