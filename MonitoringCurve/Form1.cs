using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Threading;
using System.IO.Ports;

namespace MonitoringCurve
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        // Form serialForm = new Form2();//实体化一个Form类
        private Form serialForm = null; //定义子窗口对象

        static DateTime startTime = DateTime.Now.AddSeconds(-1);
        DateTime endTime = startTime.AddSeconds(10);
        DateTime kd = DateTime.Parse("00:00:01");
        Random random = new Random();       //随机函数，产生Y轴数据
        DataTable dt = new DataTable(); //创建数据表，存储数据
        int i = 0;      //显示数据表中的数据行数
        bool bSerialDataReceiveSucess = false;


        private void Form1_Load(object sender, EventArgs e)
        {            
            // #region 折线图
            // 设置显示范围      

            chart1.DataSource = dt;//绑定数据
            // 设置曲线的样式
            chart1.Series["Series1"].ChartType = SeriesChartType.Line;//设置图表类型
            chart1.Series["Series2"].ChartType = SeriesChartType.Line;//设置图表类型
            chart1.Series["Series3"].ChartType = SeriesChartType.Line;//设置图表类型
            chart1.Series["Series4"].ChartType = SeriesChartType.Line;//设置图表类型
            chart1.Series["Series5"].ChartType = SeriesChartType.Line;//设置图表类型
            chart1.Series["Series6"].ChartType = SeriesChartType.Line;//设置图表类型
            chart1.Series["Series7"].ChartType = SeriesChartType.Line;//设置图表类型
            chart1.Series["Series8"].ChartType = SeriesChartType.Line;//设置图表类型
            chart1.Series["Series9"].ChartType = SeriesChartType.Line;//设置图表类型
            chart1.Series["Series10"].ChartType = SeriesChartType.Line;//设置图表类型
            chart1.Series["Series11"].ChartType = SeriesChartType.Line;//设置图表类型
            chart1.Series["Series12"].ChartType = SeriesChartType.Line;//设置图表类型
            chart1.Series["Series13"].ChartType = SeriesChartType.Line;//设置图表类型

            chart1.Series["Series1"].IsValueShownAsLabel = false;//显示数据点的值
            chart1.Series["Series2"].IsValueShownAsLabel = false;//显示数据点的值
            chart1.Series["Series3"].IsValueShownAsLabel = false;//显示数据点的值
            chart1.Series["Series4"].IsValueShownAsLabel = false;//显示数据点的值
            chart1.Series["Series5"].IsValueShownAsLabel = false;//显示数据点的值
            chart1.Series["Series6"].IsValueShownAsLabel = false;//显示数据点的值
            chart1.Series["Series7"].IsValueShownAsLabel = false;//显示数据点的值
            chart1.Series["Series8"].IsValueShownAsLabel = false;//显示数据点的值
            chart1.Series["Series9"].IsValueShownAsLabel = false;//显示数据点的值
            chart1.Series["Series10"].IsValueShownAsLabel = false;//显示数据点的值
            chart1.Series["Series11"].IsValueShownAsLabel = false;//显示数据点的值
            chart1.Series["Series12"].IsValueShownAsLabel = false;//显示数据点的值
            chart1.Series["Series13"].IsValueShownAsLabel = false;//显示数据点的值
            //使能线条
            //chart1.Series["Series0"].Enabled = true;
            chart1.Series["Series1"].Enabled = true;
            chart1.Series["Series2"].Enabled = true;
            chart1.Series["Series3"].Enabled = true;
            chart1.Series["Series4"].Enabled = true;
            chart1.Series["Series5"].Enabled = true;
            chart1.Series["Series6"].Enabled = true;
            chart1.Series["Series7"].Enabled = true;
            chart1.Series["Series8"].Enabled = true;
            chart1.Series["Series9"].Enabled = true;
            chart1.Series["Series10"].Enabled = true;
            chart1.Series["Series11"].Enabled = true;
            chart1.Series["Series12"].Enabled = true;
            chart1.Series["Series13"].Enabled = true;
            // 线的颜色：红色
            chart1.Series["Series1"].Color = System.Drawing.Color.Red;
            chart1.Series["Series2"].Color = System.Drawing.Color.Blue;

            //chart1.Series["Series1"].BorderColor = Color.Green;

            // 线宽2个像素
            chart1.Series["Series1"].BorderWidth = 2;
            chart1.Series["Series2"].BorderWidth = 2;
            // 图示上的文字
            chart1.Series["Series1"].LegendText = "烤箱温度";
            chart1.Series["Series2"].LegendText = "探针温度";
            chart1.Series["Series3"].LegendText = "腔体温度";
            chart1.Series["Series4"].LegendText = "水流量";
            chart1.Series["Series5"].LegendText = "备用";
            chart1.Series["Series6"].LegendText = "备用";
            chart1.Series["Series7"].LegendText = "备用";
            chart1.Series["Series8"].LegendText = "备用";
            chart1.Series["Series9"].LegendText = "蒸汽NTC";
            chart1.Series["Series10"].LegendText = "备用";
            chart1.Series["Series11"].LegendText = "加热时间";
            chart1.Series["Series12"].LegendText = "设置温度";
            chart1.Series["Series13"].LegendText = "备用";

            chart1.Series["Series1"].MarkerStyle = MarkerStyle.Circle; //线条上的数据点标志类型
            chart1.Series["Series2"].MarkerStyle = MarkerStyle.Circle; //线条上的数据点标志类型
            chart1.Series["Series3"].MarkerStyle = MarkerStyle.Circle; //线条上的数据点标志类型
            chart1.Series["Series4"].MarkerStyle = MarkerStyle.Circle; //线条上的数据点标志类型
            chart1.Series["Series5"].MarkerStyle = MarkerStyle.Circle; //线条上的数据点标志类型
            chart1.Series["Series6"].MarkerStyle = MarkerStyle.Circle; //线条上的数据点标志类型
            chart1.Series["Series7"].MarkerStyle = MarkerStyle.Circle; //线条上的数据点标志类型
            chart1.Series["Series8"].MarkerStyle = MarkerStyle.Circle; //线条上的数据点标志类型
            chart1.Series["Series9"].MarkerStyle = MarkerStyle.Circle; //线条上的数据点标志类型
            chart1.Series["Series10"].MarkerStyle = MarkerStyle.Circle; //线条上的数据点标志类型
            chart1.Series["Series11"].MarkerStyle = MarkerStyle.Circle; //线条上的数据点标志类型
            chart1.Series["Series12"].MarkerStyle = MarkerStyle.Circle; //线条上的数据点标志类型
            chart1.Series["Series13"].MarkerStyle = MarkerStyle.Circle; //线条上的数据点标志类型

            //X轴设置
            // chart1.ChartAreas["ChartArea1"].AxisX.Title = "时间";//X轴标题
            chart1.ChartAreas["ChartArea1"].AxisX.TitleAlignment = StringAlignment.Near;//设置X轴标题的名称所在位置位近
            chart1.ChartAreas["ChartArea1"].AxisX.MajorTickMark.Enabled = true; //坐标轴上的刻度线
            chart1.ChartAreas["ChartArea1"].AxisX.MajorGrid.Enabled = true;//不显示竖着的分割线
            chart1.ChartAreas["ChartArea1"].AxisX.IntervalType = DateTimeIntervalType.Seconds;
            chart1.ChartAreas["ChartArea1"].AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dash;//主网格为虚线
            chart1.ChartAreas["ChartArea1"].AxisX.LineColor = Color.Blue; //X轴颜色
            this.chart1.ChartAreas["ChartArea1"].AxisX.IsMarksNextToAxis = true;
            this.chart1.ChartAreas["ChartArea1"].AxisX.LabelStyle.IsEndLabelVisible = true;//最后一个标签点显示

            //设置X轴字体类型、大小、颜色
            this.chart1.ChartAreas["ChartArea1"].AxisX.LabelStyle.Font = new System.Drawing.Font("微软雅黑", 9f, System.Drawing.FontStyle.Regular);
            this.chart1.ChartAreas["ChartArea1"].AxisX.LabelAutoFitMaxFontSize = 12;
            this.chart1.ChartAreas["ChartArea1"].AxisX.LabelStyle.ForeColor = Color.Black;
            //Y轴设置
            // chart1.ChartAreas["ChartArea1"].AxisY.Title = "气温";//Y轴标题
            //  chart1.ChartAreas["ChartArea1"].AxisY.TitleAlignment = StringAlignment.Far;//设置Y轴标题的名称所在位置位远
            chart1.ChartAreas["ChartArea1"].AxisY.Interval = 10;
            chart1.ChartAreas["ChartArea1"].AxisY.Maximum = 260;
            chart1.ChartAreas["ChartArea1"].AxisY.Minimum = 0;
            chart1.ChartAreas["ChartArea1"].AxisY.MajorTickMark.Enabled = false;//坐标轴上的刻度线，为false时少了小横杆线
            chart1.ChartAreas["ChartArea1"].AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            chart1.ChartAreas["ChartArea1"].AxisY.LineColor = Color.Blue;

            /************************************************************************/
            /* 本文重点讲解时间格式的设置
             * 但第一个点并不能保证在原点第一个时间坐标位置，与时间间隔跨度有关系
             * 需要设置最小时间,最大小时，时间间隔类型，时间间隔值等四个参数，以保证当前网络跨度内容显示6个主网络线*/
            /************************************************************************/
            chart1.Series["Series1"].XValueType = ChartValueType.DateTime;     //X轴标签为时间类型
            chart1.ChartAreas["ChartArea1"].AxisX.LabelStyle.Format = "HH:mm:ss";  //X轴上显示时、分、秒

            //清空原来数据缓存
            chart1.Series["Series1"].Points.Clear();

            //设置Chart大小
            chart1.Width = Width - 3;
            chart1.Height = Height - 3;
            chart1.BackColor = Color.CadetBlue;
            dt.Columns.Add("XTime", System.Type.GetType("System.String"));
            dt.Columns.Add("YData0", System.Type.GetType("System.String"));
            dt.Columns.Add("YData1", System.Type.GetType("System.String"));
            dt.Columns.Add("YData2", System.Type.GetType("System.String"));
            dt.Columns.Add("YData3", System.Type.GetType("System.String"));
            dt.Columns.Add("YData4", System.Type.GetType("System.String"));
            dt.Columns.Add("YData5", System.Type.GetType("System.String"));
            dt.Columns.Add("YData6", System.Type.GetType("System.String"));
            dt.Columns.Add("YData7", System.Type.GetType("System.String"));
            dt.Columns.Add("YData8", System.Type.GetType("System.String"));
            dt.Columns.Add("YData9", System.Type.GetType("System.String"));
            dt.Columns.Add("YData10", System.Type.GetType("System.String"));
            dt.Columns.Add("YData11", System.Type.GetType("System.String"));
            dt.Columns.Add("YData12", System.Type.GetType("System.String"));
            dt.Columns.Add("YData13", System.Type.GetType("System.String"));

        }
        
        private void 通讯ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Form serialForm = new Form2();//实体化一个Form类
            // this.ShowInTaskbar = true;

            if (serialForm == null || serialForm.IsDisposed)
            {
                serialForm = new Form2();
            }
           // serialForm.MdiParent = this; //建立父子关系

            serialForm.Show(); //显示子窗口
            SerialDataReceivedEvent();
            serialForm.Focus();  //子窗口获得焦点
            serialForm.ShowInTaskbar = true;
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            Int32  nTemp;
            /*
            //判断校验和
            int nSum = 0;
            int ii;
            for (ii = 0; ii < 14; ii++)
                nSum += Form2.CommReceivedData[ii];
            ii = (nSum >> 8) ^ 0xaa;
            nSum = (nSum & 0xFF) ^ 0x55;
            nSum = ii + nSum;    // 添加校验和 
            if (nSum != Form2.CommReceivedData[14])
                return;
           */
            if (bSerialDataReceiveSucess == false)
                return;
            bSerialDataReceiveSucess = false;

            DataRow dr = dt.NewRow();
            dr["XTime"] = DateTime.Now.ToString("hh:mm:ss:ffff");
            nTemp = Form2.CommReceivedData[13] + (Form2.CommReceivedData[14] << 8);
            dr["YData0"] = nTemp;// random.Next(0, 100);
            nTemp = Form2.CommReceivedData[15] + (Form2.CommReceivedData[16] << 8);
            dr["YData1"] = nTemp / 10;// random.Next(0, 100);
            dr["YData2"] = Form2.CommReceivedData[25];  // random.Next(0, 90);
            dr["YData3"] = Form2.CommReceivedData[31];  // random.Next(0, 100);
            dr["YData4"] = Form2.CommReceivedData[33];  // random.Next(0, 100);
            dr["YData5"] = Form2.CommReceivedData[23];  // 继电器
            dr["YData6"] = Form2.CommReceivedData[6];
            dr["YData7"] = Form2.CommReceivedData[7]; 
            dr["YData8"] = Form2.CommReceivedData[8];
            dr["YData9"] = (Form2.CommReceivedData[21] + (Form2.CommReceivedData[22] << 8)) / 10; 
            dr["YData10"] = Form2.CommReceivedData[34];
            dr["YData11"] = (Form2.CommReceivedData[11] + (Form2.CommReceivedData[12] << 8)) ;
            dr["YData12"] = (Form2.CommReceivedData[17] + (Form2.CommReceivedData[18] << 8))/10;
            dt.Rows.Add(dr);

            if (dt.Rows.Count >= 1)
            {
                i = dt.Rows.Count - 1;
                chart1.Series[0].Points.AddXY(DateTime.Now.ToOADate(),Convert.ToDouble(dt.Rows[i]["YData0"].ToString()));
                chart1.Series[1].Points.AddXY(DateTime.Now.ToOADate(),Convert.ToDouble(dt.Rows[i]["YData1"].ToString())); 
                chart1.Series[2].Points.AddXY(DateTime.Now.ToOADate(),Convert.ToDouble(dt.Rows[i]["YData2"].ToString()));
                chart1.Series[3].Points.AddXY(DateTime.Now.ToOADate(),Convert.ToDouble(dt.Rows[i]["YData3"].ToString()));
                chart1.Series[12].Points.AddXY(DateTime.Now.ToOADate(),Convert.ToDouble(dt.Rows[i]["YData4"].ToString()));
                chart1.Series[11].Points.AddXY(DateTime.Now.ToOADate(),Convert.ToDouble(dt.Rows[i]["YData5"].ToString()));
                chart1.Series[6].Points.AddXY(DateTime.Now.ToOADate(),Convert.ToDouble(dt.Rows[i]["YData6"].ToString()));
                chart1.Series[7].Points.AddXY(DateTime.Now.ToOADate(),Convert.ToDouble(dt.Rows[i]["YData7"].ToString()));
                chart1.Series[8].Points.AddXY(DateTime.Now.ToOADate(),Convert.ToDouble(dt.Rows[i]["YData8"].ToString()));
                chart1.Series[9].Points.AddXY(DateTime.Now.ToOADate(),Convert.ToDouble(dt.Rows[i]["YData9"].ToString()));
                chart1.Series[10].Points.AddXY(DateTime.Now.ToOADate(),Convert.ToDouble(dt.Rows[i]["YData10"].ToString()));
                chart1.Series[5].Points.AddXY(DateTime.Now.ToOADate(),Convert.ToDouble(dt.Rows[i]["YData11"].ToString()));
                chart1.Series[4].Points.AddXY(DateTime.Now.ToOADate(),Convert.ToDouble(dt.Rows[i]["YData12"].ToString()));
               // chart1.Series[Series]
              //  chart1.Series[13].Points.AddXY(DateTime.Now.ToOADate(),Convert.ToDouble(dt.Rows[i]["YData13"].ToString()));               
            }

            textBox1.Text = dt.Rows[i]["YData1"].ToString();
            textBox2.Text = dt.Rows[i]["YData0"].ToString();
            textBox8.Text = dt.Rows[i]["YData11"].ToString();
            textBox7.Text = dt.Rows[i]["YData12"].ToString();
            textBox6.Text = dt.Rows[i]["YData9"].ToString();

            if (DateTime.Now.ToOADate() > endTime.ToOADate())
            {
                endTime = endTime.AddSeconds(500);//延长X时间轴
                startTime = DateTime.Now.AddSeconds(-1);

                chart1.ChartAreas["ChartArea1"].AxisX.Minimum = startTime.ToOADate();
                chart1.ChartAreas["ChartArea1"].AxisX.Maximum = endTime.ToOADate();
                TimeSpan jianGe = endTime - startTime;
                chart1.ChartAreas["ChartArea1"].AxisX.Interval = jianGe.TotalSeconds / 10;
                chart1.ChartAreas["ChartArea1"].AxisX.LabelStyle.Format = "hh:mm:ss";
                //chartArea.AxisX.Enabled = true;
            }

        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if(chart1.Series["Series2"].Enabled == true)
                chart1.Series["Series2"].Enabled = false;
            else
                chart1.Series["Series2"].Enabled = true;
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            if (chart1.Series["Series1"].Enabled == true)
                chart1.Series["Series1"].Enabled = false;
            else
                chart1.Series["Series1"].Enabled = true;
        }

        private void ToolStripButton1_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled)
            {
                timer1.Enabled = false;
                toolStripButton1.BackColor = Color.Red;

              //  toolStripButton1.DisplayStyle= Image;
            }
            else
            {
                timer1.Enabled = true;
                toolStripButton1.Checked = true;
            }

            /*  if(CommonRes.serialPort1.IsOpen)
              {
                  string Str;
                  try // 写串口数据 
                  {
                      if (timer1.Enabled == true)
                      {
                          Str = "FF FF 0A 00 00 00 00 00 00 01 6D 00 78";
                          timer1.Enabled = false;
                      }
                      else
                      {
                          Str = "FF FF 0A 00 00 00 00 00 00 01 6D 00 78";
                          timer1.Enabled = true;
                      }

                      string[] strArr = Str.Trim().Split(' ');
                      byte[] data = new byte[strArr.Length];
                      //逐个字符变为16进制字节数据
                      for (int i = 0; i < strArr.Length; i++)
                      {
                          data[i] = Convert.ToByte(strArr[i], 16);
                      }
                      CommonRes.serialPort1.Write(data, 0, data.Length);
                      //sp.WriteLine("FF FF 0A 00 00 00 00 00 00 01 6D 00 78");
                  }
                  catch (Exception)
                  {
                      MessageBox.Show("发送数据时发生错误！", "错误提示！");
                  }
              }
              else
              {
                  //BtnOpenCom_Click();
                  timer1.Enabled = false;

                  MessageBox.Show("串口未打开！", "错误提示！");
                  return;
              }*/

        }


        private void Button20_Click(object sender, EventArgs e)
        {
            string[] strArr = textBox20.Text.Trim().Split(' ');

            byte[] data = new byte[strArr.Length];
            //逐个字符变为16进制字节数据
            for (int i = 0; i < strArr.Length; i++)
            {
                data[i] = Convert.ToByte(strArr[i], 16);
            }
            try
            {
                CommonRes.serialPort1.Write(data, 0, data.Length);  // 发送串口数据 
            }
            catch
            {

                MessageBox.Show("串口未打开！", "错误提示！");
                return;
            }

        }
        private bool CheckSenddata() //检查串口设置 
        {
            if (tbxSendData.Text.Trim() == "") return false;
            return true;
        }
        private void BtnSentData_Click(object sender, EventArgs e)
        {
            try
            {
                if (CommonRes.serialPort1.IsOpen)
                {
                    try // 写串口数据 
                    {
                        string[] strArr = tbxSendData.Text.Trim().Split(' ');
                        byte[] data = new byte[strArr.Length];
                        //逐个字符变为16进制字节数据
                        for (int i = 0; i < (strArr.Length); i++)
                        {
                            data[i] = Convert.ToByte(strArr[i], 16);
                        }
                        CommonRes.serialPort1.Write(data, 0, data.Length);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("发送数据时发生错误！", "错误提示！");
                    }
                }
                else
                {
                    MessageBox.Show("串口未打开！", "错误提示！");
                    return;
                }
                if (!CheckSenddata()) // 检测要发送的数据 
                {
                    MessageBox.Show("请输入要发送的数据！", "错误提示！");
                    return;
                }
            }
            catch
            {
                MessageBox.Show("串口未打开！", "错误提示！");
                return;
            }
        }

        private void BtnClearData_Click(object sender, EventArgs e)
        {
            lbxReceData.Items.Clear();
        }
#if false
        /**********************************************************
            * Copyright (c) Haier Technologies Co., Ltd. 2017. All rights reserved.
            * File name：main.c
            * Description：CRC校验采用基于modbus协议的CRC16算法，多项式为8005，初始值为0。以下为代码：
            * Chip Name：R5F212A7, 8M
            * Compile：COMPILER for R8C/Tiny  
            * Sum：
            * History:
            *	Date				修改人				修改说明
            * 2017-07-08			XFF			 			完成基本功能
            ***********************************/
        const  UInt16 CRC16_ITU_R_Map00[256] =
        {
                0x0000, 0x8911, 0x1223, 0x9B32, 0x2446, 0xAD57, 0x3665, 0xBF74,
                0x488C, 0xC19D, 0x5AAF, 0xD3BE, 0x6CCA, 0xE5DB, 0x7EE9, 0xF7F8,
                0x8110, 0x0801, 0x9333, 0x1A22, 0xA556, 0x2C47, 0xB775, 0x3E64,
                0xC99C, 0x408D, 0xDBBF, 0x52AE, 0xEDDA, 0x64CB, 0xFFF9, 0x76E8,
                0x0221, 0x8B30, 0x1002, 0x9913, 0x2667, 0xAF76, 0x3444, 0xBD55,
                0x4AAD, 0xC3BC, 0x588E, 0xD19F, 0x6EEB, 0xE7FA, 0x7CC8, 0xF5D9,
                0x8331, 0x0A20, 0x9112, 0x1803, 0xA777, 0x2E66, 0xB554, 0x3C45,
                0xCBBD, 0x42AC, 0xD99E, 0x508F, 0xEFFB, 0x66EA, 0xFDD8, 0x74C9,
                0x0442, 0x8D53, 0x1661, 0x9F70, 0x2004, 0xA915, 0x3227, 0xBB36,
                0x4CCE, 0xC5DF, 0x5EED, 0xD7FC, 0x6888, 0xE199, 0x7AAB, 0xF3BA,
                0x8552, 0x0C43, 0x9771, 0x1E60, 0xA114, 0x2805, 0xB337, 0x3A26,
                0xCDDE, 0x44CF, 0xDFFD, 0x56EC, 0xE998, 0x6089, 0xFBBB, 0x72AA,
                0x0663, 0x8F72, 0x1440, 0x9D51, 0x2225, 0xAB34, 0x3006, 0xB917,
                0x4EEF, 0xC7FE, 0x5CCC, 0xD5DD, 0x6AA9, 0xE3B8, 0x788A, 0xF19B,
                0x8773, 0x0E62, 0x9550, 0x1C41, 0xA335, 0x2A24, 0xB116, 0x3807,
                0xCFFF, 0x46EE, 0xDDDC, 0x54CD, 0xEBB9, 0x62A8, 0xF99A, 0x708B,
                0x0884, 0x8195, 0x1AA7, 0x93B6, 0x2CC2, 0xA5D3, 0x3EE1, 0xB7F0,
                0x4008, 0xC919, 0x522B, 0xDB3A, 0x644E, 0xED5F, 0x766D, 0xFF7C,
                0x8994, 0x0085, 0x9BB7, 0x12A6, 0xADD2, 0x24C3, 0xBFF1, 0x36E0,
                0xC118, 0x4809, 0xD33B, 0x5A2A, 0xE55E, 0x6C4F, 0xF77D, 0x7E6C,
                0x0AA5, 0x83B4, 0x1886, 0x9197, 0x2EE3, 0xA7F2, 0x3CC0, 0xB5D1,
                0x4229, 0xCB38, 0x500A, 0xD91B, 0x666F, 0xEF7E, 0x744C, 0xFD5D,
                0x8BB5, 0x02A4, 0x9996, 0x1087, 0xAFF3, 0x26E2, 0xBDD0, 0x34C1,
                0xC339, 0x4A28, 0xD11A, 0x580B, 0xE77F, 0x6E6E, 0xF55C, 0x7C4D,
                0x0CC6, 0x85D7, 0x1EE5, 0x97F4, 0x2880, 0xA191, 0x3AA3, 0xB3B2,
                0x444A, 0xCD5B, 0x5669, 0xDF78, 0x600C, 0xE91D, 0x722F, 0xFB3E,
                0x8DD6, 0x04C7, 0x9FF5, 0x16E4, 0xA990, 0x2081, 0xBBB3, 0x32A2,
                0xC55A, 0x4C4B, 0xD779, 0x5E68, 0xE11C, 0x680D, 0xF33F, 0x7A2E,
                0x0EE7, 0x87F6, 0x1CC4, 0x95D5, 0x2AA1, 0xA3B0, 0x3882, 0xB193,
                0x466B, 0xCF7A, 0x5448, 0xDD59, 0x622D, 0xEB3C, 0x700E, 0xF91F,
                0x8FF7, 0x06E6, 0x9DD4, 0x14C5, 0xABB1, 0x22A0, 0xB992, 0x3083,
                0xC77B, 0x4E6A, 0xD558, 0x5C49, 0xE33D, 0x6A2C, 0xF11E, 0x780F
           };

            /***********************************************************
            ;  Function   : U16 Crc16_UtilByte(U16 Crc_Value,U8 i_Data)
            ;  Description: 主程序入口
            ;  Call Method：Crc16_UtilByte(Crc_Value, i_Data)
            ;  Parameter  ：Input：Output：return etc：		
            ;  Modify     ：无
            ;  Others     : 实现方法等;  
            ************************************************************/
        UInt16 Crc16_UtilByte(UInt16 Crc_Value, UInt16 i_Data)
        {
            UInt16 temp;
            temp = (uchar) (Crc_Value >> 8);
            Crc_Value <<= 8;
            Crc_Value ^= CRC16_ITU_R_Map00[temp ^ i_Data];

            Crc_Value ^= 0xffff;
        }

        /***********************************************************
        ;  Function   : U16 Crc16_Util(U16 Crc_Value, U8  *Buffer, U16 i_Len)
        ;  Description: 主程序入口
        ;  Call Method：Crc16_Util(Crc_Value,  *Buffer, i_Len)
        ;  Parameter  ：Input：Crc_Value *Buffer i_Len 
                        Output：crc校验结果整型		
        ;  Modify     ：无
        ;  Others     : 实现方法等;  
        ************************************************************/
        UInt16 Crc16_GetCrcValue(UInt16 Crc_Value, byte  *Buffer, UInt16 i_Len)
        {

            //校验采用 CRC16 1021多项式，低字节在前，初始值和异域值均为 0xFFFF。 具体实现方式
            byte temp;
            while (i_Len--)
            {
                temp = (byte) (Crc_Value >> 8);
                Crc_Value <<= 8;
                Crc_Value ^= CRC16_ITU_R_Map00[temp ^ *Buffer++];
            }
            Crc_Value ^= 0xffff;
            return Crc_Value;
        }
#endif
        public void SerialDataReceivedEvent()
        {
            CommonRes.serialPort1 = new SerialPort();
            //定义数据接收事件，当串口接收到数据后触发事件
            CommonRes.serialPort1.DataReceived += new SerialDataReceivedEventHandler(SerialPort1_DataReceived);
        }
        public void SerialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            System.Threading.Thread.Sleep(50);//延时100ms等待串口接收 
            //this.Invoke是跨线程访问方法
            this.Invoke((EventHandler)(delegate
            {
                if (rbnHex.Checked == false)
                {
                    CommonRes.serialPort1.ReadTimeout = 100000;
                    lbxReceData.Text += CommonRes.serialPort1.ReadLine();

                }
                else
                {
                    Byte[] ReceivedData = new Byte[CommonRes.serialPort1.BytesToRead]; // 创建接收字节数组 
                    CommonRes.serialPort1.Read(ReceivedData, 0, ReceivedData.Length); // 读取所接受字节的数据 
                    string RecvDataText = null;

                    int DataLength;
                    DataLength = ReceivedData.Length;
                    if (DataLength < 20)
                        return;
                    if (DataLength > 40)
                        DataLength = 40;
                    if ((ReceivedData[0] != 0xfa) || (ReceivedData[1] != 0xaf))
                    {
                        return;
                    }
                    for (int i = 0; i < DataLength; i++)
                    {
                        RecvDataText += ReceivedData[i].ToString("X2") + " ";
                        //label1.Text += ReceivedData[i].ToString("X2") + " "; 
                        Form2.CommReceivedData[i] = ReceivedData[i];
                        //this.dataGridView1.Name. = 
                    }
                    //判断校验和
                    //label1.Text = ;
                    label1.Text = "RX：" + RecvDataText;
                    /*
                    int nSum = 0;
                    int ii = 0;
                    for (ii = 0; ii < 14; ii++)
                        nSum += ReceivedData[ii];
                    ii = (nSum >> 8) ^ 0xaa;
                    nSum = (nSum & 0xFF) ^ 0x55;
                    nSum = ii + nSum;    // 添加校验和 
                    if (nSum != ReceivedData[14])
                        return;
                    */
                    bSerialDataReceiveSucess = true;

                    RecvDataText += "--";
                    RecvDataText += DateTime.Now.ToString("HH:mm:ss:fff");
                    lbxReceData.Items.Add(RecvDataText);
                }
                CommonRes.serialPort1.DiscardInBuffer(); // 丢弃缓冲区里的数据 
            }));
        }

        private void SerialPort1_ErrorReceived(object sender, SerialErrorReceivedEventArgs e)
        {
            MessageBox.Show("接收数据错误！", "错误提示！");
            return;
        }

        private void Form1_SizeChanged(object sender, EventArgs e)
        {
            groupBox3.Height = tabControl1.Height * 80 / 100;
            groupBox4.Height = tabControl1.Height * 13 / 100;
            groupBox4.Top = tabControl1.Height * 80 / 100 + 10;

            groupBox4.Width = tabControl1.Width * 80 / 100 + 10;

            groupBox2.Height = tabControl1.Height * 13 / 100;
            groupBox2.Top = tabControl1.Height * 80 / 100 + 10;

            groupBox2.Width = tabControl1.Width * 15 / 100 + 10;
        }

        private void TabControl1_SizeChanged(object sender, EventArgs e)
        {
            groupBox3.Height = tabControl1.Height * 80 / 100;
            groupBox4.Height = tabControl1.Height * 13 / 100;
            groupBox4.Top = tabControl1.Height * 80 / 100 + 10;
            groupBox4.Width = tabControl1.Width * 80 / 100 + 10;

            groupBox2.Height = tabControl1.Height * 13 / 100;
            groupBox2.Top = tabControl1.Height * 80 / 100 + 10;

            groupBox2.Width = tabControl1.Width * 15 / 100 + 10;
        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lbxReceData_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button21_Click(object sender, EventArgs e)
        {
            //string[] strArr = textBox20.Text.Trim().Split(' ');
            string Str = "FA AF 02 01 18 02 03 00 00 00 00 C8 00 00 00 00 00 00 00 00 00 00 00 00 04 00 00 00 FA FB";
            label2.Text = Str;
            string[] strArr = label2.Text.Trim().Split(' ');

            UInt16 SetMode = Convert.ToUInt16(textBox17.Text);
            strArr[7] = SetMode.ToString("X2");

            UInt16 SetTime = Convert.ToUInt16(textBox18.Text);
            strArr[9] = SetTime.ToString("X2");

            UInt16 SetTmp = Convert.ToUInt16(textBox20.Text);
            strArr[11] = SetTmp.ToString("X2");

            Str = null;
            byte[] data = new byte[strArr.Length];
            //逐个字符变为16进制字节数据
            for (int i = 0; i < strArr.Length; i++)
            {
                data[i] = Convert.ToByte(strArr[i], 16);
                Str += data[i].ToString("X2") + " ";
            }
            label2.Text = Str;
            // data[12] = data[12].ToString("X2");
            try
            {
                CommonRes.serialPort1.Write(data, 0, data.Length);  // 发送串口数据 
            }
            catch
            {
               
                MessageBox.Show("串口未打开！", "错误提示！");
                return;
            }
        }

        private void button22_Click(object sender, EventArgs e)
        {
            string Str = "FA AF 02 01 18 02 00 00 00 00 00 00 00 C8 00 00 00 00 00 00 00 00 00 00 04 00 00 00 FA FB";
            label2.Text = Str;
            string[] strArr = label2.Text.Trim().Split(' ');

            if (button22.BackColor == Color.Red)
            {
                strArr[6] = "1";
                button22.Text = "待机";
                button22.BackColor = Color.Green;
            }
            else
            {
                strArr[6] = "5";
                button22.Text = "关机";
                button22.BackColor = Color.Red;
            }
            Str = null;
            byte[] data = new byte[strArr.Length];
            //逐个字符变为16进制字节数据
            for (int i = 0; i < strArr.Length; i++)
            {
                data[i] = Convert.ToByte(strArr[i], 16);
                Str += data[i].ToString("X2") + " ";
            }
            label2.Text = Str;
            // data[12] = data[12].ToString("X2");
            try
            {
                CommonRes.serialPort1.Write(data, 0, data.Length);  // 发送串口数据 
            }
            catch (Exception)
            {
               
                MessageBox.Show("串口未打开！", "错误提示！");
                return;
            }
        }
    }
}
//#endregion