using OpenTK;
using OpenTK.Graphics.OpenGL;
using ReTester._3DObj;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ReTester
{
    public partial class MainForm : Form
    {
        float camDepth;
        int eyePosX, eyePosY, eyePosZ;

        TextureFromBMP[] slotTextures;
        
        int[] currentSlots = new int[3];
        
        bool isSpinning = false;
        int spinCyclesRemaining = 0;
        int spinCyclesTotal = 0;
        Random random = new Random();

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            SetupDefaultValues();
            SetupSceneObjects();
        }

        private void SetupDefaultValues()
        {
            camDepth = 1.04f;
            eyePosX = 0;
            eyePosY = 0;
            eyePosZ = 200;
            
            for (int i = 0; i < 3; i++)
            {
                currentSlots[i] = random.Next(0, 4);
            }
        }

        private void SetupSceneObjects()
        {
            GL.Enable(EnableCap.DepthTest);
            GL.DepthFunc(DepthFunction.Less);
            GL.Enable(EnableCap.Texture2D);
            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

            slotTextures = new TextureFromBMP[4];
            string[] textureFiles = { "cherries.png", "lemon.png", "seven.png", "watermelon.png" };
            
            for (int i = 0; i < 4; i++)
            {
                string texPath = $"Content/Textures/{textureFiles[i]}";
                slotTextures[i] = ContentLoader.LoadTexture(texPath);
            }
        }

        private void SpinTimer_Tick(object sender, EventArgs e)
        {
            if (!isSpinning)
                return;
                
            for (int i = 0; i < 3; i++)
            {
                currentSlots[i] = random.Next(0, 4);
            }
            
            MainViewport.Invalidate();
            
            spinCyclesRemaining--;
            
            bool hasWin = (currentSlots[0] == currentSlots[1] && currentSlots[1] == currentSlots[2]);
            
            if (hasWin)
            {
                lblStatus.Text = $"WIN on cycle {spinCyclesTotal - spinCyclesRemaining}!";
                SpinTimer.Stop();
                ShowWinMessage();
                
                if (spinCyclesRemaining > 0)
                {
                    SpinTimer.Start();
                }
                else
                {
                    isSpinning = false;
                    btnSpin.Enabled = true;
                    numCycles.Enabled = true;
                }
            }
            else if (spinCyclesRemaining <= 0)
            {
                lblStatus.Text = "No win - all cycles complete";
                lblStatus.ForeColor = Color.Red;
                isSpinning = false;
                SpinTimer.Stop();
                btnSpin.Enabled = true;
                numCycles.Enabled = true;
            }
            else
            {
                lblStatus.Text = $"Spinning... ({spinCyclesTotal - spinCyclesRemaining}/{spinCyclesTotal})";
            }
        }

        private void ShowWinMessage()
        {
            lblStatus.Text = "AI CÂȘTIGAT! Toate cele 3 sloturi sunt identice!";
            lblStatus.ForeColor = Color.Green;
            
            string[] symbols = { "CHERRIES", "LEMON", "SEVEN", "WATERMELON" };
            MessageBox.Show(
                $"FELICITĂRI!\n\nAi câștigat cu 3 x {symbols[currentSlots[0]]}!\n\nCicluri rămase: {spinCyclesRemaining}\n\nApasă OK pentru a continua.",
                "CÂȘTIG!",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void BtnSpin_Click(object sender, EventArgs e)
        {
            if (!isSpinning)
            {
                isSpinning = true;
                spinCyclesTotal = (int)numCycles.Value;
                spinCyclesRemaining = spinCyclesTotal;
                
                btnSpin.Enabled = false;
                numCycles.Enabled = false;
                lblStatus.Text = "Spinning...";
                lblStatus.ForeColor = Color.Black;
                
                SpinTimer.Start();
            }
        }

        private void MainViewport_Paint(object sender, PaintEventArgs e)
        {
            GL.Clear(ClearBufferMask.ColorBufferBit);
            GL.Clear(ClearBufferMask.DepthBufferBit);
            GL.ClearColor(Color.FromArgb(40, 40, 60));

            SetView();

            DrawSlotMachine();

            MainViewport.SwapBuffers();
        }

        private void DrawSlotMachine()
        {
            float slotWidth = 50.0f;
            float slotHeight = 50.0f;
            float spacing = 15.0f;
            float startX = -(slotWidth + spacing);

            GL.Disable(EnableCap.Texture2D);
            GL.Color3(Color.FromArgb(80, 80, 100));
            GL.Begin(PrimitiveType.Quads);
            GL.Vertex3(-100, -80, -5);
            GL.Vertex3(100, -80, -5);
            GL.Vertex3(100, 80, -5);
            GL.Vertex3(-100, 80, -5);
            GL.End();
            
            GL.Enable(EnableCap.Texture2D);

            for (int i = 0; i < 3; i++)
            {
                float posX = startX + i * (slotWidth + spacing);
                DrawSlot(posX, 0, slotWidth, slotHeight, currentSlots[i]);
            }
            
            GL.Disable(EnableCap.Texture2D);
        }

        private void DrawSlot(float x, float y, float width, float height, int textureIndex)
        {
            GL.Disable(EnableCap.Texture2D);
            
            GL.Color3(Color.White);
            GL.Begin(PrimitiveType.Quads);
            GL.Vertex3(x - width / 2, y - height / 2, 0);
            GL.Vertex3(x + width / 2, y - height / 2, 0);
            GL.Vertex3(x + width / 2, y + height / 2, 0);
            GL.Vertex3(x - width / 2, y + height / 2, 0);
            GL.End();
            
            if (textureIndex < 0 || textureIndex >= slotTextures.Length || slotTextures[textureIndex] == null)
            {
                Color[] colors = { Color.Red, Color.Cyan, Color.Lime, Color.Yellow };
                GL.Color3(colors[textureIndex % 4]);
                float innerSize = width * 0.8f;
                GL.Begin(PrimitiveType.Quads);
                GL.Vertex3(x - innerSize / 2, y - innerSize / 2, 0.5f);
                GL.Vertex3(x + innerSize / 2, y - innerSize / 2, 0.5f);
                GL.Vertex3(x + innerSize / 2, y + innerSize / 2, 0.5f);
                GL.Vertex3(x - innerSize / 2, y + innerSize / 2, 0.5f);
                GL.End();
            }
            else
            {
                GL.Enable(EnableCap.Texture2D);
                GL.BindTexture(TextureTarget.Texture2D, slotTextures[textureIndex].id);
                GL.Color3(Color.White);
                
                GL.Begin(PrimitiveType.Quads);
                GL.TexCoord2(0, 1); GL.Vertex3(x - width / 2, y - height / 2, 0.5f);
                GL.TexCoord2(1, 1); GL.Vertex3(x + width / 2, y - height / 2, 0.5f);
                GL.TexCoord2(1, 0); GL.Vertex3(x + width / 2, y + height / 2, 0.5f);
                GL.TexCoord2(0, 0); GL.Vertex3(x - width / 2, y + height / 2, 0.5f);
                GL.End();
                GL.Disable(EnableCap.Texture2D);
            }
            
            GL.Color3(Color.Gold);
            GL.LineWidth(5.0f);
            GL.Begin(PrimitiveType.LineLoop);
            GL.Vertex3(x - width / 2, y - height / 2, 1.0f);
            GL.Vertex3(x + width / 2, y - height / 2, 1.0f);
            GL.Vertex3(x + width / 2, y + height / 2, 1.0f);
            GL.Vertex3(x - width / 2, y + height / 2, 1.0f);
            GL.End();
        }

        private void SetView()
        {
            Matrix4 perspective = Matrix4.CreatePerspectiveFieldOfView(camDepth, (float)MainViewport.Width / MainViewport.Height, 1, 256);
            Matrix4 lookat = Matrix4.LookAt(eyePosX, eyePosY, eyePosZ, 0, 0, 0, 0, 1, 0);
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadIdentity();
            GL.LoadMatrix(ref perspective);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadIdentity();
            GL.LoadMatrix(ref lookat);
            GL.Viewport(0, 0, MainViewport.Width, MainViewport.Height);
        }
    }
}
