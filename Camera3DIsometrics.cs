using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;

namespace BojogaA_tema04
{
    /// <summary>
    /// camera 3D isometrica
    /// </summary>
    internal class Camera3DIsometric
    {
        private Vector3 target, eye, up_vector;

        public Camera3DIsometric(Vector3 eye, Vector3 target, Vector3 up_vector)
        {
            this.eye = eye;
            this.target = target;
            this.up_vector = up_vector;
        }
        /// <summary>
        /// misca camera cu o anumita distanta
        /// </summary>
        public void Move(Vector3 delta)
        {
            eye += delta;
            target += delta;
        }
        /// <summary>
        /// actualizeaza pozitia camerei in scena 3D
        /// </summary>
        public void UpdateCamera()
        {
            Matrix4 lookat = Matrix4.LookAt(eye, target, up_vector);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadMatrix(ref lookat);
        }
    }
}
