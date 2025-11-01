using System.Drawing;
using OpenTK.Graphics.OpenGL;

namespace BojogaA_tema04
{
    /// <summary>
    /// sistemul de coordonate 3D cu axele sale
    /// </summary>
    internal class Axis3D
    {
        private const int length = 100;
        private bool visible;
        public Axis3D()
        {
            visible = true;
        }
        /// <summary>
        /// metoda ce afiseaza sau ascunde axele
        /// </summary>
        public void ToggleVisibility()
        {
            visible = !visible;
        }
        /// <summary>
        /// Deseneaza axele X, Y si Z
        /// </summary>
        public void Draw()
        {
            if (visible)
            {
                GL.LineWidth(9);
                GL.Begin(PrimitiveType.Lines);
                GL.Color3(Color.Red);
                GL.Vertex3(0, 0, 0);
                GL.Vertex3(length, 0, 0);
                GL.Color3(Color.Green);
                GL.Vertex3(0, 0, 0);
                GL.Vertex3(0, length, 0);
                GL.Color3(Color.Blue);
                GL.Vertex3(0, 0, 0);
                GL.Vertex3(0, 0, length);
                GL.End();
            }
        }
    }
}
