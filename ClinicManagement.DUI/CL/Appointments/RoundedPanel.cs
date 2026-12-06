using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace ClinicManagement.DUI.CL.Appointments {
public class RoundedPanel : Panel {
 public int Radius {get;set;} = 14;
 public Color BorderColor {get;set;} = Color.FromArgb(225,230,227);
 public Color FillColor {get;set;} = Color.White;
 public RoundedPanel(){ DoubleBuffered=true; BackColor=Color.White; ResizeRedraw=true; }
 internal static GraphicsPath Shape(RectangleF r,int radius){ var p=new GraphicsPath(); float d=System.Math.Min(radius*2,System.Math.Min(r.Width,r.Height)); if(d<=0){p.AddRectangle(r);return p;} p.AddArc(r.X,r.Y,d,d,180,90);p.AddArc(r.Right-d,r.Y,d,d,270,90);p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.X,r.Bottom-d,d,d,90,90);p.CloseFigure();return p; }
 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e); if(Width<3||Height<3)return; e.Graphics.SmoothingMode=SmoothingMode.AntiAlias; using(var p=Shape(new RectangleF(1,1,Width-3,Height-3),Radius)) using(var b=new SolidBrush(FillColor)) using(var pen=new Pen(BorderColor)){e.Graphics.FillPath(b,p);e.Graphics.DrawPath(pen,p);} }
}}
