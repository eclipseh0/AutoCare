namespace PMSapp
{
    partial class UserCarListPanel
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
            scrollablePanel = new Panel();
            bottomButtonPanel = new FlowLayoutPanel();
            addCarButton = new Button();
            logOutButton = new Button();
            welcomeLabel = new Label();
            bottomButtonPanel.SuspendLayout();
            SuspendLayout();
            // 
            // scrollablePanel
            // 
            scrollablePanel.AutoScroll = true;
            scrollablePanel.Location = new Point(12, 50);
            scrollablePanel.Name = "scrollablePanel";
            scrollablePanel.Size = new Size(810, 390);
            scrollablePanel.TabIndex = 0;
            // 
            // bottomButtonPanel
            // 
            bottomButtonPanel.Controls.Add(addCarButton);
            bottomButtonPanel.Controls.Add(logOutButton);
            bottomButtonPanel.Location = new Point(12, 446);
            bottomButtonPanel.Name = "bottomButtonPanel";
            bottomButtonPanel.Size = new Size(810, 48);
            bottomButtonPanel.TabIndex = 0;
            // 
            // addCarButton
            // 
            addCarButton.Location = new Point(3, 3);
            addCarButton.Name = "addCarButton";
            addCarButton.Size = new Size(130, 42);
            addCarButton.TabIndex = 0;
            addCarButton.Text = "Add Car";
            addCarButton.UseVisualStyleBackColor = true;
            // 
            // logOutButton
            // 
            logOutButton.Location = new Point(139, 3);
            logOutButton.Name = "logOutButton";
            logOutButton.Size = new Size(130, 42);
            logOutButton.TabIndex = 1;
            logOutButton.Text = "Log Out";
            logOutButton.UseVisualStyleBackColor = true;
            // 
            // welcomeLabel
            // 
            welcomeLabel.AutoSize = true;
            welcomeLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            welcomeLabel.Location = new Point(12, 9);
            welcomeLabel.Name = "welcomeLabel";
            welcomeLabel.Size = new Size(110, 28);
            welcomeLabel.TabIndex = 1;
            welcomeLabel.Text = "User's Cars:";
            // 
            // UserCarListPanel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(832, 503);
            Controls.Add(welcomeLabel);
            Controls.Add(bottomButtonPanel);
            Controls.Add(scrollablePanel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "UserCarListPanel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            bottomButtonPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel scrollablePanel;
        private FlowLayoutPanel bottomButtonPanel;
        private Button addCarButton;
        private Button logOutButton;
        private Label welcomeLabel;
    }
}