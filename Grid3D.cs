using System.Drawing;
using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;

namespace BojogaA_tema04
{
    /// <summary>
    /// Grila (planul OXZ)
    /// </summary>
    internal class Grid3D
    {
        private bool visible;
        private float size;
        private int divisions;
        private Color color;
        private Color DEFAULT_COLOR = Color.White;
        public Grid3D(float size, int divisions)
        {
            this.size = size;
            this.divisions = divisions;
            this.visible = true;
            this.color = DEFAULT_COLOR;
        }
        /// <summary>
        /// activeaza sau dezactiveaza vizibilitatea grilei
        /// </summary>
        public void ToggleVisibility()
        {
            visible = !visible;
        }
        /// <summary>
        /// alege culoarea grilei
        /// </summary>
        /// <param name="newColor"></param>
        public void SetColor(Color newColor)
        {
            color = newColor;
        }

        /// <summary>
        /// reseteaza culoarea grilei la cea initiala
        /// </summary>
        public void ResetColor()
        {
            color = DEFAULT_COLOR;
        }

        /// <summary>
        /// deseneaza grila
        /// </summary>
        public void Draw()
        {
            if (visible)
            {
                GL.Color3(color);
                GL.LineWidth(1);
                GL.Begin(PrimitiveType.Lines);
                float step = size / divisions;
                for (int i = -divisions; i <= divisions; i++)
                {
                    GL.Vertex3(i * step, 0, -size);
                    GL.Vertex3(i * step, 0, size);
                    GL.Vertex3(-size, 0, i * step);
                    GL.Vertex3(size, 0, i * step);
                }
                GL.End();
            }
        }
    }
}
