using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {

        HDrawingObject DoRoi = null;
        HObject m_SrcImage = new HObject();
        public Form1()
        {
            InitializeComponent();
            MouseWheel += Form1_MouseWheel;
        }

        public void Form1_MouseWheel(object sender, MouseEventArgs e)
        {
            //HSmartWindowControl控件的区域
            Rectangle rect = hSmartWindowControl1.RectangleToScreen(hSmartWindowControl1.ClientRectangle);
            //滚动时，鼠标悬停在在HSmartWindowControl控件上
            if (rect.Contains(Cursor.Position))
            {
                //缩放
                hSmartWindowControl1.HSmartWindowControl_MouseWheel(sender, e);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "images|*.tiff;*.tif;*.bmp";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                HOperatorSet.ReadImage(out m_SrcImage, dialog.FileName);
                //HTuple width, height;
                //HOperatorSet.GetImageSize(m_SrcImage, out width, out height);
                //HOperatorSet.DispObj(m_SrcImage, hSmartWindowControl1.HalconWindow);
                ShowImage(m_SrcImage);
            }
        }

        public void ShowImage(HObject image)
        {
            if (image == null)
                return;

            //获取图像及显示窗口长宽
            HOperatorSet.GetImageSize(image, out HTuple imgWidth, out HTuple imgHeight);
            int wndWidth = hSmartWindowControl1.ClientRectangle.Width;
            int wndHeight = hSmartWindowControl1.ClientRectangle.Height;

            //计算比例
            double scale = Math.Max(1.0 * imgWidth.I / wndWidth, 1.0 * imgHeight / wndHeight);
            double w = wndWidth * scale;
            double h = wndHeight * scale;
            //居中时，Part的区域
            hSmartWindowControl1.HalconWindow.SetPart(-(h - imgHeight) / 2, -(w - imgWidth) / 2, imgHeight + (h - imgHeight.D) / 2, imgWidth + (w - imgWidth) / 2);

            //背景色
            hSmartWindowControl1.HalconWindow.SetWindowParam("background_color", "black");
            hSmartWindowControl1.HalconWindow.ClearWindow();

            hSmartWindowControl1.HalconWindow.DispObj(image);
            //画根测试线
            //HOperatorSet.GenRegionLine(out HObject line, 0, 0, imgHeight, imgWidth);
            //hSmartWindowControl1.HalconWindow.SetColor("green");
            //hSmartWindowControl1.HalconWindow.DispObj(line);
        }

        public void DrawROI()
        {
            if (DoRoi == null)
            {

                //创建一个矩形的显示实例
                DoRoi = HDrawingObject.CreateDrawingObject(HDrawingObject.HDrawingObjectType.RECTANGLE1, 500, 500, 1000, 1000);
                DoRoi.SetDrawingObjectParams("color", "green");
                //挂靠实例到HSmartWindowControl控件
                hSmartWindowControl1.HalconWindow.AttachDrawingObjectToWindow(DoRoi);
            }
            else
            {
                //hSmartWindowControl1.HalconWindow.DetachDrawingObjectFromWindow(doRoi);//这里这句可以不要
                //doRoi = null;
            }

        }

        public void GenROI()
        {
            //获取矩形参数
            string[] str = { "row1", "column1", "row2", "column2" };
            HTuple val = DoRoi.GetDrawingObjectParams(str);

            //生成ROI
            HOperatorSet.GenRectangle1(out HObject roi, val[0], val[1], val[2], val[3]);
            HOperatorSet.ReduceDomain(m_SrcImage, roi, out HObject imageROI);
            ShowImage(imageROI);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DrawROI();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            GenROI();
        }
    }
}
