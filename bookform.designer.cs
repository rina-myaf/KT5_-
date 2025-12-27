namespace BookLibraryApp.Forms
{
    partial class BookForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.TextBox textBoxTitle;
        private System.Windows.Forms.Label labelISBN;
        private System.Windows.Forms.TextBox textBoxISBN;
        private System.Windows.Forms.Label labelYear;
        private System.Windows.Forms.NumericUpDown numericYear;
        private System.Windows.Forms.Label labelPages;
        private System.Windows.Forms.NumericUpDown numericPages;
        private System.Windows.Forms.Label labelDescription;
        private System.Windows.Forms.TextBox textBoxDescription;
        private System.Windows.Forms.Label labelAuthor;
        private System.Windows.Forms.ComboBox comboBoxAuthor;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelTitle = new System.Windows.Forms.Label();
            this.textBoxTitle = new System.Windows.Forms.TextBox();
            this.labelISBN = new System.Windows.Forms.Label();
            this.textBoxISBN = new System.Windows.Forms.TextBox();
            this.labelYear = new System.Windows.Forms.Label();
            this.numericYear = new System.Windows.Forms.NumericUpDown();
            this.labelPages = new System.Windows.Forms.Label();
            this.numericPages = new System.Windows.Forms.NumericUpDown();
            this.labelDescription = new System.Windows.Forms.Label();
            this.textBoxDescription = new System.Windows.Forms.TextBox();
            this.labelAuthor = new System.Windows.Forms.Label();
            this.comboBoxAuthor = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericPages)).BeginInit();
            this.SuspendLayout();

            this.labelTitle.AutoSize = true;
            this.labelTitle.Location = new System.Drawing.Point(20, 20);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(103, 13);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Название книги *:";

            this.textBoxTitle.Location = new System.Drawing.Point(150, 17);
            this.textBoxTitle.Name = "textBoxTitle";
            this.textBoxTitle.Size = new System.Drawing.Size(300, 20);
            this.textBoxTitle.TabIndex = 1;

            this.labelISBN.AutoSize = true;
            this.labelISBN.Location = new System.Drawing.Point(20, 50);
            this.labelISBN.Name = "labelISBN";
            this.labelISBN.Size = new System.Drawing.Size(35, 13);
            this.labelISBN.TabIndex = 2;
            this.labelISBN.Text = "ISBN:";

            this.textBoxISBN.Location = new System.Drawing.Point(150, 47);
            this.textBoxISBN.Name = "textBoxISBN";
            this.textBoxISBN.Size = new System.Drawing.Size(150, 20);
            this.textBoxISBN.TabIndex = 3;

            this.labelYear.AutoSize = true;
            this.labelYear.Location = new System.Drawing.Point(20, 80);
            this.labelYear.Name = "labelYear";
            this.labelYear.Size = new System.Drawing.Size(75, 13);
            this.labelYear.TabIndex = 4;
            this.labelYear.Text = "Год издания:";

            this.numericYear.Location = new System.Drawing.Point(150, 77);
            this.numericYear.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.numericYear.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numericYear.Name = "numericYear";
            this.numericYear.Size = new System.Drawing.Size(80, 20);
            this.numericYear.TabIndex = 5;
            this.numericYear.Value = new decimal(new int[] {
            2024,
            0,
            0,
            0});

            this.labelPages.AutoSize = true;
            this.labelPages.Location = new System.Drawing.Point(20, 110);
            this.labelPages.Name = "labelPages";
            this.labelPages.Size = new System.Drawing.Size(111, 13);
            this.labelPages.TabIndex = 6;
            this.labelPages.Text = "Количество страниц:";

            this.numericPages.Location = new System.Drawing.Point(150, 107);
            this.numericPages.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.numericPages.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericPages.Name = "numericPages";
            this.numericPages.Size = new System.Drawing.Size(80, 20);
            this.numericPages.TabIndex = 7;
            this.numericPages.Value = new decimal(new int[] {
            200,
            0,
            0,
            0});

            this.labelDescription.AutoSize = true;
            this.labelDescription.Location = new System.Drawing.Point(20, 170);
            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Size = new System.Drawing.Size(60, 13);
            this.labelDescription.TabIndex = 8;
            this.labelDescription.Text = "Описание:";

            this.textBoxDescription.Location = new System.Drawing.Point(150, 167);
            this.textBoxDescription.Multiline = true;
            this.textBoxDescription.Name = "textBoxDescription";
            this.textBoxDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxDescription.Size = new System.Drawing.Size(300, 80);
            this.textBoxDescription.TabIndex = 9;

            this.labelAuthor.AutoSize = true;
            this.labelAuthor.Location = new System.Drawing.Point(20, 140);
            this.labelAuthor.Name = "labelAuthor";
            this.labelAuthor.Size = new System.Drawing.Size(48, 13);
            this.labelAuthor.TabIndex = 10;
            this.labelAuthor.Text = "Автор *:";

            this.comboBoxAuthor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxAuthor.FormattingEnabled = true;
            this.comboBoxAuthor.Location = new System.Drawing.Point(150, 137);
            this.comboBoxAuthor.Name = "comboBoxAuthor";
            this.comboBoxAuthor.Size = new System.Drawing.Size(300, 21);
            this.comboBoxAuthor.TabIndex = 11;

            this.btnSave.Location = new System.Drawing.Point(150, 270);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.TabIndex = 12;
            this.btnSave.Text = "Добавить";
            this.btnSave.UseVisualStyleBackColor = true;

            this.btnCancel.Location = new System.Drawing.Point(260, 270);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 311);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.comboBoxAuthor);
            this.Controls.Add(this.labelAuthor);
            this.Controls.Add(this.textBoxDescription);
            this.Controls.Add(this.labelDescription);
            this.Controls.Add(this.numericPages);
            this.Controls.Add(this.labelPages);
            this.Controls.Add(this.numericYear);
            this.Controls.Add(this.labelYear);
            this.Controls.Add(this.textBoxISBN);
            this.Controls.Add(this.labelISBN);
            this.Controls.Add(this.textBoxTitle);
            this.Controls.Add(this.labelTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BookForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Добавление книги";
            ((System.ComponentModel.ISupportInitialize)(this.numericYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericPages)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}