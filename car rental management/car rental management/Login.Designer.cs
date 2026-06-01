namespace car_rental_management
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            this.Loginbtn = new System.Windows.Forms.Button();
            this.Createbtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Usernamebox = new System.Windows.Forms.TextBox();
            this.Passwordbox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.Yesbtn = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.Helpbtn = new System.Windows.Forms.Button();
            this.Forgetpassbtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Loginbtn
            // 
            this.Loginbtn.Location = new System.Drawing.Point(527, 355);
            this.Loginbtn.Name = "Loginbtn";
            this.Loginbtn.Size = new System.Drawing.Size(75, 23);
            this.Loginbtn.TabIndex = 0;
            this.Loginbtn.Text = "Login";
            this.Loginbtn.UseVisualStyleBackColor = true;
            this.Loginbtn.Click += new System.EventHandler(this.Loginbtn_Click);
            // 
            // Createbtn
            // 
            this.Createbtn.Location = new System.Drawing.Point(598, 396);
            this.Createbtn.Name = "Createbtn";
            this.Createbtn.Size = new System.Drawing.Size(75, 23);
            this.Createbtn.TabIndex = 1;
            this.Createbtn.Text = "Create";
            this.Createbtn.UseVisualStyleBackColor = true;
            this.Createbtn.Click += new System.EventHandler(this.Createbtn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.label1.Location = new System.Drawing.Point(482, 126);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 38);
            this.label1.TabIndex = 2;
            this.label1.Text = "Login ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(427, 223);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Username";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(430, 275);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "Password";
            // 
            // Usernamebox
            // 
            this.Usernamebox.Location = new System.Drawing.Point(527, 217);
            this.Usernamebox.Name = "Usernamebox";
            this.Usernamebox.Size = new System.Drawing.Size(137, 22);
            this.Usernamebox.TabIndex = 5;
            // 
            // Passwordbox
            // 
            this.Passwordbox.Location = new System.Drawing.Point(527, 272);
            this.Passwordbox.Name = "Passwordbox";
            this.Passwordbox.Size = new System.Drawing.Size(137, 22);
            this.Passwordbox.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(449, 403);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(128, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Don\'t have account?";
            // 
            // Yesbtn
            // 
            this.Yesbtn.Location = new System.Drawing.Point(598, 434);
            this.Yesbtn.Name = "Yesbtn";
            this.Yesbtn.Size = new System.Drawing.Size(75, 23);
            this.Yesbtn.TabIndex = 8;
            this.Yesbtn.Text = "Yes";
            this.Yesbtn.UseVisualStyleBackColor = true;
            this.Yesbtn.Click += new System.EventHandler(this.Yesbtn_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(449, 437);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(110, 16);
            this.label5.TabIndex = 9;
            this.label5.Text = "Are you a Driver?";
            // 
            // Helpbtn
            // 
            this.Helpbtn.Location = new System.Drawing.Point(71, 430);
            this.Helpbtn.Name = "Helpbtn";
            this.Helpbtn.Size = new System.Drawing.Size(100, 23);
            this.Helpbtn.TabIndex = 10;
            this.Helpbtn.Text = "Need Help?";
            this.Helpbtn.UseVisualStyleBackColor = true;
            this.Helpbtn.Click += new System.EventHandler(this.Helpbtn_Click);
            // 
            // Forgetpassbtn
            // 
            this.Forgetpassbtn.Location = new System.Drawing.Point(558, 315);
            this.Forgetpassbtn.Name = "Forgetpassbtn";
            this.Forgetpassbtn.Size = new System.Drawing.Size(134, 23);
            this.Forgetpassbtn.TabIndex = 11;
            this.Forgetpassbtn.Text = "Forget Password?";
            this.Forgetpassbtn.UseVisualStyleBackColor = true;
            this.Forgetpassbtn.Click += new System.EventHandler(this.Forgetpassbtn_Click);
            // 
            // Login
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(738, 483);
            this.Controls.Add(this.Forgetpassbtn);
            this.Controls.Add(this.Helpbtn);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.Yesbtn);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.Passwordbox);
            this.Controls.Add(this.Usernamebox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Createbtn);
            this.Controls.Add(this.Loginbtn);
            this.Name = "Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Loginbtn;
        private System.Windows.Forms.Button Createbtn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox Usernamebox;
        private System.Windows.Forms.TextBox Passwordbox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button Yesbtn;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button Helpbtn;
        private System.Windows.Forms.Button Forgetpassbtn;
    }
}

