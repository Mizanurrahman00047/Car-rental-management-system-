namespace car_rental_management
{
    partial class DriverDashBoard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DriverDashBoard));
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.Assignbtn = new System.Windows.Forms.Button();
            this.Detailsbtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(237, 227);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Manage Details";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(69, 227);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Assigned Trips";
            // 
            // Assignbtn
            // 
            this.Assignbtn.Location = new System.Drawing.Point(81, 266);
            this.Assignbtn.Name = "Assignbtn";
            this.Assignbtn.Size = new System.Drawing.Size(75, 23);
            this.Assignbtn.TabIndex = 4;
            this.Assignbtn.Text = "Assign";
            this.Assignbtn.UseVisualStyleBackColor = true;
            this.Assignbtn.Click += new System.EventHandler(this.Assignbtn_Click);
            // 
            // Detailsbtn
            // 
            this.Detailsbtn.Location = new System.Drawing.Point(249, 277);
            this.Detailsbtn.Name = "Detailsbtn";
            this.Detailsbtn.Size = new System.Drawing.Size(75, 23);
            this.Detailsbtn.TabIndex = 6;
            this.Detailsbtn.Text = "Details";
            this.Detailsbtn.UseVisualStyleBackColor = true;
            this.Detailsbtn.Click += new System.EventHandler(this.Detailsbtn_Click);
            // 
            // DriverDashBoard
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(367, 383);
            this.Controls.Add(this.Detailsbtn);
            this.Controls.Add(this.Assignbtn);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Name = "DriverDashBoard";
            this.Text = "DriverDashBoard";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button Assignbtn;
        private System.Windows.Forms.Button Detailsbtn;
    }
}