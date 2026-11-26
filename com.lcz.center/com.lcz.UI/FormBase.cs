using System;
using System.Collections.Generic;
using System.Text;

namespace com.lcz.UI
{
    public class FormBase : Form
    {
        public FormBase()
        {
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.WhiteSmoke;//背景颜色：米黄
            StartPosition = FormStartPosition.CenterScreen;
            SetStyle(ControlStyles.AllPaintingInWmPaint
               | ControlStyles.OptimizedDoubleBuffer, true);//后面控件都要加
            //FormBorderStyle = FormBorderStyle.FixedSingle;//固定大小，在子控件设吧
        }

        //protected float UiScale => DeviceDpi / 96f; 
        protected void Ui(Action action)
        {
            if (Disposing) return;
            if (IsDisposed) return;
            if (!IsHandleCreated) return;
            if (InvokeRequired) BeginInvoke(action);
            else action();
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // FormBase
            // 
            ClientSize = new Size(618, 706);
            Name = "FormBase";
            ResumeLayout(false);

        }

        //private void InitializeComponent()
        //{

        //}

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // 防御：窗体比屏幕可用区还大时收缩到屏幕内（正常情况不会触发）
            var area = Screen.FromControl(this).WorkingArea;
            if (Width > area.Width || Height > area.Height)
            {
                if (Width > area.Width) Width = area.Width;
                if (Height > area.Height) Height = area.Height;
                CenterToScreen();
            }
        }
    }
}
