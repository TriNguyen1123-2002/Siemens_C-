namespace Bai_1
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
            this.txtBool = new System.Windows.Forms.TextBox();
            this.txtInt = new System.Windows.Forms.TextBox();
            this.txtReal = new System.Windows.Forms.TextBox();
            this.txtByte = new System.Windows.Forms.TextBox();
            this.PLC_tagScan = new System.Windows.Forms.Timer(this.components);
            this.bt_edit = new System.Windows.Forms.Button();
            this.bt_WtP = new System.Windows.Forms.Button();
            this.Wbool = new System.Windows.Forms.TextBox();
            this.WInt = new System.Windows.Forms.TextBox();
            this.WReal = new System.Windows.Forms.TextBox();
            this.WByte = new System.Windows.Forms.TextBox();
            this.Read = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.PLC_tagScan_1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label1.Location = new System.Drawing.Point(122, 128);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Bool";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label2.Location = new System.Drawing.Point(122, 199);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 24);
            this.label2.TabIndex = 1;
            this.label2.Text = "Int";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label3.Location = new System.Drawing.Point(122, 283);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 24);
            this.label3.TabIndex = 3;
            this.label3.Text = "Real";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label4.Location = new System.Drawing.Point(122, 355);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(46, 24);
            this.label4.TabIndex = 2;
            this.label4.Text = "Byte";
            // 
            // txtBool
            // 
            this.txtBool.Location = new System.Drawing.Point(235, 131);
            this.txtBool.Margin = new System.Windows.Forms.Padding(4);
            this.txtBool.Name = "txtBool";
            this.txtBool.Size = new System.Drawing.Size(124, 28);
            this.txtBool.TabIndex = 4;
            // 
            // txtInt
            // 
            this.txtInt.Location = new System.Drawing.Point(235, 202);
            this.txtInt.Margin = new System.Windows.Forms.Padding(4);
            this.txtInt.Name = "txtInt";
            this.txtInt.Size = new System.Drawing.Size(124, 28);
            this.txtInt.TabIndex = 5;
            // 
            // txtReal
            // 
            this.txtReal.Location = new System.Drawing.Point(235, 283);
            this.txtReal.Margin = new System.Windows.Forms.Padding(4);
            this.txtReal.Name = "txtReal";
            this.txtReal.Size = new System.Drawing.Size(124, 28);
            this.txtReal.TabIndex = 7;
            // 
            // txtByte
            // 
            this.txtByte.Location = new System.Drawing.Point(235, 355);
            this.txtByte.Margin = new System.Windows.Forms.Padding(4);
            this.txtByte.Name = "txtByte";
            this.txtByte.Size = new System.Drawing.Size(124, 28);
            this.txtByte.TabIndex = 6;
            // 
            // PLC_tagScan
            // 
            this.PLC_tagScan.Interval = 1000;
            this.PLC_tagScan.Tick += new System.EventHandler(this.PLC_tagScan_Tick);
            // 
            // bt_edit
            // 
            this.bt_edit.Location = new System.Drawing.Point(235, 406);
            this.bt_edit.Margin = new System.Windows.Forms.Padding(4);
            this.bt_edit.Name = "bt_edit";
            this.bt_edit.Size = new System.Drawing.Size(125, 48);
            this.bt_edit.TabIndex = 8;
            this.bt_edit.Text = "Edit";
            this.bt_edit.UseVisualStyleBackColor = true;
            this.bt_edit.Click += new System.EventHandler(this.bt_edit_Click);
            // 
            // bt_WtP
            // 
            this.bt_WtP.Location = new System.Drawing.Point(235, 475);
            this.bt_WtP.Margin = new System.Windows.Forms.Padding(4);
            this.bt_WtP.Name = "bt_WtP";
            this.bt_WtP.Size = new System.Drawing.Size(125, 48);
            this.bt_WtP.TabIndex = 9;
            this.bt_WtP.Text = "Write to PLC";
            this.bt_WtP.UseVisualStyleBackColor = true;
            this.bt_WtP.Click += new System.EventHandler(this.bt_WtP_Click);
            // 
            // Wbool
            // 
            this.Wbool.Enabled = false;
            this.Wbool.Location = new System.Drawing.Point(415, 131);
            this.Wbool.Margin = new System.Windows.Forms.Padding(4);
            this.Wbool.Name = "Wbool";
            this.Wbool.Size = new System.Drawing.Size(146, 28);
            this.Wbool.TabIndex = 10;
            // 
            // WInt
            // 
            this.WInt.Enabled = false;
            this.WInt.Location = new System.Drawing.Point(415, 202);
            this.WInt.Margin = new System.Windows.Forms.Padding(4);
            this.WInt.Name = "WInt";
            this.WInt.Size = new System.Drawing.Size(146, 28);
            this.WInt.TabIndex = 11;
            this.WInt.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.WInt_KeyPress);
            // 
            // WReal
            // 
            this.WReal.Enabled = false;
            this.WReal.Location = new System.Drawing.Point(415, 286);
            this.WReal.Margin = new System.Windows.Forms.Padding(4);
            this.WReal.Name = "WReal";
            this.WReal.Size = new System.Drawing.Size(146, 28);
            this.WReal.TabIndex = 12;
            this.WReal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.WReal_KeyPress);
            // 
            // WByte
            // 
            this.WByte.Enabled = false;
            this.WByte.Location = new System.Drawing.Point(415, 358);
            this.WByte.Margin = new System.Windows.Forms.Padding(4);
            this.WByte.Name = "WByte";
            this.WByte.Size = new System.Drawing.Size(146, 28);
            this.WByte.TabIndex = 13;
            // 
            // Read
            // 
            this.Read.AutoSize = true;
            this.Read.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.Read.Location = new System.Drawing.Point(264, 59);
            this.Read.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Read.Name = "Read";
            this.Read.Size = new System.Drawing.Size(55, 24);
            this.Read.TabIndex = 14;
            this.Read.Text = "Read";
            this.Read.Click += new System.EventHandler(this.label5_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label5.Location = new System.Drawing.Point(451, 59);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 24);
            this.label5.TabIndex = 15;
            this.label5.Text = "Write";
            // 
            // PLC_tagScan_1
            // 
            this.PLC_tagScan_1.Interval = 500;
            this.PLC_tagScan_1.Tick += new System.EventHandler(this.PLC_tagScan_1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(691, 586);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.Read);
            this.Controls.Add(this.WByte);
            this.Controls.Add(this.WReal);
            this.Controls.Add(this.WInt);
            this.Controls.Add(this.Wbool);
            this.Controls.Add(this.bt_WtP);
            this.Controls.Add(this.bt_edit);
            this.Controls.Add(this.txtReal);
            this.Controls.Add(this.txtByte);
            this.Controls.Add(this.txtInt);
            this.Controls.Add(this.txtBool);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtBool;
        private System.Windows.Forms.TextBox txtInt;
        private System.Windows.Forms.TextBox txtReal;
        private System.Windows.Forms.TextBox txtByte;
        private System.Windows.Forms.Timer PLC_tagScan;
        private System.Windows.Forms.Button bt_edit;
        private System.Windows.Forms.Button bt_WtP;
        private System.Windows.Forms.TextBox Wbool;
        private System.Windows.Forms.TextBox WInt;
        private System.Windows.Forms.TextBox WReal;
        private System.Windows.Forms.TextBox WByte;
        private System.Windows.Forms.Label Read;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Timer PLC_tagScan_1;
    }
}

