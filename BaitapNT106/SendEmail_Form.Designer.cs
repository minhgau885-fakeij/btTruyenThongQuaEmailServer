namespace BaitapNT106
{
    partial class SendEmail_Form
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtFrom = new TextBox();
            txtPassword = new TextBox();
            txtTo = new TextBox();
            txtSub = new TextBox();
            txtURL = new TextBox();
            rtxContent = new RichTextBox();
            bttBrowse = new Button();
            bttClear = new Button();
            lbbStatus = new Label();
            bttSend = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(53, 92);
            label1.Name = "label1";
            label1.Size = new Size(43, 20);
            label1.TabIndex = 0;
            label1.Text = "From";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 147);
            label2.Name = "label2";
            label2.Size = new Size(70, 20);
            label2.TabIndex = 1;
            label2.Text = "Password";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(71, 199);
            label3.Name = "label3";
            label3.Size = new Size(25, 20);
            label3.TabIndex = 2;
            label3.Text = "To";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(38, 248);
            label4.Name = "label4";
            label4.Size = new Size(58, 20);
            label4.TabIndex = 3;
            label4.Text = "Subject";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(35, 288);
            label5.Name = "label5";
            label5.Size = new Size(61, 20);
            label5.TabIndex = 4;
            label5.Text = "Content";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(61, 440);
            label6.Name = "label6";
            label6.Size = new Size(35, 20);
            label6.TabIndex = 5;
            label6.Text = "URL";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(313, 25);
            label7.Name = "label7";
            label7.Size = new Size(83, 20);
            label7.TabIndex = 6;
            label7.Text = "Send Email";
            // 
            // txtFrom
            // 
            txtFrom.Location = new Point(169, 89);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(472, 27);
            txtFrom.TabIndex = 7;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(169, 140);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(472, 27);
            txtPassword.TabIndex = 8;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtTo
            // 
            txtTo.Location = new Point(169, 192);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(472, 27);
            txtTo.TabIndex = 9;
            // 
            // txtSub
            // 
            txtSub.Location = new Point(169, 241);
            txtSub.Name = "txtSub";
            txtSub.Size = new Size(472, 27);
            txtSub.TabIndex = 10;
            // 
            // txtURL
            // 
            txtURL.Location = new Point(169, 440);
            txtURL.Name = "txtURL";
            txtURL.ReadOnly = true;
            txtURL.Size = new Size(297, 27);
            txtURL.TabIndex = 11;
            // 
            // rtxContent
            // 
            rtxContent.Location = new Point(169, 285);
            rtxContent.Name = "rtxContent";
            rtxContent.Size = new Size(596, 120);
            rtxContent.TabIndex = 12;
            rtxContent.Text = "";
            // 
            // bttBrowse
            // 
            bttBrowse.Location = new Point(561, 434);
            bttBrowse.Name = "bttBrowse";
            bttBrowse.Size = new Size(103, 39);
            bttBrowse.TabIndex = 17;
            bttBrowse.Text = "Browse";
            bttBrowse.UseVisualStyleBackColor = true;
            bttBrowse.Click += bttBrowse_Click;
            // 
            // bttClear
            // 
            bttClear.Location = new Point(429, 495);
            bttClear.Name = "bttClear";
            bttClear.Size = new Size(94, 39);
            bttClear.TabIndex = 15;
            bttClear.Text = "Clear";
            bttClear.UseVisualStyleBackColor = true;
            bttClear.Click += bttClear_Click;
            // 
            // lbbStatus
            // 
            lbbStatus.AutoSize = true;
            lbbStatus.Location = new Point(99, 560);
            lbbStatus.Name = "lbbStatus";
            lbbStatus.Size = new Size(49, 20);
            lbbStatus.TabIndex = 16;
            lbbStatus.Text = "Status";
            // 
            // bttSend
            // 
            bttSend.Location = new Point(235, 495);
            bttSend.Name = "bttSend";
            bttSend.Size = new Size(104, 39);
            bttSend.TabIndex = 18;
            bttSend.Text = "Send";
            bttSend.UseVisualStyleBackColor = true;
            bttSend.Click += bttSend_Click;
            // 
            // SendEmail_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 593);
            Controls.Add(bttSend);
            Controls.Add(lbbStatus);
            Controls.Add(bttClear);
            Controls.Add(bttBrowse);
            Controls.Add(rtxContent);
            Controls.Add(txtURL);
            Controls.Add(txtSub);
            Controls.Add(txtTo);
            Controls.Add(txtPassword);
            Controls.Add(txtFrom);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "SendEmail_Form";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtFrom;
        private TextBox txtPassword;
        private TextBox txtTo;
        private TextBox txtSub;
        private TextBox txtURL;
        private RichTextBox rtxContent;
        private Button bttBrowse;
        private Button bttClear;
        private Label lbbStatus;
        private Button bttSend;
    }
}
