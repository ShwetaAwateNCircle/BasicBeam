namespace basicBeam
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.txt_start_x = new System.Windows.Forms.TextBox();
            this.profile = new System.Windows.Forms.TextBox();
            this.txt_start_z = new System.Windows.Forms.TextBox();
            this.txt_start_y = new System.Windows.Forms.TextBox();
            this.txt_end_y = new System.Windows.Forms.TextBox();
            this.txt_end_z = new System.Windows.Forms.TextBox();
            this.txt_end_x = new System.Windows.Forms.TextBox();
            this.txt_material = new System.Windows.Forms.TextBox();
            this.txt_class = new System.Windows.Forms.TextBox();
            this.btn_pick1 = new System.Windows.Forms.Button();
            this.btn_generate = new System.Windows.Forms.Button();
            this.btn_pick2 = new System.Windows.Forms.Button();
            this.btn_selectBeam = new System.Windows.Forms.Button();
            this.btn_applyProfile = new System.Windows.Forms.Button();
            this.lbl_selectedBeam = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(79, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Start Point";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(79, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "End Point";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(79, 146);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(36, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Profile";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(79, 204);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Material";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(79, 270);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(31, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "class";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // txt_start_x
            // 
            this.txt_start_x.Location = new System.Drawing.Point(160, 45);
            this.txt_start_x.Name = "txt_start_x";
            this.txt_start_x.Size = new System.Drawing.Size(100, 20);
            this.txt_start_x.TabIndex = 6;
            // 
            // profile
            // 
            this.profile.Location = new System.Drawing.Point(160, 146);
            this.profile.Name = "profile";
            this.profile.Size = new System.Drawing.Size(235, 20);
            this.profile.TabIndex = 7;
            // 
            // txt_start_z
            // 
            this.txt_start_z.Location = new System.Drawing.Point(433, 45);
            this.txt_start_z.Name = "txt_start_z";
            this.txt_start_z.Size = new System.Drawing.Size(100, 20);
            this.txt_start_z.TabIndex = 8;
            // 
            // txt_start_y
            // 
            this.txt_start_y.Location = new System.Drawing.Point(295, 45);
            this.txt_start_y.Name = "txt_start_y";
            this.txt_start_y.Size = new System.Drawing.Size(100, 20);
            this.txt_start_y.TabIndex = 9;
            // 
            // txt_end_y
            // 
            this.txt_end_y.Location = new System.Drawing.Point(295, 94);
            this.txt_end_y.Name = "txt_end_y";
            this.txt_end_y.Size = new System.Drawing.Size(100, 20);
            this.txt_end_y.TabIndex = 12;
            // 
            // txt_end_z
            // 
            this.txt_end_z.Location = new System.Drawing.Point(433, 94);
            this.txt_end_z.Name = "txt_end_z";
            this.txt_end_z.Size = new System.Drawing.Size(100, 20);
            this.txt_end_z.TabIndex = 11;
            // 
            // txt_end_x
            // 
            this.txt_end_x.Location = new System.Drawing.Point(160, 94);
            this.txt_end_x.Name = "txt_end_x";
            this.txt_end_x.Size = new System.Drawing.Size(100, 20);
            this.txt_end_x.TabIndex = 10;
            // 
            // txt_material
            // 
            this.txt_material.Location = new System.Drawing.Point(160, 201);
            this.txt_material.Name = "txt_material";
            this.txt_material.Size = new System.Drawing.Size(235, 20);
            this.txt_material.TabIndex = 13;
            // 
            // txt_class
            // 
            this.txt_class.Location = new System.Drawing.Point(160, 267);
            this.txt_class.Name = "txt_class";
            this.txt_class.Size = new System.Drawing.Size(176, 20);
            this.txt_class.TabIndex = 14;
            // 
            // btn_pick1
            // 
            this.btn_pick1.Location = new System.Drawing.Point(642, 34);
            this.btn_pick1.Name = "btn_pick1";
            this.btn_pick1.Size = new System.Drawing.Size(75, 23);
            this.btn_pick1.TabIndex = 16;
            this.btn_pick1.Text = "Pick";
            this.btn_pick1.UseVisualStyleBackColor = true;
            this.btn_pick1.Click += new System.EventHandler(this.btn_pick1_Click);
            // 
            // btn_generate
            // 
            this.btn_generate.Location = new System.Drawing.Point(642, 260);
            this.btn_generate.Name = "btn_generate";
            this.btn_generate.Size = new System.Drawing.Size(75, 23);
            this.btn_generate.TabIndex = 17;
            this.btn_generate.Text = "Generate";
            this.btn_generate.UseVisualStyleBackColor = true;
            this.btn_generate.Click += new System.EventHandler(this.btn_generate_Click);
            // 
            // btn_pick2
            // 
            this.btn_pick2.Location = new System.Drawing.Point(642, 92);
            this.btn_pick2.Name = "btn_pick2";
            this.btn_pick2.Size = new System.Drawing.Size(75, 23);
            this.btn_pick2.TabIndex = 18;
            this.btn_pick2.Text = "Pick";
            this.btn_pick2.UseVisualStyleBackColor = true;
            this.btn_pick2.Click += new System.EventHandler(this.btn_pick2_Click);
            // 
            // btn_selectBeam
            // 
            this.btn_selectBeam.Location = new System.Drawing.Point(642, 140);
            this.btn_selectBeam.Name = "btn_selectBeam";
            this.btn_selectBeam.Size = new System.Drawing.Size(102, 23);
            this.btn_selectBeam.TabIndex = 19;
            this.btn_selectBeam.Text = "Select Beam";
            this.btn_selectBeam.UseVisualStyleBackColor = true;
            this.btn_selectBeam.Click += new System.EventHandler(this.btn_selectBeam_Click);
            // 
            // btn_applyProfile
            // 
            this.btn_applyProfile.Location = new System.Drawing.Point(642, 180);
            this.btn_applyProfile.Name = "btn_applyProfile";
            this.btn_applyProfile.Size = new System.Drawing.Size(136, 23);
            this.btn_applyProfile.TabIndex = 20;
            this.btn_applyProfile.Text = "Apply Profile to Selected";
            this.btn_applyProfile.UseVisualStyleBackColor = true;
            this.btn_applyProfile.Click += new System.EventHandler(this.btn_applyProfile_Click);
            // 
            // lbl_selectedBeam
            // 
            this.lbl_selectedBeam.AutoSize = true;
            this.lbl_selectedBeam.Location = new System.Drawing.Point(160, 330);
            this.lbl_selectedBeam.Name = "lbl_selectedBeam";
            this.lbl_selectedBeam.Size = new System.Drawing.Size(0, 13);
            this.lbl_selectedBeam.TabIndex = 21;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_pick2);
            this.Controls.Add(this.btn_selectBeam);
            this.Controls.Add(this.btn_applyProfile);
            this.Controls.Add(this.lbl_selectedBeam);
            this.Controls.Add(this.btn_generate);
            this.Controls.Add(this.btn_pick1);
            this.Controls.Add(this.txt_class);
            this.Controls.Add(this.txt_material);
            this.Controls.Add(this.txt_end_y);
            this.Controls.Add(this.txt_end_z);
            this.Controls.Add(this.txt_end_x);
            this.Controls.Add(this.txt_start_y);
            this.Controls.Add(this.txt_start_z);
            this.Controls.Add(this.profile);
            this.Controls.Add(this.txt_start_x);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Basic Beam Generator";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.TextBox txt_start_x;
        private System.Windows.Forms.TextBox profile;
        private System.Windows.Forms.TextBox txt_start_z;
        private System.Windows.Forms.TextBox txt_start_y;
        private System.Windows.Forms.TextBox txt_end_y;
        private System.Windows.Forms.TextBox txt_end_z;
        private System.Windows.Forms.TextBox txt_end_x;
        private System.Windows.Forms.TextBox txt_material;
        private System.Windows.Forms.TextBox txt_class;
        private System.Windows.Forms.Button btn_pick1;
        private System.Windows.Forms.Button btn_generate;
        private System.Windows.Forms.Button btn_pick2;
        private System.Windows.Forms.Button btn_selectBeam;
        private System.Windows.Forms.Button btn_applyProfile;
        private System.Windows.Forms.Label lbl_selectedBeam;
    }
}

