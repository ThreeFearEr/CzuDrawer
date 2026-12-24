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
            cb_attribute_select = new ComboBox();
            lb_fullDeckCount = new Label();
            lb_attributeCount = new Label();
            lv_attribute_draw = new ListView();
            btn_draw = new Button();
            p_draw_color = new Panel();
            p_draw = new Panel();
            lb_type = new Label();
            lb_symbol1 = new Label();
            lb_symbol2 = new Label();
            lb_name = new Label();
            lb_rank = new Label();
            btn_reset = new Button();
            p_draw_color.SuspendLayout();
            p_draw.SuspendLayout();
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
            lv_attribute_draw.Size = new Size(211, 232);
            lv_attribute_draw.TabIndex = 7;
            lv_attribute_draw.UseCompatibleStateImageBehavior = false;
            lv_attribute_draw.View = View.Details;
            // 
            // btn_draw
            // 
            btn_draw.BackColor = Color.Silver;
            btn_draw.Cursor = Cursors.Hand;
            btn_draw.Location = new Point(283, 12);
            btn_draw.Name = "btn_draw";
            btn_draw.Size = new Size(200, 46);
            btn_draw.TabIndex = 8;
            btn_draw.Text = "Draw";
            btn_draw.UseVisualStyleBackColor = false;
            btn_draw.Click += btn_draw_Click;
            // 
            // p_draw_color
            // 
            p_draw_color.BackColor = Color.LightGray;
            p_draw_color.Controls.Add(p_draw);
            p_draw_color.Location = new Point(283, 70);
            p_draw_color.Name = "p_draw_color";
            p_draw_color.Size = new Size(200, 232);
            p_draw_color.TabIndex = 9;
            // 
            // p_draw
            // 
            p_draw.BackColor = Color.White;
            p_draw.Controls.Add(lb_type);
            p_draw.Controls.Add(lb_symbol1);
            p_draw.Controls.Add(lb_symbol2);
            p_draw.Controls.Add(lb_name);
            p_draw.Controls.Add(lb_rank);
            p_draw.Location = new Point(8, 8);
            p_draw.Margin = new Padding(0);
            p_draw.Name = "p_draw";
            p_draw.Size = new Size(184, 216);
            p_draw.TabIndex = 10;
            // 
            // lb_type
            // 
            lb_type.Anchor = AnchorStyles.Top;
            lb_type.AutoSize = true;
            lb_type.BackColor = Color.Gainsboro;
            lb_type.Font = new Font("Segoe UI", 10F);
            lb_type.Location = new Point(72, 172);
            lb_type.Name = "lb_type";
            lb_type.Size = new Size(36, 19);
            lb_type.TabIndex = 4;
            lb_type.Text = "type";
            // 
            // lb_symbol1
            // 
            lb_symbol1.Anchor = AnchorStyles.Top;
            lb_symbol1.AutoSize = true;
            lb_symbol1.BackColor = Color.Gainsboro;
            lb_symbol1.Font = new Font("Segoe UI", 8F);
            lb_symbol1.Location = new Point(3, 2);
            lb_symbol1.Name = "lb_symbol1";
            lb_symbol1.Size = new Size(18, 13);
            lb_symbol1.TabIndex = 2;
            lb_symbol1.Text = "s1";
            // 
            // lb_symbol2
            // 
            lb_symbol2.Anchor = AnchorStyles.Top;
            lb_symbol2.AutoSize = true;
            lb_symbol2.BackColor = Color.Gainsboro;
            lb_symbol2.Font = new Font("Segoe UI", 8F);
            lb_symbol2.Location = new Point(128, 137);
            lb_symbol2.Name = "lb_symbol2";
            lb_symbol2.Size = new Size(18, 13);
            lb_symbol2.TabIndex = 3;
            lb_symbol2.Text = "s2";
            // 
            // lb_name
            // 
            lb_name.Anchor = AnchorStyles.Top;
            lb_name.AutoSize = true;
            lb_name.BackColor = Color.Gainsboro;
            lb_name.Font = new Font("Segoe UI", 12F);
            lb_name.Location = new Point(107, 52);
            lb_name.Name = "lb_name";
            lb_name.Size = new Size(49, 21);
            lb_name.TabIndex = 0;
            lb_name.Text = "name";
            // 
            // lb_rank
            // 
            lb_rank.Anchor = AnchorStyles.Top;
            lb_rank.AutoSize = true;
            lb_rank.BackColor = Color.Gainsboro;
            lb_rank.Font = new Font("Segoe UI", 16F);
            lb_rank.Location = new Point(66, 89);
            lb_rank.Name = "lb_rank";
            lb_rank.Size = new Size(55, 30);
            lb_rank.TabIndex = 1;
            lb_rank.Text = "rank";
            // 
            // btn_reset
            // 
            btn_reset.Location = new Point(229, 70);
            btn_reset.Name = "btn_reset";
            btn_reset.Size = new Size(48, 48);
            btn_reset.TabIndex = 10;
            btn_reset.Text = "Reset";
            btn_reset.UseVisualStyleBackColor = true;
            btn_reset.Click += btn_reset_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(224, 224, 224);
            ClientSize = new Size(495, 314);
            Controls.Add(btn_reset);
            Controls.Add(p_draw_color);
            Controls.Add(btn_draw);
            Controls.Add(lv_attribute_draw);
            Controls.Add(lb_attributeCount);
            Controls.Add(lb_fullDeckCount);
            Controls.Add(cb_attribute_select);
            Controls.Add(cb_deck_select);
            Name = "Form1";
            Text = "Drawer";
            p_draw_color.ResumeLayout(false);
            p_draw.ResumeLayout(false);
            p_draw.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cb_deck_select;
        private ComboBox cb_attribute_select;
        private Label lb_fullDeckCount;
        private Label lb_attributeCount;
        private ListView lv_attribute_draw;
        private Button btn_draw;
        private Panel p_draw;
        private Panel p_draw_color;
        private Label lb_name;
        private Label lb_rank;
        private Label lb_symbol1;
        private Label lb_symbol2;
        private Label lb_type;
        private Button btn_reset;
    }
}
