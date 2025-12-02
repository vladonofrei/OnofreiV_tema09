namespace ReTester
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.MainViewport = new OpenTK.GLControl();
            this.btnSpin = new System.Windows.Forms.Button();
            this.SpinTimer = new System.Windows.Forms.Timer(this.components);
            this.numCycles = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numCycles)).BeginInit();
            this.SuspendLayout();
            // 
            // MainViewport
            // 
            this.MainViewport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.MainViewport.Location = new System.Drawing.Point(12, 12);
            this.MainViewport.Name = "MainViewport";
            this.MainViewport.Size = new System.Drawing.Size(800, 600);
            this.MainViewport.TabIndex = 0;
            this.MainViewport.VSync = false;
            this.MainViewport.Paint += new System.Windows.Forms.PaintEventHandler(this.MainViewport_Paint);
            // 
            // btnSpin
            // 
            this.btnSpin.BackColor = System.Drawing.Color.Gold;
            this.btnSpin.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSpin.Location = new System.Drawing.Point(830, 150);
            this.btnSpin.Name = "btnSpin";
            this.btnSpin.Size = new System.Drawing.Size(200, 60);
            this.btnSpin.TabIndex = 1;
            this.btnSpin.Text = "TRAGE!";
            this.btnSpin.UseVisualStyleBackColor = false;
            this.btnSpin.Click += new System.EventHandler(this.BtnSpin_Click);
            // 
            // SpinTimer
            // 
            this.SpinTimer.Interval = 500;
            this.SpinTimer.Tick += new System.EventHandler(this.SpinTimer_Tick);
            // 
            // numCycles
            // 
            this.numCycles.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numCycles.Location = new System.Drawing.Point(830, 70);
            this.numCycles.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numCycles.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numCycles.Name = "numCycles";
            this.numCycles.Size = new System.Drawing.Size(200, 26);
            this.numCycles.TabIndex = 2;
            this.numCycles.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numCycles.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(830, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(179, 17);
            this.label1.TabIndex = 3;
            this.label1.Text = "Număr cicluri (x 0.5s):";
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(830, 250);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(200, 100);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Apasă TRAGE! pentru a începe!";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1050, 624);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numCycles);
            this.Controls.Add(this.btnSpin);
            this.Controls.Add(this.MainViewport);
            this.Name = "MainForm";
            this.Text = "Slot Machine - Mașină cu Sloturi";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numCycles)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private OpenTK.GLControl MainViewport;
        private System.Windows.Forms.Button btnSpin;
        private System.Windows.Forms.Timer SpinTimer;
        private System.Windows.Forms.NumericUpDown numCycles;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblStatus;
    }
}

