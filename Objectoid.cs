using System;
using System.Collections.Generic;
using System.Drawing;
using OpenTK;
using OpenTK.Graphics.OpenGL;

namespace BojogaA_tema04
{
    /// <summary>
    /// Obiect 3D care va cadea atunci cand e activata gravitatia
    /// </summary>
    internal class Objectoid
    {
        private bool visible;
        private bool gravity;
        private Color color;
        private List<Vector3> coords;
        private Random random;
        private const int GRAVITY_OFFSET = 1;


        public Objectoid(bool gravityEffect)
        {
            //initializare cu constructorul
            visible = true;
            this.gravity = gravityEffect;
            random = new Random();
            color = Color.FromArgb(random.Next(0, 256), random.Next(0, 256), random.Next(0, 256));
            coords = new List<Vector3>();

            int size_offset = random.Next(1, 4); // modifica dimensiunea obiectelor
            int height_offset = random.Next(24, 36); //modifica pentru plasarea obiectelor la diferite inaltimi
            int horizontal_offset = random.Next(-50, 50); // intervalul pe axa x unde vor aparea obiectele
            int depth_offset = random.Next(-50, 50); // intervalul pe axa z unde vor aparea obiectele

            //coordonatele pentru un obiect
            coords.Add(new Vector3(0 * size_offset + horizontal_offset, 0 * size_offset + height_offset, 1 * size_offset + depth_offset));
            coords.Add(new Vector3(0 * size_offset + horizontal_offset, 0 * size_offset + height_offset, 0 * size_offset + depth_offset));
            coords.Add(new Vector3(1 * size_offset + horizontal_offset, 0 * size_offset + height_offset, 1 * size_offset + depth_offset));
            coords.Add(new Vector3(1 * size_offset + horizontal_offset, 0 * size_offset + height_offset, 0 * size_offset + depth_offset));
            coords.Add(new Vector3(1 * size_offset + horizontal_offset, 1 * size_offset + height_offset, 1 * size_offset + depth_offset));
            coords.Add(new Vector3(1 * size_offset + horizontal_offset, 1 * size_offset + height_offset, 0 * size_offset + depth_offset));
            coords.Add(new Vector3(0 * size_offset + horizontal_offset, 1 * size_offset + height_offset, 1 * size_offset + depth_offset));
            coords.Add(new Vector3(0 * size_offset + horizontal_offset, 1 * size_offset + height_offset, 0 * size_offset + depth_offset));
            coords.Add(new Vector3(0 * size_offset + horizontal_offset, 0 * size_offset + height_offset, 1 * size_offset + depth_offset));
            coords.Add(new Vector3(0 * size_offset + horizontal_offset, 0 * size_offset + height_offset, 0 * size_offset + depth_offset));
        }
        /// <summary>
        /// metoda pentru a ascunde sau a afisa obiectul
        /// </summary>
        public void ToggleVisibility()
        {
            visible = !visible;
        }
        /// <summary>
        /// activeaza sau dezactiveaza gravitatie
        /// </summary>
        public void ToggleGravity()
        {
            gravity = !gravity;
        }
        /// <summary>
        /// Seteaza efectul gravitatiei
        /// </summary>
        /// <param name="value"></param>
        public void SetGravity(bool value)
        {
            gravity = value;
        }
        /// <summary>
        /// Actualizeaza pozitia obiectului
        /// </summary>
        public void UpdatePosition()
        {
            if (visible && gravity && !GroundCollision())
            {
                for (int i = 0; i < coords.Count; i++)
                {
                    coords[i] = new Vector3(coords[i].X, coords[i].Y - GRAVITY_OFFSET, coords[i].Z);
                }
            }
        }
        /// <summary>
        /// Verifica atingerea planului Y (Y=0)
        /// </summary>
        public bool GroundCollision()
        {
            foreach (Vector3 v in coords)
            {
                if (v.Y <= 0)
                {
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// Deseneaza obiectul 3D
        /// </summary>
        public void Draw()
        {
            if (visible)
            {
                GL.Color3(color);
                GL.Begin(PrimitiveType.QuadStrip);
                foreach (Vector3 v in coords)
                {
                    GL.Vertex3(v);
                }
                GL.End();

            }
        }
    }

}
