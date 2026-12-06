using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace ClinicManagement.DUI.CL.Appointments {
public class RoundedButton : Button {
 public int Radius {get;set;}=12;
 public Color FillColor {get;set;}=Color.White;
 public Color BorderColor {get;set;}=Color.FromArgb(38,150,83);
 private bool hover;
 public RoundedButton(){FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;Cursor=Cursors.Hand;DoubleBuffered=true;ForeColor=Color.FromArgb(38,150,83);BackColor=Color.White;}
 protected override void OnMouseEnter(System.EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
 protected override void OnMouseLeave(System.EventArgs e){base.OnMouseLeave(e);hover=false;Invalidate();}
 protected override void OnPaint(PaintEventArgs e){e.Graphics.Clear(Parent==null?BackColor:Parent.BackColor);if(Width<3||Height<3)return;e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;using(var p=RoundedPanel.Shape(new RectangleF(1,1,Width-3,Height-3),Radius))using(var b=new SolidBrush(hover?ControlPaint.Light(FillColor,0.12f):FillColor))using(var pen=new Pen(BorderColor)){e.Graphics.FillPath(b,p);e.Graphics.DrawPath(pen,p);}TextRenderer.DrawText(e.Graphics,Text,Font,ClientRectangle,Enabled?ForeColor:Color.Gray,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(e.Graphics,new Rectangle(5,5,Width-10,Height-10));}
}}
