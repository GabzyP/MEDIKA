Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Namespace Controls
    Public Class RoundedPanel
        Inherits Panel

        Private _cornerRadius As Integer = 12
        Private _borderColor As Color = Color.FromArgb(213, 229, 218)
        Private _borderThickness As Integer = 1
        Private _fillColor As Color = Color.White
        Private _accentColor As Color = Color.Empty
        Private _accentWidth As Integer = 0

        Public Sub New()
            DoubleBuffered = True
            ResizeRedraw = True
            SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.SupportsTransparentBackColor, True)
            BackColor = Color.Transparent
        End Sub

        <Category("Appearance")>
        <DefaultValue(12)>
        Public Property CornerRadius As Integer
            Get
                Return _cornerRadius
            End Get
            Set(value As Integer)
                _cornerRadius = Math.Max(0, value)
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property BorderColor As Color
            Get
                Return _borderColor
            End Get
            Set(value As Color)
                _borderColor = value
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        <DefaultValue(1)>
        Public Property BorderThickness As Integer
            Get
                Return _borderThickness
            End Get
            Set(value As Integer)
                _borderThickness = Math.Max(0, value)
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property FillColor As Color
            Get
                Return _fillColor
            End Get
            Set(value As Color)
                _fillColor = value
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property AccentColor As Color
            Get
                Return _accentColor
            End Get
            Set(value As Color)
                _accentColor = value
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        <DefaultValue(0)>
        Public Property AccentWidth As Integer
            Get
                Return _accentWidth
            End Get
            Set(value As Integer)
                _accentWidth = Math.Max(0, value)
                Invalidate()
            End Set
        End Property

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            If Width <= 1 OrElse Height <= 1 Then Return

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            Dim rect As New Rectangle(0, 0, Width - 1, Height - 1)
            Dim radius As Integer = Math.Min(_cornerRadius, Math.Min(rect.Width, rect.Height) \ 2)

            Using path As GraphicsPath = CreateRoundedPath(rect, radius)
                Using fillBrush As New SolidBrush(_fillColor)
                    e.Graphics.FillPath(fillBrush, path)
                End Using

                If _accentWidth > 0 AndAlso _accentColor <> Color.Empty Then
                    Dim state As GraphicsState = e.Graphics.Save()
                    e.Graphics.SetClip(path)
                    Using accentBrush As New SolidBrush(_accentColor)
                        e.Graphics.FillRectangle(accentBrush, 0, 0, _accentWidth, Height)
                    End Using
                    e.Graphics.Restore(state)
                End If

                If _borderThickness > 0 Then
                    Using borderPen As New Pen(_borderColor, _borderThickness)
                        e.Graphics.DrawPath(borderPen, path)
                    End Using
                End If
            End Using
        End Sub

        Private Shared Function CreateRoundedPath(rect As Rectangle, radius As Integer) As GraphicsPath
            Dim path As New GraphicsPath()
            If radius <= 0 Then
                path.AddRectangle(rect)
                Return path
            End If

            Dim d As Integer = radius * 2
            path.AddArc(rect.X, rect.Y, d, d, 180, 90)
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
            path.CloseFigure()
            Return path
        End Function
    End Class
End Namespace
