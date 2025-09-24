namespace diffucalty_setting
{
    partial class diffucltySelctor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(diffucltySelctor));
            nameLabel = new Label();
            nameInput = new TextBox();
            difficultyLabel = new Label();
            hardButton = new Button();
            meduimbutton = new Button();
            easyButton = new Button();
            outputLabel = new Label();
            beginButton = new Button();
            SuspendLayout();
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.BackColor = SystemColors.Control;
            nameLabel.Location = new Point(211, 63);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(190, 25);
            nameLabel.TabIndex = 0;
            nameLabel.Text = "Enter your Name hero:";
            // 
            // nameInput
            // 
            nameInput.Location = new Point(430, 57);
            nameInput.Name = "nameInput";
            nameInput.Size = new Size(205, 31);
            nameInput.TabIndex = 1;
            // 
            // difficultyLabel
            // 
            difficultyLabel.AutoSize = true;
            difficultyLabel.ForeColor = SystemColors.ControlLightLight;
            difficultyLabel.Location = new Point(225, 129);
            difficultyLabel.Name = "difficultyLabel";
            difficultyLabel.Size = new Size(216, 25);
            difficultyLabel.TabIndex = 2;
            difficultyLabel.Text = "Select your difficulty level:";
            // 
            // hardButton
            // 
            hardButton.Location = new Point(511, 189);
            hardButton.Name = "hardButton";
            hardButton.Size = new Size(205, 113);
            hardButton.TabIndex = 3;
            hardButton.Text = "Hard";
            hardButton.UseVisualStyleBackColor = true;
            hardButton.Click += hardButton_Click;
            hardButton.MouseHover += hardButton_MouseHover;
            // 
            // meduimbutton
            // 
            meduimbutton.Location = new Point(277, 189);
            meduimbutton.Name = "meduimbutton";
            meduimbutton.Size = new Size(182, 99);
            meduimbutton.TabIndex = 4;
            meduimbutton.Text = "medium";
            meduimbutton.UseVisualStyleBackColor = true;
            meduimbutton.Click += meduimbutton_Click;
            meduimbutton.MouseHover += meduimbutton_MouseHover;
            // 
            // easyButton
            // 
            easyButton.Location = new Point(37, 189);
            easyButton.Name = "easyButton";
            easyButton.Size = new Size(207, 99);
            easyButton.TabIndex = 5;
            easyButton.Text = "Easy";
            easyButton.UseVisualStyleBackColor = true;
            easyButton.Click += easyButton_Click;
            easyButton.MouseHover += easyButton_MouseHover;
            // 
            // outputLabel
            // 
            outputLabel.AutoSize = true;
            outputLabel.ForeColor = SystemColors.ButtonFace;
            outputLabel.Location = new Point(219, 378);
            outputLabel.Name = "outputLabel";
            outputLabel.Size = new Size(59, 25);
            outputLabel.TabIndex = 6;
            outputLabel.Text = "label1";
            outputLabel.Visible = false;
            // 
            // beginButton
            // 
            beginButton.Location = new Point(277, 328);
            beginButton.Name = "beginButton";
            beginButton.Size = new Size(184, 38);
            beginButton.TabIndex = 7;
            beginButton.Text = "Begin";
            beginButton.UseVisualStyleBackColor = true;
            beginButton.Click += beginButton_Click;
            // 
            // diffucltySelctor
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(800, 450);
            Controls.Add(beginButton);
            Controls.Add(outputLabel);
            Controls.Add(easyButton);
            Controls.Add(meduimbutton);
            Controls.Add(hardButton);
            Controls.Add(difficultyLabel);
            Controls.Add(nameInput);
            Controls.Add(nameLabel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "diffucltySelctor";
            Text = "Diffuclty Selctor";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label nameLabel;
        private TextBox nameInput;
        private Label difficultyLabel;
        private Button hardButton;
        private Button meduimbutton;
        private Button easyButton;
        private Label outputLabel;
        private Button beginButton;
    }
}
