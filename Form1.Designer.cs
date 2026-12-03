namespace CzuProjekt
{
    partial class Form1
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
            cb_deck_select = new ComboBox();
            domainUpDown1 = new DomainUpDown();
            label1 = new Label();
            cb_attribute_select = new ComboBox();
            lb_fullDeckCount = new Label();
            lb_attributeCount = new Label();
            lv_attribute_draw = new ListView();
            SuspendLayout();
            // 
            // cb_deck_select
            // 
            cb_deck_select.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_deck_select.FormattingEnabled = true;
            cb_deck_select.Location = new Point(12, 12);
            cb_deck_select.Name = "cb_deck_select";
            cb_deck_select.Size = new Size(104, 23);
            cb_deck_select.TabIndex = 0;
            cb_deck_select.SelectedIndexChanged += cb_deck_select_SelectedIndexChanged;
            // 
            // domainUpDown1
            // 
            domainUpDown1.Location = new Point(130, 305);
            domainUpDown1.Name = "domainUpDown1";
            domainUpDown1.Size = new Size(80, 23);
            domainUpDown1.TabIndex = 1;
            domainUpDown1.Text = "1";
            domainUpDown1.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(130, 287);
            label1.Name = "label1";
            label1.Size = new Size(80, 15);
            label1.TabIndex = 3;
            label1.Text = "Cards to draw";
            label1.Click += label1_Click;
            // 
            // cb_attribute_select
            // 
            cb_attribute_select.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_attribute_select.FormattingEnabled = true;
            cb_attribute_select.Location = new Point(12, 41);
            cb_attribute_select.Name = "cb_attribute_select";
            cb_attribute_select.Size = new Size(104, 23);
            cb_attribute_select.TabIndex = 4;
            cb_attribute_select.SelectedIndexChanged += cb_attribute_select_SelectedIndexChanged;
            // 
            // lb_fullDeckCount
            // 
            lb_fullDeckCount.AutoSize = true;
            lb_fullDeckCount.Location = new Point(122, 15);
            lb_fullDeckCount.Name = "lb_fullDeckCount";
            lb_fullDeckCount.Size = new Size(80, 15);
            lb_fullDeckCount.TabIndex = 5;
            lb_fullDeckCount.Text = "Cards to draw";
            // 
            // lb_attributeCount
            // 
            lb_attributeCount.AutoSize = true;
            lb_attributeCount.Location = new Point(122, 44);
            lb_attributeCount.Name = "lb_attributeCount";
            lb_attributeCount.Size = new Size(88, 15);
            lb_attributeCount.TabIndex = 6;
            lb_attributeCount.Text = "Attribute count";
            // 
            // lv_attribute_draw
            // 
            lv_attribute_draw.FullRowSelect = true;
            lv_attribute_draw.GridLines = true;
            lv_attribute_draw.Location = new Point(12, 70);
            lv_attribute_draw.Name = "lv_attribute_draw";
            lv_attribute_draw.Size = new Size(211, 153);
            lv_attribute_draw.TabIndex = 7;
            lv_attribute_draw.UseCompatibleStateImageBehavior = false;
            lv_attribute_draw.View = View.Details;
            lv_attribute_draw.SelectedIndexChanged += lv_attribute_draw_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(224, 224, 224);
            ClientSize = new Size(235, 339);
            Controls.Add(lv_attribute_draw);
            Controls.Add(lb_attributeCount);
            Controls.Add(lb_fullDeckCount);
            Controls.Add(cb_attribute_select);
            Controls.Add(label1);
            Controls.Add(domainUpDown1);
            Controls.Add(cb_deck_select);
            Name = "Form1";
            Text = "Drawer";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cb_deck_select;
        private DomainUpDown domainUpDown1;
        private Label label1;
        private ComboBox cb_attribute_select;
        private Label lb_fullDeckCount;
        private Label lb_attributeCount;
        private ListView lv_attribute_draw;
    }
}
