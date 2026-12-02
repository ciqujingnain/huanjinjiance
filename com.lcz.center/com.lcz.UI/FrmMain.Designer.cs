namespace com.lcz.UI
{
    partial class FrmMain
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
            panel2 = new Panel();
            display = new Label();
            panel1 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button5 = new Button();
            button6 = new Button();
            button4 = new Button();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            toolStripStatusLabel3 = new ToolStripStatusLabel();
            space = new ToolStripStatusLabel();
            toolStripStatusLabel4 = new ToolStripStatusLabel();
            toolStripStatusLabel5 = new ToolStripStatusLabel();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(display);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(800, 450);
            panel2.TabIndex = 2;
            // 
            // display
            // 
            display.BackColor = Color.White;
            display.Dock = DockStyle.Fill;
            display.Location = new Point(0, 0);
            display.Name = "display";
            display.Size = new Size(800, 450);
            display.TabIndex = 0;
            display.Text = "TestText";
            display.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSkyBlue;
            panel1.Controls.Add(tableLayoutPanel1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(195, 419);
            panel1.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(button1, 0, 0);
            tableLayoutPanel1.Controls.Add(button2, 0, 1);
            tableLayoutPanel1.Controls.Add(button3, 0, 2);
            tableLayoutPanel1.Controls.Add(button5, 0, 4);
            tableLayoutPanel1.Controls.Add(button6, 0, 5);
            tableLayoutPanel1.Controls.Add(button4, 0, 3);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6656666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.671669F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6656666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6656666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6656666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6656666F));
            tableLayoutPanel1.Size = new Size(195, 419);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Dock = DockStyle.Fill;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = SystemColors.ControlText;
            button1.Location = new Point(3, 3);
            button1.Name = "button1";
            button1.Size = new Size(189, 63);
            button1.TabIndex = 0;
            button1.Text = "设备监控";
            button1.UseVisualStyleBackColor = true;
            button1.Click += buttonall_Click;
            // 
            // button2
            // 
            button2.Dock = DockStyle.Fill;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Location = new Point(3, 72);
            button2.Name = "button2";
            button2.Size = new Size(189, 63);
            button2.TabIndex = 1;
            button2.Text = "实时曲线";
            button2.UseVisualStyleBackColor = true;
            button2.Click += buttonall_Click;
            // 
            // button3
            // 
            button3.Dock = DockStyle.Fill;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Location = new Point(3, 141);
            button3.Name = "button3";
            button3.Size = new Size(189, 63);
            button3.TabIndex = 1;
            button3.Text = "预警管理";
            button3.UseVisualStyleBackColor = true;
            button3.Click += buttonall_Click;
            // 
            // button5
            // 
            button5.Dock = DockStyle.Fill;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Location = new Point(3, 279);
            button5.Name = "button5";
            button5.Size = new Size(189, 63);
            button5.TabIndex = 1;
            button5.Text = "系统配置";
            button5.UseVisualStyleBackColor = true;
            button5.Click += buttonall_Click;
            // 
            // button6
            // 
            button6.Dock = DockStyle.Fill;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Location = new Point(3, 348);
            button6.Name = "button6";
            button6.Size = new Size(189, 68);
            button6.TabIndex = 1;
            button6.Text = "用户管理";
            button6.UseVisualStyleBackColor = true;
            button6.Click += buttonall_Click;
            // 
            // button4
            // 
            button4.Dock = DockStyle.Fill;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Location = new Point(3, 210);
            button4.Name = "button4";
            button4.Size = new Size(189, 63);
            button4.TabIndex = 1;
            button4.Text = "报表统计";
            button4.UseVisualStyleBackColor = true;
            button4.Click += buttonall_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(24, 24);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, toolStripStatusLabel2, toolStripStatusLabel3, space, toolStripStatusLabel4, toolStripStatusLabel5 });
            statusStrip1.Location = new Point(0, 419);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 31);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(82, 24);
            toolStripStatusLabel1.Text = "连接状态";
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(64, 24);
            toolStripStatusLabel2.Text = "未连接";
            // 
            // toolStripStatusLabel3
            // 
            toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            toolStripStatusLabel3.Size = new Size(0, 24);
            // 
            // space
            // 
            space.Name = "space";
            space.Size = new Size(529, 24);
            space.Spring = true;
            // 
            // toolStripStatusLabel4
            // 
            toolStripStatusLabel4.Name = "toolStripStatusLabel4";
            toolStripStatusLabel4.Size = new Size(0, 24);
            // 
            // toolStripStatusLabel5
            // 
            toolStripStatusLabel5.Name = "toolStripStatusLabel5";
            toolStripStatusLabel5.Size = new Size(64, 24);
            toolStripStatusLabel5.Text = "用户名";
            // 
            // FrmMain
            // 
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(statusStrip1);
            Controls.Add(panel2);
            Name = "FrmMain";
            Text = "机房数据采集";
            Load += FrmMain_Load;
            panel2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panel2;
        private StatusStrip statusStrip1;
        private Panel panel1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private ToolStripStatusLabel toolStripStatusLabel3;
        private ToolStripStatusLabel space;
        private TableLayoutPanel tableLayoutPanel1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Label display;
        private ToolStripStatusLabel toolStripStatusLabel4;
        private ToolStripStatusLabel toolStripStatusLabel5;
    }
}