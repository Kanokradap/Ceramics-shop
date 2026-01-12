namespace project
{
    partial class Form5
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
            this.panelCategories = new System.Windows.Forms.Panel();
            this.panelSearch = new System.Windows.Forms.Panel();
            this.panelProducts = new System.Windows.Forms.Panel();
            this.panelCartItems = new System.Windows.Forms.Panel();
            this.panelUser = new System.Windows.Forms.Panel();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // panelCategories
            // 
            this.panelCategories.Location = new System.Drawing.Point(13, 13);
            this.panelCategories.Name = "panelCategories";
            this.panelCategories.Size = new System.Drawing.Size(679, 100);
            this.panelCategories.TabIndex = 0;
            this.panelCategories.Paint += new System.Windows.Forms.PaintEventHandler(this.panelCategories_Paint);
            // 
            // panelSearch
            // 
            this.panelSearch.Location = new System.Drawing.Point(699, 47);
            this.panelSearch.Name = "panelSearch";
            this.panelSearch.Size = new System.Drawing.Size(246, 51);
            this.panelSearch.TabIndex = 1;
            this.panelSearch.Paint += new System.Windows.Forms.PaintEventHandler(this.panelSearch_Paint);
            // 
            // panelProducts
            // 
            this.panelProducts.Location = new System.Drawing.Point(13, 120);
            this.panelProducts.Name = "panelProducts";
            this.panelProducts.Size = new System.Drawing.Size(932, 904);
            this.panelProducts.TabIndex = 2;
            this.panelProducts.Paint += new System.Windows.Forms.PaintEventHandler(this.panelProducts_Paint);
            // 
            // panelCartItems
            // 
            this.panelCartItems.Location = new System.Drawing.Point(967, 161);
            this.panelCartItems.Name = "panelCartItems";
            this.panelCartItems.Size = new System.Drawing.Size(282, 434);
            this.panelCartItems.TabIndex = 3;
            this.panelCartItems.Paint += new System.Windows.Forms.PaintEventHandler(this.panelCartItems_Paint);
            // 
            // panelUser
            // 
            this.panelUser.Location = new System.Drawing.Point(967, 12);
            this.panelUser.Name = "panelUser";
            this.panelUser.Size = new System.Drawing.Size(611, 100);
            this.panelUser.TabIndex = 4;
            this.panelUser.Paint += new System.Windows.Forms.PaintEventHandler(this.panelUser_Paint);
            // 
            // panelFooter
            // 
            this.panelFooter.Location = new System.Drawing.Point(967, 601);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(383, 163);
            this.panelFooter.TabIndex = 5;
            this.panelFooter.Paint += new System.Windows.Forms.PaintEventHandler(this.panelFooter_Paint);
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Plum;
            this.ClientSize = new System.Drawing.Size(1603, 1036);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelUser);
            this.Controls.Add(this.panelCartItems);
            this.Controls.Add(this.panelProducts);
            this.Controls.Add(this.panelSearch);
            this.Controls.Add(this.panelCategories);
            this.Name = "Form5";
            this.Text = "Form5";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelCategories;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.Panel panelProducts;
        private System.Windows.Forms.Panel panelCartItems;
        private System.Windows.Forms.Panel panelUser;
        private System.Windows.Forms.Panel panelFooter;
    }
}