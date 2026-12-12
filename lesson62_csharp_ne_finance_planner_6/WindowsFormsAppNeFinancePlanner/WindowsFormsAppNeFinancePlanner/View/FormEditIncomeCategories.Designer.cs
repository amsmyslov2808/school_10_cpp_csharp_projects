namespace WindowsFormsAppNeFinancePlanner.View
{
    partial class FormEditIncomeCategories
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
            this.label1 = new System.Windows.Forms.Label();
            this.listBoxCategories = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxEditCategoryName = new System.Windows.Forms.TextBox();
            this.buttonRenameCategory = new System.Windows.Forms.Button();
            this.buttonDeleteCategory = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxAddCategoryName = new System.Windows.Forms.TextBox();
            this.buttonAddCategory = new System.Windows.Forms.Button();
            this.buttonCloseForm = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(25, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(365, 46);
            this.label1.TabIndex = 0;
            this.label1.Text = "Категории дохода";
            // 
            // listBoxCategories
            // 
            this.listBoxCategories.FormattingEnabled = true;
            this.listBoxCategories.ItemHeight = 25;
            this.listBoxCategories.Location = new System.Drawing.Point(33, 90);
            this.listBoxCategories.Name = "listBoxCategories";
            this.listBoxCategories.Size = new System.Drawing.Size(357, 429);
            this.listBoxCategories.TabIndex = 1;
            this.listBoxCategories.SelectedIndexChanged += new System.EventHandler(this.listBoxCategories_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(405, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(229, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "Изменить выбранную";
            // 
            // textBoxEditCategoryName
            // 
            this.textBoxEditCategoryName.Location = new System.Drawing.Point(410, 133);
            this.textBoxEditCategoryName.Name = "textBoxEditCategoryName";
            this.textBoxEditCategoryName.Size = new System.Drawing.Size(334, 31);
            this.textBoxEditCategoryName.TabIndex = 3;
            // 
            // buttonRenameCategory
            // 
            this.buttonRenameCategory.Location = new System.Drawing.Point(410, 185);
            this.buttonRenameCategory.Name = "buttonRenameCategory";
            this.buttonRenameCategory.Size = new System.Drawing.Size(334, 62);
            this.buttonRenameCategory.TabIndex = 4;
            this.buttonRenameCategory.Text = "Переименовать";
            this.buttonRenameCategory.UseVisualStyleBackColor = true;
            this.buttonRenameCategory.Click += new System.EventHandler(this.buttonRenameCategory_Click);
            // 
            // buttonDeleteCategory
            // 
            this.buttonDeleteCategory.Location = new System.Drawing.Point(410, 267);
            this.buttonDeleteCategory.Name = "buttonDeleteCategory";
            this.buttonDeleteCategory.Size = new System.Drawing.Size(334, 62);
            this.buttonDeleteCategory.TabIndex = 5;
            this.buttonDeleteCategory.Text = "Удалить";
            this.buttonDeleteCategory.UseVisualStyleBackColor = true;
            this.buttonDeleteCategory.Click += new System.EventHandler(this.buttonDeleteCategory_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(405, 377);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(176, 25);
            this.label3.TabIndex = 6;
            this.label3.Text = "Добавить новую";
            // 
            // textBoxAddCategoryName
            // 
            this.textBoxAddCategoryName.Location = new System.Drawing.Point(410, 405);
            this.textBoxAddCategoryName.Name = "textBoxAddCategoryName";
            this.textBoxAddCategoryName.Size = new System.Drawing.Size(334, 31);
            this.textBoxAddCategoryName.TabIndex = 7;
            // 
            // buttonAddCategory
            // 
            this.buttonAddCategory.Location = new System.Drawing.Point(410, 457);
            this.buttonAddCategory.Name = "buttonAddCategory";
            this.buttonAddCategory.Size = new System.Drawing.Size(334, 62);
            this.buttonAddCategory.TabIndex = 8;
            this.buttonAddCategory.Text = "Добавить категорию";
            this.buttonAddCategory.UseVisualStyleBackColor = true;
            this.buttonAddCategory.Click += new System.EventHandler(this.buttonAddCategory_Click);
            // 
            // buttonCloseForm
            // 
            this.buttonCloseForm.Location = new System.Drawing.Point(410, 607);
            this.buttonCloseForm.Name = "buttonCloseForm";
            this.buttonCloseForm.Size = new System.Drawing.Size(334, 62);
            this.buttonCloseForm.TabIndex = 9;
            this.buttonCloseForm.Text = "Закрыть";
            this.buttonCloseForm.UseVisualStyleBackColor = true;
            this.buttonCloseForm.Click += new System.EventHandler(this.buttonCloseForm_Click);
            // 
            // FormEditIncomeCategories
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(764, 684);
            this.Controls.Add(this.buttonCloseForm);
            this.Controls.Add(this.buttonAddCategory);
            this.Controls.Add(this.textBoxAddCategoryName);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.buttonDeleteCategory);
            this.Controls.Add(this.buttonRenameCategory);
            this.Controls.Add(this.textBoxEditCategoryName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.listBoxCategories);
            this.Controls.Add(this.label1);
            this.Name = "FormEditIncomeCategories";
            this.Text = "FormEditIncomeCategories";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormEditIncomeCategories_FormClosing);
            this.Load += new System.EventHandler(this.FormEditIncomeCategories_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonRenameCategory;
        private System.Windows.Forms.Button buttonDeleteCategory;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button buttonAddCategory;
        private System.Windows.Forms.Button buttonCloseForm;
        internal System.Windows.Forms.ListBox listBoxCategories;
        internal System.Windows.Forms.TextBox textBoxEditCategoryName;
        internal System.Windows.Forms.TextBox textBoxAddCategoryName;
    }
}