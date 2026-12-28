
namespace SignatureMaker
{
    partial class AboutFrm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutFrm));
            RepoLbl = new System.Windows.Forms.Label();
            IconsLbl = new System.Windows.Forms.Label();
            VersionLbl = new System.Windows.Forms.Label();
            ArchetypeLbl = new System.Windows.Forms.Label();
            RepoTitleLbl = new System.Windows.Forms.Label();
            IconsTitleLbl = new System.Windows.Forms.Label();
            VersionTitleLbl = new System.Windows.Forms.Label();
            ArchetypeTitleLbl = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // RepoLbl
            // 
            RepoLbl.AutoEllipsis = true;
            RepoLbl.BackColor = System.Drawing.Color.Transparent;
            RepoLbl.Cursor = System.Windows.Forms.Cursors.Hand;
            RepoLbl.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Underline);
            RepoLbl.ForeColor = System.Drawing.Color.DodgerBlue;
            RepoLbl.Location = new System.Drawing.Point(103, 69);
            RepoLbl.Name = "RepoLbl";
            RepoLbl.Size = new System.Drawing.Size(265, 30);
            RepoLbl.TabIndex = 10;
            RepoLbl.Text = "Loading...";
            RepoLbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            RepoLbl.Click += RepoLbl_Click;
            // 
            // IconsLbl
            // 
            IconsLbl.AutoEllipsis = true;
            IconsLbl.BackColor = System.Drawing.Color.Transparent;
            IconsLbl.Cursor = System.Windows.Forms.Cursors.Hand;
            IconsLbl.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Underline);
            IconsLbl.ForeColor = System.Drawing.Color.DodgerBlue;
            IconsLbl.Location = new System.Drawing.Point(103, 99);
            IconsLbl.Name = "IconsLbl";
            IconsLbl.Size = new System.Drawing.Size(265, 30);
            IconsLbl.TabIndex = 9;
            IconsLbl.Text = "Loading...";
            IconsLbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            IconsLbl.Click += IconsLbl_Click;
            // 
            // VersionLbl
            // 
            VersionLbl.BackColor = System.Drawing.Color.Transparent;
            VersionLbl.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            VersionLbl.Location = new System.Drawing.Point(103, 39);
            VersionLbl.Name = "VersionLbl";
            VersionLbl.Size = new System.Drawing.Size(265, 30);
            VersionLbl.TabIndex = 7;
            VersionLbl.Text = "v0.0";
            VersionLbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ArchetypeLbl
            // 
            ArchetypeLbl.BackColor = System.Drawing.Color.Transparent;
            ArchetypeLbl.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            ArchetypeLbl.Location = new System.Drawing.Point(103, 9);
            ArchetypeLbl.Name = "ArchetypeLbl";
            ArchetypeLbl.Size = new System.Drawing.Size(265, 30);
            ArchetypeLbl.TabIndex = 6;
            ArchetypeLbl.Text = "x0";
            ArchetypeLbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // RepoTitleLbl
            // 
            RepoTitleLbl.BackColor = System.Drawing.Color.Transparent;
            RepoTitleLbl.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            RepoTitleLbl.Location = new System.Drawing.Point(12, 69);
            RepoTitleLbl.Name = "RepoTitleLbl";
            RepoTitleLbl.Size = new System.Drawing.Size(85, 30);
            RepoTitleLbl.TabIndex = 5;
            RepoTitleLbl.Text = "Repo:";
            RepoTitleLbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // IconsTitleLbl
            // 
            IconsTitleLbl.BackColor = System.Drawing.Color.Transparent;
            IconsTitleLbl.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            IconsTitleLbl.Location = new System.Drawing.Point(12, 99);
            IconsTitleLbl.Name = "IconsTitleLbl";
            IconsTitleLbl.Size = new System.Drawing.Size(85, 30);
            IconsTitleLbl.TabIndex = 4;
            IconsTitleLbl.Text = "Icons:";
            IconsTitleLbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // VersionTitleLbl
            // 
            VersionTitleLbl.BackColor = System.Drawing.Color.Transparent;
            VersionTitleLbl.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            VersionTitleLbl.Location = new System.Drawing.Point(12, 39);
            VersionTitleLbl.Name = "VersionTitleLbl";
            VersionTitleLbl.Size = new System.Drawing.Size(85, 30);
            VersionTitleLbl.TabIndex = 2;
            VersionTitleLbl.Text = "Version:";
            VersionTitleLbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // ArchetypeTitleLbl
            // 
            ArchetypeTitleLbl.BackColor = System.Drawing.Color.Transparent;
            ArchetypeTitleLbl.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            ArchetypeTitleLbl.Location = new System.Drawing.Point(12, 9);
            ArchetypeTitleLbl.Name = "ArchetypeTitleLbl";
            ArchetypeTitleLbl.Size = new System.Drawing.Size(85, 30);
            ArchetypeTitleLbl.TabIndex = 1;
            ArchetypeTitleLbl.Text = "Archetype:";
            ArchetypeTitleLbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // AboutFrm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(384, 141);
            Controls.Add(RepoLbl);
            Controls.Add(IconsLbl);
            Controls.Add(ArchetypeTitleLbl);
            Controls.Add(VersionLbl);
            Controls.Add(VersionTitleLbl);
            Controls.Add(ArchetypeLbl);
            Controls.Add(IconsTitleLbl);
            Controls.Add(RepoTitleLbl);
            ForeColor = System.Drawing.Color.Black;
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AboutFrm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "ItsBrank's Signature Maker | About";
            TopMost = true;
            Load += AboutFrm_Load;
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.Label RepoLbl;
        private System.Windows.Forms.Label IconsLbl;
        private System.Windows.Forms.Label VersionLbl;
        private System.Windows.Forms.Label ArchetypeLbl;
        private System.Windows.Forms.Label RepoTitleLbl;
        private System.Windows.Forms.Label IconsTitleLbl;
        private System.Windows.Forms.Label VersionTitleLbl;
        private System.Windows.Forms.Label ArchetypeTitleLbl;
    }
}