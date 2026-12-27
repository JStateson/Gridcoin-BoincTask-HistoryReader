namespace BTHistoryReader
{
    partial class InfoForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InfoForm));
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tv_projapps = new System.Windows.Forms.TreeView();
            this.gb_Reveal = new System.Windows.Forms.GroupBox();
            this.rbShowStats = new System.Windows.Forms.RadioButton();
            this.rbExpandAll = new System.Windows.Forms.RadioButton();
            this.rbShowUnk = new System.Windows.Forms.RadioButton();
            this.rbShowHis = new System.Windows.Forms.RadioButton();
            this.rb_ShowAll = new System.Windows.Forms.RadioButton();
            this.tv_Hardware = new System.Windows.Forms.TreeView();
            this.tb_GPU = new System.Windows.Forms.TextBox();
            this.btn_AddGPU = new System.Windows.Forms.Button();
            this.btn_RenameGPU = new System.Windows.Forms.Button();
            this.btn_DeleteGPU = new System.Windows.Forms.Button();
            this.lbtn_SaveGPU = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.gb_Reveal.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(288, 221);
            this.label1.TabIndex = 1;
            this.label1.Text = resources.GetString("label1.Text");
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.tv_projapps);
            this.panel1.Location = new System.Drawing.Point(335, 23);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(426, 487);
            this.panel1.TabIndex = 2;
            // 
            // tv_projapps
            // 
            this.tv_projapps.Location = new System.Drawing.Point(27, 50);
            this.tv_projapps.Name = "tv_projapps";
            this.tv_projapps.Size = new System.Drawing.Size(363, 413);
            this.tv_projapps.TabIndex = 0;
            // 
            // gb_Reveal
            // 
            this.gb_Reveal.Controls.Add(this.rbShowStats);
            this.gb_Reveal.Controls.Add(this.rbExpandAll);
            this.gb_Reveal.Controls.Add(this.rbShowUnk);
            this.gb_Reveal.Controls.Add(this.rbShowHis);
            this.gb_Reveal.Controls.Add(this.rb_ShowAll);
            this.gb_Reveal.Location = new System.Drawing.Point(37, 259);
            this.gb_Reveal.Name = "gb_Reveal";
            this.gb_Reveal.Size = new System.Drawing.Size(203, 164);
            this.gb_Reveal.TabIndex = 1;
            this.gb_Reveal.TabStop = false;
            this.gb_Reveal.Text = "Reveal Project / Apps";
            // 
            // rbShowStats
            // 
            this.rbShowStats.AutoSize = true;
            this.rbShowStats.Location = new System.Drawing.Point(18, 111);
            this.rbShowStats.Name = "rbShowStats";
            this.rbShowStats.Size = new System.Drawing.Size(163, 17);
            this.rbShowStats.TabIndex = 4;
            this.rbShowStats.TabStop = true;
            this.rbShowStats.Tag = "4";
            this.rbShowStats.Text = "Show elapsed [num-Avg(std)]";
            this.rbShowStats.UseVisualStyleBackColor = true;
            this.rbShowStats.CheckedChanged += new System.EventHandler(this.rbShowStats_CheckedChanged);
            // 
            // rbExpandAll
            // 
            this.rbExpandAll.AutoSize = true;
            this.rbExpandAll.Location = new System.Drawing.Point(18, 42);
            this.rbExpandAll.Name = "rbExpandAll";
            this.rbExpandAll.Size = new System.Drawing.Size(110, 17);
            this.rbExpandAll.TabIndex = 3;
            this.rbExpandAll.Tag = "1";
            this.rbExpandAll.Text = "Show All (expand)";
            this.rbExpandAll.UseVisualStyleBackColor = true;
            this.rbExpandAll.CheckedChanged += new System.EventHandler(this.rbExpandAll_CheckedChanged);
            // 
            // rbShowUnk
            // 
            this.rbShowUnk.AutoSize = true;
            this.rbShowUnk.Location = new System.Drawing.Point(18, 88);
            this.rbShowUnk.Name = "rbShowUnk";
            this.rbShowUnk.Size = new System.Drawing.Size(125, 17);
            this.rbShowUnk.TabIndex = 2;
            this.rbShowUnk.Tag = "3";
            this.rbShowUnk.Text = "Show unknown apps";
            this.rbShowUnk.UseVisualStyleBackColor = true;
            this.rbShowUnk.CheckedChanged += new System.EventHandler(this.rbShowUnk_CheckedChanged);
            // 
            // rbShowHis
            // 
            this.rbShowHis.AutoSize = true;
            this.rbShowHis.Location = new System.Drawing.Point(18, 65);
            this.rbShowHis.Name = "rbShowHis";
            this.rbShowHis.Size = new System.Drawing.Size(117, 17);
            this.rbShowHis.TabIndex = 1;
            this.rbShowHis.Tag = "2";
            this.rbShowHis.Text = "Just those in history";
            this.rbShowHis.UseVisualStyleBackColor = true;
            this.rbShowHis.CheckedChanged += new System.EventHandler(this.rbShowHis_CheckedChanged);
            // 
            // rb_ShowAll
            // 
            this.rb_ShowAll.AutoSize = true;
            this.rb_ShowAll.Checked = true;
            this.rb_ShowAll.Location = new System.Drawing.Point(18, 19);
            this.rb_ShowAll.Name = "rb_ShowAll";
            this.rb_ShowAll.Size = new System.Drawing.Size(120, 17);
            this.rb_ShowAll.TabIndex = 0;
            this.rb_ShowAll.TabStop = true;
            this.rb_ShowAll.Tag = "0";
            this.rb_ShowAll.Text = "Show All (collapsed)";
            this.rb_ShowAll.UseVisualStyleBackColor = true;
            this.rb_ShowAll.CheckedChanged += new System.EventHandler(this.rbShowAll_CheckedChanged);
            // 
            // tv_Hardware
            // 
            this.tv_Hardware.Location = new System.Drawing.Point(793, 23);
            this.tv_Hardware.Name = "tv_Hardware";
            this.tv_Hardware.Size = new System.Drawing.Size(333, 308);
            this.tv_Hardware.TabIndex = 3;
            // 
            // tb_GPU
            // 
            this.tb_GPU.Location = new System.Drawing.Point(1003, 346);
            this.tb_GPU.Name = "tb_GPU";
            this.tb_GPU.Size = new System.Drawing.Size(123, 20);
            this.tb_GPU.TabIndex = 4;
            // 
            // btn_AddGPU
            // 
            this.btn_AddGPU.Location = new System.Drawing.Point(793, 351);
            this.btn_AddGPU.Name = "btn_AddGPU";
            this.btn_AddGPU.Size = new System.Drawing.Size(75, 23);
            this.btn_AddGPU.TabIndex = 5;
            this.btn_AddGPU.Text = "Add GPU";
            this.btn_AddGPU.UseVisualStyleBackColor = true;
            this.btn_AddGPU.Click += new System.EventHandler(this.btn_AddGPU_Click);
            // 
            // btn_RenameGPU
            // 
            this.btn_RenameGPU.Location = new System.Drawing.Point(793, 448);
            this.btn_RenameGPU.Name = "btn_RenameGPU";
            this.btn_RenameGPU.Size = new System.Drawing.Size(92, 23);
            this.btn_RenameGPU.TabIndex = 6;
            this.btn_RenameGPU.Text = "Rename GPU";
            this.btn_RenameGPU.UseVisualStyleBackColor = true;
            this.btn_RenameGPU.Click += new System.EventHandler(this.btn_RenameGPU_Click);
            // 
            // btn_DeleteGPU
            // 
            this.btn_DeleteGPU.Location = new System.Drawing.Point(793, 400);
            this.btn_DeleteGPU.Name = "btn_DeleteGPU";
            this.btn_DeleteGPU.Size = new System.Drawing.Size(75, 23);
            this.btn_DeleteGPU.TabIndex = 7;
            this.btn_DeleteGPU.Text = "Delete GPU";
            this.btn_DeleteGPU.UseVisualStyleBackColor = true;
            this.btn_DeleteGPU.Click += new System.EventHandler(this.btn_DeleteGPU_Click);
            // 
            // lbtn_SaveGPU
            // 
            this.lbtn_SaveGPU.Location = new System.Drawing.Point(1003, 448);
            this.lbtn_SaveGPU.Name = "lbtn_SaveGPU";
            this.lbtn_SaveGPU.Size = new System.Drawing.Size(75, 23);
            this.lbtn_SaveGPU.TabIndex = 8;
            this.lbtn_SaveGPU.Text = "Save";
            this.lbtn_SaveGPU.UseVisualStyleBackColor = true;
            this.lbtn_SaveGPU.Click += new System.EventHandler(this.btn_SaveHardware_Click);
            // 
            // InfoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1229, 568);
            this.Controls.Add(this.lbtn_SaveGPU);
            this.Controls.Add(this.btn_DeleteGPU);
            this.Controls.Add(this.btn_RenameGPU);
            this.Controls.Add(this.btn_AddGPU);
            this.Controls.Add(this.tb_GPU);
            this.Controls.Add(this.tv_Hardware);
            this.Controls.Add(this.gb_Reveal);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "InfoForm";
            this.Text = "InfoForm";
            this.panel1.ResumeLayout(false);
            this.gb_Reveal.ResumeLayout(false);
            this.gb_Reveal.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TreeView tv_projapps;
        private System.Windows.Forms.GroupBox gb_Reveal;
        private System.Windows.Forms.RadioButton rbShowUnk;
        private System.Windows.Forms.RadioButton rbShowHis;
        private System.Windows.Forms.RadioButton rb_ShowAll;
        private System.Windows.Forms.RadioButton rbExpandAll;
        private System.Windows.Forms.RadioButton rbShowStats;
        private System.Windows.Forms.TreeView tv_Hardware;
        private System.Windows.Forms.TextBox tb_GPU;
        private System.Windows.Forms.Button btn_AddGPU;
        private System.Windows.Forms.Button btn_RenameGPU;
        private System.Windows.Forms.Button btn_DeleteGPU;
        private System.Windows.Forms.Button lbtn_SaveGPU;
    }
}