using System;
using System.Collections.Generic;
using System.Drawing;
using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;

namespace BojogaA_tema04
{
    /// <summary>
    /// fereastra principala
    /// </summary>

    internal class Window3D : GameWindow
    {
        // periferice
        KeyboardState previousKeys;
        MouseState previousMouse;
        // obiecte ce vor aparea in fereastra
        Grid3D grid;
        Camera3DIsometric cam;
        Axis3D axis;
        Random random;
        List<Objectoid> objs;

        bool GRAVITY = true;

        public Window3D() : base(800, 600, new GraphicsMode(32, 24, 0, 8))
        {
            VSync = VSyncMode.On; //activare VSync
            // initializare cu constructor
            grid = new Grid3D(100, 50);
            cam = new Camera3DIsometric(new Vector3(30, 10, 30), new Vector3(0, 0, 0), new Vector3(0, 1, 0));
            axis = new Axis3D();
            random = new Random();
            objs = new List<Objectoid>();
            Help();
        }
        /// <summary>
        /// atunci cand fereastra este incarcata
        /// </summary>
        /// <param name="e"></param>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            GL.ClearColor(Color.Gray); //culoare fundal
            // pentru test adancime
            GL.Enable(EnableCap.DepthTest);
            GL.DepthFunc(DepthFunction.Less);
            GL.Hint(HintTarget.PolygonSmoothHint, HintMode.Nicest);// setari antialiasing
        }
        /// <summary>
        /// atunci cand fereastra isi schimba dimensiunea
        /// </summary>
        /// <param name="e"></param>
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            //perspectiva
            GL.Viewport(0, 0, Width, Height);
            Matrix4 perspective = Matrix4.CreatePerspectiveFieldOfView(MathHelper.PiOver4, (float)Width / (float)Height, 1, 256);
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadMatrix(ref perspective);
            //camera
            cam.UpdateCamera();
        }
        /// <summary>
        /// preluarea comenzilor mouse si tastatura
        /// </summary>
        /// <param name="e"></param>
        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);
            //gasire tasta apasata
            KeyboardState currentKeys = Keyboard.GetState();
            //parasire program
            if (currentKeys.IsKeyDown(Key.Escape))
            {
                Exit();
            }
            // mesaj de ajutor
            if (currentKeys.IsKeyDown(Key.H) && !previousKeys.IsKeyDown(Key.H))
            {
                Help();
            }
            // vizibilitate grila
            if (currentKeys.IsKeyDown(Key.V) && !previousKeys.IsKeyDown(Key.V))
            {
                grid.ToggleVisibility();
            }
            // vizibilitatea axelor
            if (currentKeys.IsKeyDown(Key.X) && !previousKeys.IsKeyDown(Key.X))
            {
                axis.ToggleVisibility();
            }
            // setarea culorii grilei
            if (currentKeys.IsKeyDown(Key.C) && !previousKeys.IsKeyDown(Key.C))
            {
                grid.SetColor(Color.FromArgb(random.Next(0, 256), random.Next(0, 256), random.Next(0, 256)));
            }
            // vizibilitatea obiectelor
            if (currentKeys.IsKeyDown(Key.O) && !previousKeys.IsKeyDown(Key.O))
            {
                foreach (Objectoid obj in objs)
                {
                    obj.ToggleVisibility();
                }
            }
            // gravitatie
            if (currentKeys.IsKeyDown(Key.G) && !previousKeys.IsKeyDown(Key.G))
            {
                GRAVITY = !GRAVITY;
                foreach (Objectoid obj in objs)
                {
                    obj.SetGravity(GRAVITY);
                }
            }
            // resetare scena
            if (currentKeys.IsKeyDown(Key.R) && !previousKeys.IsKeyDown(Key.R))
            {
                objs.Clear();
                grid.ResetColor();
                GRAVITY = true;
            }

            // miscare camera pe axe
            if (currentKeys.IsKeyDown(Key.Q))
            {
                cam.Move(new Vector3(0, 1, 0));
                cam.UpdateCamera();
            }
            if (currentKeys.IsKeyDown(Key.E))
            {
                cam.Move(new Vector3(0, -1, 0));
                cam.UpdateCamera();
            }
            if (currentKeys.IsKeyDown(Key.A))
            {
                cam.Move(new Vector3(-1, 0, 0));
                cam.UpdateCamera();
            }
            if (currentKeys.IsKeyDown(Key.D))
            {
                cam.Move(new Vector3(1, 0, 0));
                cam.UpdateCamera();
            }
            if (currentKeys.IsKeyDown(Key.W))
            {
                cam.Move(new Vector3(0, 0, 1));
                cam.UpdateCamera();
            }
            if (currentKeys.IsKeyDown(Key.S))
            {
                cam.Move(new Vector3(0, 0, -1));
                cam.UpdateCamera();
            }
            previousKeys = currentKeys;

            // comenzi de la mouse
            MouseState currentMouse = Mouse.GetState();
            if (currentMouse[MouseButton.Left] && !previousMouse[MouseButton.Left])
            {
                objs.Add(new Objectoid(GRAVITY));
            }
            previousMouse = currentMouse;

            // actualizarea pozitiilor obiectelor
            foreach (Objectoid obj in objs)
            {
                obj.UpdatePosition();
            }
        }
        /// <summary>
        /// pentru desenare in fereastra
        /// </summary>
        /// <param name="e"></param>
        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);
            // curata buffere
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            // plaseaza obiecte
            axis.Draw();
            grid.Draw();
            foreach (Objectoid obj in objs)
            {
                obj.Draw();
            }

            // schimba buffere
            SwapBuffers();
        }
        /// <summary>
        /// afiseaza meniu
        /// </summary>
        private void Help()
        {
            Console.WriteLine("Comenzi tastatura: ");
            Console.WriteLine("H: ajutor");
            Console.WriteLine("V: vizibilitate grid");
            Console.WriteLine("X: vizibilitate axe");
            Console.WriteLine("C: culoare grid aleatoare");
            Console.WriteLine("O: vizibilitate obiecte");
            Console.WriteLine("G: gravitatie obiecte");
            Console.WriteLine("R: resetare scena");
            Console.WriteLine("W,A,S,D,Q,E: miscare camera (isometric)");
            Console.WriteLine("Click stanga mouse: instantiere obiect");
            Console.WriteLine("ESC: parasire aplicatie");
        }
    }
}
